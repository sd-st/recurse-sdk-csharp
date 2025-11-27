using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Exceptions;
using RecurseCenter.Models.Batches;

namespace RecurseCenter.Services;

/// <inheritdoc />
public sealed class BatchService : IBatchService
{
    /// <inheritdoc/>
    public IBatchService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BatchService(this._client.WithOptions(modifier));
    }

    readonly IRecurseCenterClient _client;

    public BatchService(IRecurseCenterClient client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<Batch> Retrieve(
        BatchRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.BatchID == null)
        {
            throw new RecurseCenterInvalidDataException("'parameters.BatchID' cannot be null");
        }

        HttpRequest<BatchRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var batch = await response.Deserialize<Batch>(cancellationToken).ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            batch.Validate();
        }
        return batch;
    }

    /// <inheritdoc/>
    public async Task<Batch> Retrieve(
        long batchID,
        BatchRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return await this.Retrieve(parameters with { BatchID = batchID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<List<Batch>> List(
        BatchListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<BatchListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this
            ._client.Execute(request, cancellationToken)
            .ConfigureAwait(false);
        var batches = await response
            .Deserialize<List<Batch>>(cancellationToken)
            .ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            foreach (var item in batches)
            {
                item.Validate();
            }
        }
        return batches;
    }
}
