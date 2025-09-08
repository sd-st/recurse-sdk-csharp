using System.Collections.Generic;
using System.Threading.Tasks;
using RecurseCenter.Models.Profiles;

namespace RecurseCenter.Services.Profiles;

public interface IProfileService
{
    /// <summary>
    /// Get a profile by person ID or email address
    /// </summary>
    Task<Profile> Retrieve(ProfileRetrieveParams parameters);

    /// <summary>
    /// Search and filter members of the RC community. This is the endpoint used
    /// by the RC Directory.
    /// </summary>
    Task<List<Profile>> List(ProfileListParams? parameters = null);

    /// <summary>
    /// Get the current user's profile
    /// </summary>
    Task<Profile> RetrieveCurrent(ProfileRetrieveCurrentParams? parameters = null);
}
