using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Locations;

namespace RecurseCenter.Services.Locations;

public interface ILocationService
{
    ILocationService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Search locations
    /// </summary>
    Task<List<Location>> List(
        LocationListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
