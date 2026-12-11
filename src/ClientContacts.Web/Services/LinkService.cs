using ClientContacts.Web.Data;

namespace ClientContacts.Web.Services;

public interface ILinkService
{
    Task<ServiceStatus> LinkAsync(int clientId, int contactId);
    Task<ServiceStatus> UnlinkAsync(int clientId, int contactId);
}

/// <summary>Links and unlinks clients and contacts, checking both sides exist first.</summary>
public sealed class LinkService : ILinkService
{
    private readonly IClientRepository _clients;
    private readonly IContactRepository _contacts;
    private readonly IClientContactRepository _links;

    public LinkService(IClientRepository clients, IContactRepository contacts, IClientContactRepository links)
    {
        _clients = clients;
        _contacts = contacts;
        _links = links;
    }

    public async Task<ServiceStatus> LinkAsync(int clientId, int contactId)
    {
        if (await _clients.GetByIdAsync(clientId) is null || await _contacts.GetByIdAsync(contactId) is null)
        {
            return ServiceStatus.NotFound;
        }

        // Already linked counts as success: the user's intent ("these two are linked") is met.
        await _links.LinkAsync(clientId, contactId);
        return ServiceStatus.Ok;
    }

    public async Task<ServiceStatus> UnlinkAsync(int clientId, int contactId) =>
        await _links.UnlinkAsync(clientId, contactId) ? ServiceStatus.Ok : ServiceStatus.NotFound;
}
