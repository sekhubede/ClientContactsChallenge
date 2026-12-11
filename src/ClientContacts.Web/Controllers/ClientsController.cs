using ClientContacts.Web.Data;
using ClientContacts.Web.Models;
using ClientContacts.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientContacts.Web.Controllers;

[Route("clients")]
public sealed class ClientsController : Controller
{
    private readonly IClientRepository _clients;
    private readonly IClientContactRepository _links;
    private readonly IClientService _clientService;
    private readonly ILinkService _linkService;

    public ClientsController(
        IClientRepository clients,
        IClientContactRepository links,
        IClientService clientService,
        ILinkService linkService)
    {
        _clients = clients;
        _links = links;
        _clientService = clientService;
        _linkService = linkService;
    }

    [HttpGet("~/")]
    [HttpGet("")]
    public IActionResult Index() => View();

    /// <summary>The client table (or empty message), loaded into the Index page via AJAX.</summary>
    [HttpGet("list")]
    public async Task<IActionResult> List() => PartialView("_List", await _clients.GetAllAsync());

    [HttpGet("new")]
    public IActionResult Create() => View("Edit", new ClientFormViewModel());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var client = await _clients.GetByIdAsync(id);
        if (client is null)
        {
            return NotFound();
        }

        return View(new ClientFormViewModel { Id = client.ClientId, Name = client.Name, ClientCode = client.ClientCode });
    }

    /// <summary>AJAX save. 200 with the saved client, or 400 with field errors.</summary>
    [HttpPost("save")]
    public async Task<IActionResult> Save(ClientFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = model.Id is null
            ? await _clientService.CreateAsync(model.Name!)
            : await _clientService.RenameAsync(model.Id.Value, model.Name!);

        if (result.Status != ServiceStatus.Ok)
        {
            return this.ToErrorResult(result);
        }

        var client = result.Value!;
        return Ok(new
        {
            id = client.ClientId,
            title = client.Name,
            clientCode = client.ClientCode,
            editUrl = Url.Action(nameof(Edit), new { id = client.ClientId }),
            linksUrl = Url.Action(nameof(Contacts), new { id = client.ClientId })
        });
    }

    /// <summary>The Contact(s) tab: linked contacts plus the ones that can still be linked.</summary>
    [HttpGet("{id:int}/contacts")]
    public async Task<IActionResult> Contacts(int id)
    {
        var model = new ClientContactsViewModel(
            id,
            await _links.GetContactsOfClientAsync(id),
            await _links.GetContactsNotLinkedToClientAsync(id));
        return PartialView("_Contacts", model);
    }

    [HttpPost("{id:int}/contacts")]
    public async Task<IActionResult> LinkContact(int id, [FromForm] int contactId) =>
        this.ToActionResult(await _linkService.LinkAsync(id, contactId));

    [HttpDelete("{id:int}/contacts/{contactId:int}")]
    public async Task<IActionResult> UnlinkContact(int id, int contactId) =>
        this.ToActionResult(await _linkService.UnlinkAsync(id, contactId));
}
