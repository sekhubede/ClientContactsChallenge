using Microsoft.Data.SqlClient;

namespace ClientContacts.Web.Data;

/// <summary>Creates a new, unopened connection to the ClientContacts database.</summary>
public interface ISqlConnectionFactory
{
    SqlConnection Create();
}

public sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("ClientContacts")
            ?? throw new InvalidOperationException(
                "Connection string 'ClientContacts' is missing. Add it to appsettings.Development.json or an environment variable.");
    }

    public SqlConnection Create() => new(_connectionString);
}
