using System;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Tokens;

namespace RecurseCenter.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ITokenService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create a personal access token using basic authentication
    /// </summary>
    Task<TokenCreateResponse> Create(
        TokenCreateParams parameters,
        CancellationToken cancellationToken = default
    );
}
