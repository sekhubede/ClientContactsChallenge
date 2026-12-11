using Microsoft.Data.SqlClient;

namespace ClientContacts.Web.Data;

public static class SqlErrors
{
    // 2627: UNIQUE or PRIMARY KEY constraint violated. 2601: unique index violated.
    private const int UniqueConstraintViolation = 2627;
    private const int UniqueIndexViolation = 2601;

    /// <summary>
    /// True when the insert/update failed because it broke the named unique constraint,
    /// e.g. "UQ_Clients_ClientCode". Lets the service layer react to that case only.
    /// </summary>
    public static bool IsUniqueViolation(SqlException ex, string constraintName) =>
        (ex.Number == UniqueConstraintViolation || ex.Number == UniqueIndexViolation)
        && ex.Message.Contains(constraintName, StringComparison.OrdinalIgnoreCase);
}
