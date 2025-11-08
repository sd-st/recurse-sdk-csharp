using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Services.Batches;
using RecurseCenter.Services.HubVisits;
using RecurseCenter.Services.Locations;
using RecurseCenter.Services.Profiles;
using RecurseCenter.Services.Tokens;

namespace RecurseCenter;

public interface IRecurseCenterClient
{
    HttpClient HttpClient { get; init; }

    Uri BaseUrl { get; init; }

    bool ResponseValidation { get; init; }

    TimeSpan Timeout { get; init; }

    int MaxRetries { get; init; }

    /// <summary>
    /// OAuth 2.0 access token or personal access token
    /// </summary>
    string? APIKey { get; init; }

    /// <summary>
    /// Username and password for creating personal access tokens
    /// </summary>
    string? Username { get; init; }

    /// <summary>
    /// Username and password for creating personal access tokens
    /// </summary>
    string? Password { get; init; }

    IRecurseCenterClient WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IProfileService Profiles { get; }

    ITokenService Tokens { get; }

    IBatchService Batches { get; }

    ILocationService Locations { get; }

    IHubVisitService HubVisits { get; }

    Task<HttpResponse> Execute<T>(
        HttpRequest<T> request,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase;
}
