using ClientContacts.Web.Models;
using Dapper;

namespace ClientContacts.Web.Data;

/// <summary>Reads and changes the many-to-many links in dbo.ClientContacts.</summary>
public interface IClientContactRepository
{
    Task<IReadOnlyList<Contact>> GetContactsOfClientAsync(int clientId);
    Task<IReadOnlyList<Contact>> GetContactsNotLinkedToClientAsync(int clientId);
    Task<IReadOnlyList<Client>> GetClientsOfContactAsync(int contactId);
    Task<IReadOnlyList<Client>> GetClientsNotLinkedToContactAsync(int contactId);

    /// <summary>Links the pair. Returns false if it was already linked.</summary>
    Task<bool> LinkAsync(int clientId, int contactId);

    /// <summary>Removes the link only. Returns false if there was no link.</summary>
    Task<bool> UnlinkAsync(int clientId, int contactId);
}

public sealed class ClientContactRepository : IClientContactRepository
{
    private readonly ISqlConnectionFactory _connections;

    public ClientContactRepository(ISqlConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<Contact>> GetContactsOfClientAsync(int clientId)
    {
        // Seeks PK_ClientContacts (ClientId leads the key).
        const string sql = """
            SELECT k.ContactId, k.Name, k.Surname, k.Email
            FROM dbo.ClientContacts AS cc
            JOIN dbo.Contacts AS k ON k.ContactId = cc.ContactId
            WHERE cc.ClientId = @clientId
            ORDER BY k.Surname, k.Name;
            """;

        await using var connection = _connections.Create();
        var rows = await connection.QueryAsync<Contact>(sql, new { clientId });
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Contact>> GetContactsNotLinkedToClientAsync(int clientId)
    {
        const string sql = """
            SELECT k.ContactId, k.Name, k.Surname, k.Email
            FROM dbo.Contacts AS k
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.ClientContacts AS cc
                WHERE cc.ClientId = @clientId AND cc.ContactId = k.ContactId
            )
            ORDER BY k.Surname, k.Name;
            """;

        await using var connection = _connections.Create();
        var rows = await connection.QueryAsync<Contact>(sql, new { clientId });
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Client>> GetClientsOfContactAsync(int contactId)
    {
        // Seeks IX_ClientContacts_ContactId.
        const string sql = """
            SELECT c.ClientId, c.Name, c.ClientCode
            FROM dbo.ClientContacts AS cc
            JOIN dbo.Clients AS c ON c.ClientId = cc.ClientId
            WHERE cc.ContactId = @contactId
            ORDER BY c.Name;
            """;

        await using var connection = _connections.Create();
        var rows = await connection.QueryAsync<Client>(sql, new { contactId });
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Client>> GetClientsNotLinkedToContactAsync(int contactId)
    {
        const string sql = """
            SELECT c.ClientId, c.Name, c.ClientCode
            FROM dbo.Clients AS c
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.ClientContacts AS cc
                WHERE cc.ContactId = @contactId AND cc.ClientId = c.ClientId
            )
            ORDER BY c.Name;
            """;

        await using var connection = _connections.Create();
        var rows = await connection.QueryAsync<Client>(sql, new { contactId });
        return rows.AsList();
    }

    public async Task<bool> LinkAsync(int clientId, int contactId)
    {
        // The NOT EXISTS makes a repeat click harmless. PK_ClientContacts still guards the race
        // where two requests pass the check at the same moment.
        const string sql = """
            INSERT INTO dbo.ClientContacts (ClientId, ContactId)
            SELECT @clientId, @contactId
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.ClientContacts
                WHERE ClientId = @clientId AND ContactId = @contactId
            );
            """;

        await using var connection = _connections.Create();
        return await connection.ExecuteAsync(sql, new { clientId, contactId }) == 1;
    }

    public async Task<bool> UnlinkAsync(int clientId, int contactId)
    {
        const string sql = "DELETE FROM dbo.ClientContacts WHERE ClientId = @clientId AND ContactId = @contactId;";

        await using var connection = _connections.Create();
        return await connection.ExecuteAsync(sql, new { clientId, contactId }) == 1;
    }
}
