using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.HubVisits;

namespace RecurseCenter.Services.HubVisits;

public interface IHubVisitService
{
    IHubVisitService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get a hub visit
    /// </summary>
    Task<HubVisit> Retrieve(HubVisitRetrieveParams parameters);

    /// <summary>
    /// Creates or updates a visit on this date. Notes are appended, app data is merged.
    /// </summary>
    Task<HubVisit> Update(HubVisitUpdateParams parameters);

    /// <summary>
    /// Show all visits. Ordered by date ascending.
    /// </summary>
    Task<List<HubVisit>> List(HubVisitListParams? parameters = null);

    /// <summary>
    /// Deletes the visit for the given person and date. Noop if the visit doesn't exist.
    /// </summary>
    Task Delete(HubVisitDeleteParams parameters);

    /// <summary>
    /// Replace existing notes. To remove notes, update with an empty string.
    /// </summary>
    Task<HubVisit> UpdateNotes(HubVisitUpdateNotesParams parameters);
}
