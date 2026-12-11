namespace ClientContacts.Web.Services;

public enum ServiceStatus
{
    Ok,
    Invalid,
    NotFound
}

/// <summary>
/// Outcome of a service call. Expected failures (bad input, missing record) are returned, not thrown,
/// so controllers can map them to 400/404. Unexpected failures still throw and become 500.
/// </summary>
public sealed class ServiceResult<T>
{
    private ServiceResult(ServiceStatus status, T? value, string? field, string? error)
    {
        Status = status;
        Value = value;
        Field = field;
        Error = error;
    }

    public ServiceStatus Status { get; }
    public T? Value { get; }

    /// <summary>The form field the error belongs to, e.g. "Email".</summary>
    public string? Field { get; }
    public string? Error { get; }

    public static ServiceResult<T> Ok(T value) => new(ServiceStatus.Ok, value, null, null);
    public static ServiceResult<T> Invalid(string field, string error) => new(ServiceStatus.Invalid, default, field, error);
    public static ServiceResult<T> NotFound() => new(ServiceStatus.NotFound, default, null, null);
}
