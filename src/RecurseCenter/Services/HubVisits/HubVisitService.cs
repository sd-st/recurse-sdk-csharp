using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.HubVisits;

namespace RecurseCenter.Services.HubVisits;

public sealed class HubVisitService : IHubVisitService
{
    public IHubVisitService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new HubVisitService(this._client.WithOptions(modifier));
    }

    readonly IRecurseCenterClient _client;

    public HubVisitService(IRecurseCenterClient client)
    {
        _client = client;
    }

    public async Task<HubVisit> Retrieve(HubVisitRetrieveParams parameters)
    {
        HttpRequest<HubVisitRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
        var hubVisit = await response.Deserialize<HubVisit>().ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            hubVisit.Validate();
        }
        return hubVisit;
    }

    public async Task<HubVisit> Update(HubVisitUpdateParams parameters)
    {
        HttpRequest<HubVisitUpdateParams> request = new()
        {
            Method = HttpMethod.Patch,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
        var hubVisit = await response.Deserialize<HubVisit>().ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            hubVisit.Validate();
        }
        return hubVisit;
    }

    public async Task<List<HubVisit>> List(HubVisitListParams? parameters = null)
    {
        parameters ??= new();

        HttpRequest<HubVisitListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
        var page = await response.Deserialize<List<HubVisit>>().ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            foreach (var item in page)
            {
                item.Validate();
            }
        }
        return page;
    }

    public async Task Delete(HubVisitDeleteParams parameters)
    {
        HttpRequest<HubVisitDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
    }

    public async Task<HubVisit> UpdateNotes(HubVisitUpdateNotesParams parameters)
    {
        HttpRequest<HubVisitUpdateNotesParams> request = new()
        {
            Method = HttpMethod.Patch,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
        var hubVisit = await response.Deserialize<HubVisit>().ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            hubVisit.Validate();
        }
        return hubVisit;
    }
}
