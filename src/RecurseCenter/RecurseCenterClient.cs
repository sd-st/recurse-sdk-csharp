using System;
using System.Net.Http;
using System.Threading;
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
    readonly ClientOptions _options;

    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    public Uri BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    public TimeSpan Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    public string? APIKey
    {
        get { return this._options.APIKey; }
        init { this._options.APIKey = value; }
    }

    public string? Username
    {
        get { return this._options.Username; }
        init { this._options.Username = value; }
    }

    public string? Password
    {
        get { return this._options.Password; }
        init { this._options.Password = value; }
    }

    public IRecurseCenterClient WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new RecurseCenterClient(modifier(this._options));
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

    public async Task<HttpResponse> Execute<T>(
        HttpRequest<T> request,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        using HttpRequestMessage requestMessage = new(request.Method, request.Params.Url(this))
        {
            Content = request.Params.BodyContent(),
        };
        request.Params.AddHeadersToRequest(requestMessage, this);
        using CancellationTokenSource timeoutCts = new(this.Timeout);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            timeoutCts.Token,
            cancellationToken
        );
        HttpResponseMessage responseMessage;
        try
        {
            responseMessage = await this
                .HttpClient.SendAsync(
                    requestMessage,
                    HttpCompletionOption.ResponseHeadersRead,
                    cts.Token
                )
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
                    await responseMessage.Content.ReadAsStringAsync(cts.Token).ConfigureAwait(false)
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
        return new() { Message = responseMessage, CancellationToken = cts.Token };
    }

    public RecurseCenterClient()
    {
        _options = new();

        _profiles = new(() => new ProfileService(this));
        _tokens = new(() => new TokenService(this));
        _batches = new(() => new BatchService(this));
        _locations = new(() => new LocationService(this));
        _hubVisits = new(() => new HubVisitService(this));
    }

    public RecurseCenterClient(ClientOptions options)
        : this()
    {
        _options = options;
    }
}
