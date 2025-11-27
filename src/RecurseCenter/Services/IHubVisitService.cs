using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.HubVisits;

namespace RecurseCenter.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IHubVisitService
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IHubVisitService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get a hub visit
    /// </summary>
    Task<HubVisit> Retrieve(
        HubVisitRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(HubVisitRetrieveParams, CancellationToken)"/>
    Task<HubVisit> Retrieve(
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        date,
        HubVisitRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates or updates a visit on this date. Notes are appended, app data is merged.
    /// </summary>
    Task<HubVisit> Update(
        HubVisitUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(HubVisitUpdateParams, CancellationToken)"/>
    Task<HubVisit> Update(
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        date,
        HubVisitUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Show all visits. Ordered by date ascending.
    /// </summary>
    Task<List<HubVisit>> List(
        HubVisitListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes the visit for the given person and date. Noop if the visit doesn't exist.
    /// </summary>
    Task Delete(HubVisitDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(HubVisitDeleteParams, CancellationToken)"/>
    Task Delete(
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        date,
        HubVisitDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace existing notes. To remove notes, update with an empty string.
    /// </summary>
    Task<HubVisit> UpdateNotes(
        HubVisitUpdateNotesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateNotes(HubVisitUpdateNotesParams, CancellationToken)"/>
    Task<HubVisit> UpdateNotes(
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        date,
        HubVisitUpdateNotesParams parameters,
        CancellationToken cancellationToken = default
    );
}
