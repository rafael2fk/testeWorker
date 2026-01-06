namespace Vendas.Integration.Options;

public sealed class ApiOptions
{
    public string ApiKey { get; init; } = "";
    public string OrigemBaseUrl { get; init; } = "";
    public string DestinoBaseUrl { get; init; } = "";
}
