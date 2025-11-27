using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Tokens;

namespace RecurseCenter.Services;

/// <inheritdoc />
public sealed class TokenService : ITokenService
{
    /// <inheritdoc/>
    public ITokenService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new TokenService(this._client.WithOptions(modifier));
    }

    readonly IRecurseCenterClient _client;

    public TokenService(IRecurseCenterClient client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<TokenCreateResponse> Create(
        TokenCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<TokenCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var token = await response
            .Deserialize<TokenCreateResponse>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            token.Validate();
        }
        return token;
    }
}
