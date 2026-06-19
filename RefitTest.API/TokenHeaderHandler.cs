namespace RefitTest.Client.API;

public class TokenHeaderHandler : DelegatingHandler
{
    private const string ApiKeyHeaderName = "X-Api-Key";
    private readonly string _apiKey = "security-header-abc123z";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        if (!request.Headers.Contains(ApiKeyHeaderName))
        {
            request.Headers.Add(ApiKeyHeaderName, _apiKey);
        }

        return await base.SendAsync(request, ct);
    }
}
