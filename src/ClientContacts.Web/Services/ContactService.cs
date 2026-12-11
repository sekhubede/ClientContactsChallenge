using ClientContacts.Web.Data;
using ClientContacts.Web.Models;
using Microsoft.Data.SqlClient;

namespace ClientContacts.Web.Services;

public interface IContactService
{
    /// <summary>Creates the contact when <paramref name="contactId"/> is null, otherwise updates it.</summary>
    Task<ServiceResult<Contact>> SaveAsync(int? contactId, string name, string surname, string email);
}

public sealed class ContactService : IContactService
{
    private const string EmailConstraint = "UQ_Contacts_Email";
    private const string EmailInUse = "This email address is already in use.";

    private readonly IContactRepository _contacts;

    public ContactService(IContactRepository contacts) => _contacts = contacts;

    public async Task<ServiceResult<Contact>> SaveAsync(int? contactId, string name, string surname, string email)
    {
        name = name.Trim();
        surname = surname.Trim();
        email = email.Trim();

        // Friendly check first; the unique constraint below is the real guarantee.
        if (await _contacts.EmailExistsAsync(email, contactId))
        {
            return ServiceResult<Contact>.Invalid("Email", EmailInUse);
        }

        try
        {
            if (contactId is null)
            {
                var newId = await _contacts.InsertAsync(name, surname, email);
                return ServiceResult<Contact>.Ok(new Contact(newId, name, surname, email));
            }

            return await _contacts.UpdateAsync(contactId.Value, name, surname, email)
                ? ServiceResult<Contact>.Ok(new Contact(contactId.Value, name, surname, email))
                : ServiceResult<Contact>.NotFound();
        }
        catch (SqlException ex) when (SqlErrors.IsUniqueViolation(ex, EmailConstraint))
        {
            // Someone saved the same email between our check and our write.
            return ServiceResult<Contact>.Invalid("Email", EmailInUse);
        }
    }
}
