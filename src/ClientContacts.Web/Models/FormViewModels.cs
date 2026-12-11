using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ClientContacts.Web.Models;

// The validation attributes run on the server (ModelState) and are also emitted as data-val-*
// attributes, which jquery-validation-unobtrusive uses to run the same rules in the browser.

public sealed class ClientFormViewModel
{
    /// <summary>Null for a client that has not been saved yet.</summary>
    public int? Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(150, ErrorMessage = "Name can be at most 150 characters.")]
    public string? Name { get; set; }

    /// <summary>Display only. Never read from the request: the server alone issues codes.</summary>
    [BindNever]
    [Display(Name = "Client code")]
    public string? ClientCode { get; set; }
}

public sealed class ContactFormViewModel
{
    // Same pattern in C# and JavaScript: something@something.something, no spaces.
    // Rejects "user@domain", which [EmailAddress] would accept.
    public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    /// <summary>Null for a contact that has not been saved yet.</summary>
    public int? Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name can be at most 100 characters.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Surname is required.")]
    [StringLength(100, ErrorMessage = "Surname can be at most 100 characters.")]
    public string? Surname { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [StringLength(254, ErrorMessage = "Email can be at most 254 characters.")]
    [RegularExpression(EmailPattern, ErrorMessage = "Please enter a valid email address.")]
    public string? Email { get; set; }
}

/// <summary>Contact(s) tab of the client form.</summary>
public sealed record ClientContactsViewModel(int ClientId, IReadOnlyList<Contact> Linked, IReadOnlyList<Contact> Available);

/// <summary>Client(s) tab of the contact form.</summary>
public sealed record ContactClientsViewModel(int ContactId, IReadOnlyList<Client> Linked, IReadOnlyList<Client> Available);
