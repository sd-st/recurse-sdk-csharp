using System.Collections.Generic;
using System.Threading.Tasks;
using RecurseCenter.Models.Batches;

namespace RecurseCenter.Services.Batches;

public interface IBatchService
{
    /// <summary>
    /// Gets info about a specific batch
    /// </summary>
    Task<Batch> Retrieve(BatchRetrieveParams parameters);

    /// <summary>
    /// Returns an array of all batches up to and including the current batch, with
    /// the most recent batch first. Future batches are not included.
    /// </summary>
    Task<List<Batch>> List(BatchListParams? parameters = null);
}
