using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Batches;

namespace RecurseCenter.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBatchService
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBatchService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Gets info about a specific batch
    /// </summary>
    Task<Batch> Retrieve(
        BatchRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BatchRetrieveParams, CancellationToken)"/>
    Task<Batch> Retrieve(
        long batchID,
        BatchRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns an array of all batches up to and including the current batch, with
    /// the most recent batch first. Future batches are not included.
    /// </summary>
    Task<List<Batch>> List(
        BatchListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
