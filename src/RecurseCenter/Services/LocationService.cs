using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Locations;

namespace RecurseCenter.Services;

/// <inheritdoc />
public sealed class LocationService : ILocationService
{
    /// <inheritdoc/>
    public ILocationService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new LocationService(this._client.WithOptions(modifier));
    }

    readonly IRecurseCenterClient _client;

    public LocationService(IRecurseCenterClient client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<List<Location>> List(
        LocationListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<LocationListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var locations = await response
            .Deserialize<List<Location>>(cancellationToken)
            .ConfigureAwait(false);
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
