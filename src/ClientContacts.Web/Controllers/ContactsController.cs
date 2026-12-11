using ClientContacts.Web.Data;
using ClientContacts.Web.Models;
using ClientContacts.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientContacts.Web.Controllers;

[Route("contacts")]
public sealed class ContactsController : Controller
{
    private readonly IContactRepository _contacts;
    private readonly IClientContactRepository _links;
    private readonly IContactService _contactService;
    private readonly ILinkService _linkService;

    public ContactsController(
        IContactRepository contacts,
        IClientContactRepository links,
        IContactService contactService,
        ILinkService linkService)
    {
        _contacts = contacts;
        _links = links;
        _contactService = contactService;
        _linkService = linkService;
    }

    [HttpGet("")]
    public IActionResult Index() => View();

    /// <summary>The contact table (or empty message), loaded into the Index page via AJAX.</summary>
    [HttpGet("list")]
    public async Task<IActionResult> List() => PartialView("_List", await _contacts.GetAllAsync());

    [HttpGet("new")]
    public IActionResult Create() => View("Edit", new ContactFormViewModel());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var contact = await _contacts.GetByIdAsync(id);
        if (contact is null)
        {
            return NotFound();
        }

        return View(new ContactFormViewModel
        {
            Id = contact.ContactId,
            Name = contact.Name,
            Surname = contact.Surname,
            Email = contact.Email
        });
    }

    /// <summary>AJAX save. 200 with the saved contact, or 400 with field errors.</summary>
    [HttpPost("save")]
    public async Task<IActionResult> Save(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await _contactService.SaveAsync(model.Id, model.Name!, model.Surname!, model.Email!);
        if (result.Status != ServiceStatus.Ok)
        {
            return this.ToErrorResult(result);
        }

        var contact = result.Value!;
        return Ok(new
        {
            id = contact.ContactId,
            title = contact.FullName,
            editUrl = Url.Action(nameof(Edit), new { id = contact.ContactId }),
            linksUrl = Url.Action(nameof(Clients), new { id = contact.ContactId })
        });
    }

    /// <summary>The Client(s) tab: linked clients plus the ones that can still be linked.</summary>
    [HttpGet("{id:int}/clients")]
    public async Task<IActionResult> Clients(int id)
    {
        var model = new ContactClientsViewModel(
            id,
            await _links.GetClientsOfContactAsync(id),
            await _links.GetClientsNotLinkedToContactAsync(id));
        return PartialView("_Clients", model);
    }

    [HttpPost("{id:int}/clients")]
    public async Task<IActionResult> LinkClient(int id, [FromForm] int clientId) =>
        this.ToActionResult(await _linkService.LinkAsync(clientId, id));

    [HttpDelete("{id:int}/clients/{clientId:int}")]
    public async Task<IActionResult> UnlinkClient(int id, int clientId) =>
        this.ToActionResult(await _linkService.UnlinkAsync(clientId, id));
}
