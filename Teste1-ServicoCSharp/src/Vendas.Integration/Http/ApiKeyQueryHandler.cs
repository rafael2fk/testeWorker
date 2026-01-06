using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Vendas.Integration.Options;

namespace Vendas.Integration.Http;

public sealed class ApiKeyQueryHandler : DelegatingHandler
{
    private readonly IOptions<ApiOptions> _opt;

    public ApiKeyQueryHandler(IOptions<ApiOptions> opt) => _opt = opt;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var apiKey = _opt.Value.ApiKey;

        if (!string.IsNullOrWhiteSpace(apiKey) && request.RequestUri is not null)
        {
            var newUri = QueryHelpers.AddQueryString(request.RequestUri.ToString(), "api_key", apiKey);
            request.RequestUri = new Uri(newUri, UriKind.Absolute);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
