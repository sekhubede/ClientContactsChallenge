using System.ComponentModel.DataAnnotations;
using ClientContacts.Web.Models;

namespace ClientContacts.Tests;

/// <summary>Runs the same DataAnnotations rules MVC applies to the posted form.</summary>
public class ContactFormValidationTests
{
    private static List<ValidationResult> Validate(ContactFormViewModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private static ContactFormViewModel ValidContact(string email) =>
        new() { Name = "Anna", Surname = "Smith", Email = email };

    [Theory]
    [InlineData("anna@example.com")]
    [InlineData("anna.smith+work@mail.example.na")]
    public void ValidEmail_Passes(string email)
    {
        Assert.Empty(Validate(ValidContact(email)));
    }

    [Theory]
    [InlineData("user@domain")]       // the acceptance-criteria example
    [InlineData("userdomain.com")]
    [InlineData("user @domain.com")]
    [InlineData("@domain.com")]
    public void InvalidEmail_Fails(string email)
    {
        var error = Assert.Single(Validate(ValidContact(email)));
        Assert.Equal("Please enter a valid email address.", error.ErrorMessage);
    }

    [Fact]
    public void BlankFields_AreAllReported()
    {
        var errors = Validate(new ContactFormViewModel { Name = " ", Surname = "", Email = null });
        Assert.Equal(3, errors.Count);
    }
}
