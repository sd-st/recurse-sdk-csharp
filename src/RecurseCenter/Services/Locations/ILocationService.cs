using System.Collections.Generic;
using System.Threading.Tasks;
using RecurseCenter.Models.Locations;

namespace RecurseCenter.Services.Locations;

public interface ILocationService
{
    /// <summary>
    /// Search locations
    /// </summary>
    Task<List<Location>> List(LocationListParams? parameters = null);
}
