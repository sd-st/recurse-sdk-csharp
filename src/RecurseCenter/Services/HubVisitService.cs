using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Exceptions;
using RecurseCenter.Models.HubVisits;

namespace RecurseCenter.Services;

/// <inheritdoc />
public sealed class HubVisitService : IHubVisitService
{
    /// <inheritdoc/>
    public IHubVisitService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new HubVisitService(this._client.WithOptions(modifier));
    }

    readonly IRecurseCenterClient _client;

    public HubVisitService(IRecurseCenterClient client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HubVisit> Retrieve(
        HubVisitRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Date == null)
        {
            throw new RecurseCenterInvalidDataException("'parameters.Date' cannot be null");
        }

        HttpRequest<HubVisitRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var hubVisit = await response
            .Deserialize<HubVisit>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            hubVisit.Validate();
        }
        return hubVisit;
    }

    /// <inheritdoc/>
    public async Task<HubVisit> Retrieve(
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        date,
        HubVisitRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.Retrieve(parameters with { Date = date }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HubVisit> Update(
        HubVisitUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Date == null)
        {
            throw new RecurseCenterInvalidDataException("'parameters.Date' cannot be null");
        }

        HttpRequest<HubVisitUpdateParams> request = new()
        {
            Method = RecurseCenterClient.PatchMethod,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var hubVisit = await response
            .Deserialize<HubVisit>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            hubVisit.Validate();
        }
        return hubVisit;
    }

    /// <inheritdoc/>
    public async Task<HubVisit> Update(
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        date,
        HubVisitUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.Update(parameters with { Date = date }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<List<HubVisit>> List(
        HubVisitListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<HubVisitListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var page = await response
            .Deserialize<List<HubVisit>>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            foreach (var item in page)
            {
                item.Validate();
            }
        }
        return page;
    }

    /// <inheritdoc/>
    public async Task Delete(
        HubVisitDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Date == null)
        {
            throw new RecurseCenterInvalidDataException("'parameters.Date' cannot be null");
        }

        HttpRequest<HubVisitDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task Delete(
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        date,
        HubVisitDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        await this.Delete(parameters with { Date = date }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HubVisit> UpdateNotes(
        HubVisitUpdateNotesParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Date == null)
        {
            throw new RecurseCenterInvalidDataException("'parameters.Date' cannot be null");
        }

        HttpRequest<HubVisitUpdateNotesParams> request = new()
        {
            Method = RecurseCenterClient.PatchMethod,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var hubVisit = await response
            .Deserialize<HubVisit>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            hubVisit.Validate();
        }
        return hubVisit;
    }

    /// <inheritdoc/>
    public async Task<HubVisit> UpdateNotes(
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        date,
        HubVisitUpdateNotesParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.UpdateNotes(parameters with { Date = date }, cancellationToken);
    }
}
