using System;
using System.Net.Http;

namespace RecurseCenter.Models.Batches;

/// <summary>
/// Gets info about a specific batch
/// </summary>
public sealed record class BatchRetrieveParams : ParamsBase
{
    public required long BatchID;

    public override Uri Url(IRecurseCenterClient client)
    {
        return new UriBuilder(
            client.BaseUrl.ToString().TrimEnd('/') + string.Format("/batches/{0}", this.BatchID)
        )
        {
            Query = this.QueryString(client),
        }.Uri;
    }

    public void AddHeadersToRequest(HttpRequestMessage request, IRecurseCenterClient client)
    {
        ParamsBase.AddDefaultHeaders(request, client);
        foreach (var item in this.HeaderProperties)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }
}
