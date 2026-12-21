using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Temporal.HttpClients.Abstract;
using Soenneker.Temporal.OpenApiClientUtil.Abstract;
using Soenneker.Temporal.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Temporal.OpenApiClientUtil;

/// <inheritdoc cref="ITemporalOpenApiClientUtil" />
public sealed class TemporalOpenApiClientUtil : ITemporalOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<TemporalOpenApiClient> _client;

    public TemporalOpenApiClientUtil(ITemporalOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<TemporalOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (ITemporalOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new TemporalOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<TemporalOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    /// <summary>
    /// Releases resources used by the current instance.
    /// </summary>
    public void Dispose()
    {
        _client.Dispose();
    }

    /// <summary>
    /// Asynchronously releases resources used by the current instance.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
