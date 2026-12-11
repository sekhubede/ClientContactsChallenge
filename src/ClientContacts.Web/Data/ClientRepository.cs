using ClientContacts.Web.Models;
using Dapper;

namespace ClientContacts.Web.Data;

public interface IClientRepository
{
    Task<IReadOnlyList<ClientListItem>> GetAllAsync();
    Task<Client?> GetByIdAsync(int clientId);

    /// <summary>The numeric parts (1-999) already used by codes that start with <paramref name="prefix"/>.</summary>
    Task<IReadOnlyList<int>> GetUsedCodeNumbersAsync(string prefix);

    /// <summary>Inserts the client and returns its new ClientId. Throws SqlException if the code is taken.</summary>
    Task<int> InsertAsync(string name, string clientCode);

    Task<bool> UpdateNameAsync(int clientId, string name);
}

public sealed class ClientRepository : IClientRepository
{
    private readonly ISqlConnectionFactory _connections;

    public ClientRepository(ISqlConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<ClientListItem>> GetAllAsync()
    {
        // LEFT JOIN keeps clients with no links; COUNT(column) ignores the NULLs, giving 0.
        const string sql = """
            SELECT c.ClientId, c.Name, c.ClientCode, COUNT(cc.ContactId) AS ContactCount
            FROM dbo.Clients AS c
            LEFT JOIN dbo.ClientContacts AS cc ON cc.ClientId = c.ClientId
            GROUP BY c.ClientId, c.Name, c.ClientCode
            ORDER BY c.Name;
            """;

        await using var connection = _connections.Create();
        var rows = await connection.QueryAsync<ClientListItem>(sql);
        return rows.AsList();
    }

    public async Task<Client?> GetByIdAsync(int clientId)
    {
        const string sql = """
            SELECT ClientId, Name, ClientCode
            FROM dbo.Clients
            WHERE ClientId = @clientId;
            """;

        await using var connection = _connections.Create();
        return await connection.QuerySingleOrDefaultAsync<Client>(sql, new { clientId });
    }

    public async Task<IReadOnlyList<int>> GetUsedCodeNumbersAsync(string prefix)
    {
        // The prefix is always 3 letters A-Z (built by the code generator), so LIKE has no wildcards to escape.
        // The seek uses UQ_Clients_ClientCode.
        const string sql = """
            SELECT CAST(RIGHT(ClientCode, 3) AS INT)
            FROM dbo.Clients
            WHERE ClientCode LIKE @pattern
            ORDER BY ClientCode;
            """;

        await using var connection = _connections.Create();
        var rows = await connection.QueryAsync<int>(sql, new { pattern = prefix + "%" });
        return rows.AsList();
    }

    public async Task<int> InsertAsync(string name, string clientCode)
    {
        const string sql = """
            INSERT INTO dbo.Clients (Name, ClientCode)
            OUTPUT INSERTED.ClientId
            VALUES (@name, @clientCode);
            """;

        await using var connection = _connections.Create();
        return await connection.ExecuteScalarAsync<int>(sql, new { name, clientCode });
    }

    public async Task<bool> UpdateNameAsync(int clientId, string name)
    {
        const string sql = "UPDATE dbo.Clients SET Name = @name WHERE ClientId = @clientId;";

        await using var connection = _connections.Create();
        return await connection.ExecuteAsync(sql, new { clientId, name }) == 1;
    }
}
