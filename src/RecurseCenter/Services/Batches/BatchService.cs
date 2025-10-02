using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using RecurseCenter.Core;
using RecurseCenter.Models.Batches;

namespace RecurseCenter.Services.Batches;

public sealed class BatchService : IBatchService
{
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
        return await response.Deserialize<Batch>().ConfigureAwait(false);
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
        return await response.Deserialize<List<Batch>>().ConfigureAwait(false);
    }
}
