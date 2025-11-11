using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Profiles;

namespace RecurseCenter.Services;

public interface IProfileService
{
    IProfileService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get a profile by person ID or email address
    /// </summary>
    Task<Profile> Retrieve(
        ProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Search and filter members of the RC community. This is the endpoint used by
    /// the RC Directory.
    /// </summary>
    Task<List<Profile>> List(
        ProfileListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the current user's profile
    /// </summary>
    Task<Profile> RetrieveCurrent(
        ProfileRetrieveCurrentParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
