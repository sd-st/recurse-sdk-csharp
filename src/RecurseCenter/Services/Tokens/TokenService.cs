using System.Net.Http;
using System.Threading.Tasks;
using RecurseCenter.Core;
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
        HttpRequest<TokenCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
        var token = await response.Deserialize<TokenCreateResponse>().ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            token.Validate();
        }
        return token;
    }
}
