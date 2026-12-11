namespace ClientContacts.Web.Models;

// Shapes of rows read from the database. Records give value equality and
// read-only properties; Dapper maps columns to them by name.

public sealed record Client(int ClientId, string Name, string ClientCode);

public sealed record Contact(int ContactId, string Name, string Surname, string Email)
{
    public string FullName => $"{Surname} {Name}";
}

/// <summary>One row of the client list, including how many contacts are linked.</summary>
public sealed record ClientListItem(int ClientId, string Name, string ClientCode, int ContactCount);

/// <summary>One row of the contact list, including how many clients are linked.</summary>
public sealed record ContactListItem(int ContactId, string Name, string Surname, string Email, int ClientCount)
{
    public string FullName => $"{Surname} {Name}";
}
