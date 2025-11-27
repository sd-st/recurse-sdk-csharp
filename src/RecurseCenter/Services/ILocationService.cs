using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Locations;

namespace RecurseCenter.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ILocationService
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ILocationService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Search locations
    /// </summary>
    Task<List<Location>> List(
        LocationListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
