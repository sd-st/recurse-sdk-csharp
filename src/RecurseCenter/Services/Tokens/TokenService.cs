using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using RecurseCenter.Models.Tokens;

namespace RecurseCenter.Services.Tokens;

public sealed class TokenService : ITokenService
{
    readonly IRecurseCenterClient _client;

    public TokenService(IRecurseCenterClient client)
    {
        _client = client;
    }

    public async Task<TokenCreateResponse> Create(TokenCreateParams parameters)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, parameters.Url(this._client))
        {
            Content = parameters.BodyContent(),
        };
        parameters.AddHeadersToRequest(request, this._client);
        using HttpResponseMessage response = await this
            ._client.HttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpException(
                response.StatusCode,
                await response.Content.ReadAsStringAsync().ConfigureAwait(false)
            );
        }

        return JsonSerializer.Deserialize<TokenCreateResponse>(
                await response.Content.ReadAsStreamAsync().ConfigureAwait(false),
                ModelBase.SerializerOptions
            ) ?? throw new NullReferenceException();
    }
}
