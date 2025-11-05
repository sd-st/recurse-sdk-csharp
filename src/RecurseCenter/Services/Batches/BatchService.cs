using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Batches;

namespace RecurseCenter.Services.Batches;

public sealed class BatchService : IBatchService
{
    public IBatchService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BatchService(this._client.WithOptions(modifier));
    }

    readonly IRecurseCenterClient _client;

    public BatchService(IRecurseCenterClient client)
    {
        _client = client;
    }

    public async Task<Batch> Retrieve(BatchRetrieveParams parameters)
    {
        HttpRequest<BatchRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
        var batch = await response.Deserialize<Batch>().ConfigureAwait(false);
        if (this._client.ResponseValidation)
        {
            batch.Validate();
        }
        return batch;
    }

    public async Task<List<Batch>> List(BatchListParams? parameters = null)
    {
        parameters ??= new();

        HttpRequest<BatchListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        using var response = await this._client.Execute(request).ConfigureAwait(false);
        var batches = await response.Deserialize<List<Batch>>().ConfigureAwait(false);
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
