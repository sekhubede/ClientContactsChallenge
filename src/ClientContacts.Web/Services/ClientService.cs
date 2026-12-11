using ClientContacts.Web.Data;
using ClientContacts.Web.Models;
using Microsoft.Data.SqlClient;

namespace ClientContacts.Web.Services;

public interface IClientService
{
    Task<ServiceResult<Client>> CreateAsync(string name);
    Task<ServiceResult<Client>> RenameAsync(int clientId, string name);
}

public sealed class ClientService : IClientService
{
    // A collision needs another request to take the same code between our read and our insert,
    // so a few retries are plenty. Running out means something is wrong, not just busy.
    private const int MaxAttempts = 3;
    private const string ClientCodeConstraint = "UQ_Clients_ClientCode";

    private readonly IClientRepository _clients;

    public ClientService(IClientRepository clients) => _clients = clients;

    public async Task<ServiceResult<Client>> CreateAsync(string name)
    {
        name = name.Trim();
        var prefix = ClientCodeGenerator.BuildPrefix(name);

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            var used = await _clients.GetUsedCodeNumbersAsync(prefix);
            var number = ClientCodeGenerator.LowestFreeNumber(used);
            if (number is null)
            {
                return ServiceResult<Client>.Invalid(
                    "Name", $"All client codes for {prefix} (001-999) are in use. Please choose a different name.");
            }

            var code = ClientCodeGenerator.Format(prefix, number.Value);
            try
            {
                var clientId = await _clients.InsertAsync(name, code);
                return ServiceResult<Client>.Ok(new Client(clientId, name, code));
            }
            catch (SqlException ex) when (SqlErrors.IsUniqueViolation(ex, ClientCodeConstraint))
            {
                // Another request saved this code after we read the used numbers. Read again and retry.
            }
        }

        throw new InvalidOperationException(
            $"Could not generate a unique client code for prefix {prefix} after {MaxAttempts} attempts.");
    }

    public async Task<ServiceResult<Client>> RenameAsync(int clientId, string name)
    {
        // The code is fixed once issued; renaming a client does not change it.
        name = name.Trim();
        if (!await _clients.UpdateNameAsync(clientId, name))
        {
            return ServiceResult<Client>.NotFound();
        }

        var client = await _clients.GetByIdAsync(clientId);
        return client is null ? ServiceResult<Client>.NotFound() : ServiceResult<Client>.Ok(client);
    }
}
