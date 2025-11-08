using System;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Tokens;

namespace RecurseCenter.Services.Tokens;

public interface ITokenService
{
    ITokenService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create a personal access token using basic authentication
    /// </summary>
    Task<TokenCreateResponse> Create(
        TokenCreateParams parameters,
        CancellationToken cancellationToken = default
    );
}
