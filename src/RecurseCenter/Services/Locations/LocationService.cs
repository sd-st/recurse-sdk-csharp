using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Locations;

namespace RecurseCenter.Services.Locations;

public sealed class LocationService : ILocationService
{
    public ILocationService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new LocationService(this._client.WithOptions(modifier));
    }

    readonly IRecurseCenterClient _client;

    public LocationService(IRecurseCenterClient client)
    {
        _client = client;
    }

    public async Task<List<Location>> List(LocationListParams? parameters = null)
    {
        parameters ??= new();

        HttpRequest<LocationListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
        var locations = await response.Deserialize<List<Location>>().ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            foreach (var item in locations)
            {
                item.Validate();
            }
        }
        return locations;
    }
}
