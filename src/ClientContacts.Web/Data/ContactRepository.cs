using ClientContacts.Web.Models;
using Dapper;

namespace ClientContacts.Web.Data;

public interface IContactRepository
{
    Task<IReadOnlyList<ContactListItem>> GetAllAsync();
    Task<Contact?> GetByIdAsync(int contactId);

    /// <summary>True if another contact already uses this email. Pass the contact's own id when editing.</summary>
    Task<bool> EmailExistsAsync(string email, int? excludeContactId = null);

    /// <summary>Inserts the contact and returns its new ContactId. Throws SqlException if the email is taken.</summary>
    Task<int> InsertAsync(string name, string surname, string email);

    Task<bool> UpdateAsync(int contactId, string name, string surname, string email);
}

public sealed class ContactRepository : IContactRepository
{
    private readonly ISqlConnectionFactory _connections;

    public ContactRepository(ISqlConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<ContactListItem>> GetAllAsync()
    {
        const string sql = """
            SELECT k.ContactId, k.Name, k.Surname, k.Email, COUNT(cc.ClientId) AS ClientCount
            FROM dbo.Contacts AS k
            LEFT JOIN dbo.ClientContacts AS cc ON cc.ContactId = k.ContactId
            GROUP BY k.ContactId, k.Name, k.Surname, k.Email
            ORDER BY k.Surname, k.Name;
            """;

        await using var connection = _connections.Create();
        var rows = await connection.QueryAsync<ContactListItem>(sql);
        return rows.AsList();
    }

    public async Task<Contact?> GetByIdAsync(int contactId)
    {
        const string sql = """
            SELECT ContactId, Name, Surname, Email
            FROM dbo.Contacts
            WHERE ContactId = @contactId;
            """;

        await using var connection = _connections.Create();
        return await connection.QuerySingleOrDefaultAsync<Contact>(sql, new { contactId });
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeContactId = null)
    {
        // Compared with the column's case-insensitive collation, so ANNA@X.COM matches anna@x.com.
        const string sql = """
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.Contacts
                WHERE Email = @email
                  AND (@excludeContactId IS NULL OR ContactId <> @excludeContactId)
            ) THEN 1 ELSE 0 END;
            """;

        await using var connection = _connections.Create();
        return await connection.ExecuteScalarAsync<bool>(sql, new { email, excludeContactId });
    }

    public async Task<int> InsertAsync(string name, string surname, string email)
    {
        const string sql = """
            INSERT INTO dbo.Contacts (Name, Surname, Email)
            OUTPUT INSERTED.ContactId
            VALUES (@name, @surname, @email);
            """;

        await using var connection = _connections.Create();
        return await connection.ExecuteScalarAsync<int>(sql, new { name, surname, email });
    }

    public async Task<bool> UpdateAsync(int contactId, string name, string surname, string email)
    {
        const string sql = """
            UPDATE dbo.Contacts
            SET Name = @name, Surname = @surname, Email = @email
            WHERE ContactId = @contactId;
            """;

        await using var connection = _connections.Create();
        return await connection.ExecuteAsync(sql, new { contactId, name, surname, email }) == 1;
    }
}
