using System;
using System.Net.Http;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Exceptions;
using RecurseCenter.Services.Batches;
using RecurseCenter.Services.HubVisits;
using RecurseCenter.Services.Locations;
using RecurseCenter.Services.Profiles;
using RecurseCenter.Services.Tokens;

namespace RecurseCenter;

public sealed class RecurseCenterClient : IRecurseCenterClient
{
    public HttpClient HttpClient { get; init; } = new();

    Lazy<Uri> _baseUrl = new(() =>
        new Uri(
            Environment.GetEnvironmentVariable("RECURSE_CENTER_BASE_URL")
                ?? "https://www.recurse.com/api/v1"
        )
    );
    public Uri BaseUrl
    {
        get { return _baseUrl.Value; }
        init { _baseUrl = new(() => value); }
    }

    Lazy<string?> _apiKey = new(() => Environment.GetEnvironmentVariable("RECURSE_CENTER_API_KEY"));
    public string? APIKey
    {
        get { return _apiKey.Value; }
        init { _apiKey = new(() => value); }
    }

    Lazy<string?> _username = new(() =>
        Environment.GetEnvironmentVariable("RECURSE_CENTER_USERNAME")
    );
    public string? Username
    {
        get { return _username.Value; }
        init { _username = new(() => value); }
    }

    Lazy<string?> _password = new(() =>
        Environment.GetEnvironmentVariable("RECURSE_CENTER_PASSWORD")
    );
    public string? Password
    {
        get { return _password.Value; }
        init { _password = new(() => value); }
    }

    readonly Lazy<IProfileService> _profiles;
    public IProfileService Profiles
    {
        get { return _profiles.Value; }
    }

    readonly Lazy<ITokenService> _tokens;
    public ITokenService Tokens
    {
        get { return _tokens.Value; }
    }

    readonly Lazy<IBatchService> _batches;
    public IBatchService Batches
    {
        get { return _batches.Value; }
    }

    readonly Lazy<ILocationService> _locations;
    public ILocationService Locations
    {
        get { return _locations.Value; }
    }

    readonly Lazy<IHubVisitService> _hubVisits;
    public IHubVisitService HubVisits
    {
        get { return _hubVisits.Value; }
    }

    public async Task<HttpResponse> Execute<T>(HttpRequest<T> request)
        where T : ParamsBase
    {
        using HttpRequestMessage requestMessage = new(request.Method, request.Params.Url(this))
        {
            Content = request.Params.BodyContent(),
        };
        request.Params.AddHeadersToRequest(requestMessage, this);
        HttpResponseMessage responseMessage;
        try
        {
            responseMessage = await this
                .HttpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead)
                .ConfigureAwait(false);
        }
        catch (HttpRequestException e1)
        {
            throw new RecurseCenterIOException("I/O exception", e1);
        }
        if (!responseMessage.IsSuccessStatusCode)
        {
            try
            {
                throw RecurseCenterExceptionFactory.CreateApiException(
                    responseMessage.StatusCode,
                    await responseMessage.Content.ReadAsStringAsync().ConfigureAwait(false)
                );
            }
            catch (HttpRequestException e)
            {
                throw new RecurseCenterIOException("I/O Exception", e);
            }
            finally
            {
                responseMessage.Dispose();
            }
        }
        return new() { Message = responseMessage };
    }

    public RecurseCenterClient()
    {
        _profiles = new(() => new ProfileService(this));
        _tokens = new(() => new TokenService(this));
        _batches = new(() => new BatchService(this));
        _locations = new(() => new LocationService(this));
        _hubVisits = new(() => new HubVisitService(this));
    }
}
