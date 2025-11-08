using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using Profiles = RecurseCenter.Models.Profiles;

namespace RecurseCenter.Services.Profiles;

public interface IProfileService
{
    IProfileService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get a profile by person ID or email address
    /// </summary>
    Task<Profiles::Profile> Retrieve(
        Profiles::ProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Search and filter members of the RC community. This is the endpoint used by
    /// the RC Directory.
    /// </summary>
    Task<List<Profiles::Profile>> List(
        Profiles::ProfileListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the current user's profile
    /// </summary>
    Task<Profiles::Profile> RetrieveCurrent(
        Profiles::ProfileRetrieveCurrentParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
