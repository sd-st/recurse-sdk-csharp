using System;
using System.Net.Http;

namespace RecurseCenter.Models.Batches;

/// <summary>
/// Returns an array of all batches up to and including the current batch, with the
/// most recent batch first. Future batches are not included.
/// </summary>
public sealed record class BatchListParams : ParamsBase
{
    public override Uri Url(IRecurseCenterClient client)
    {
        return new UriBuilder(client.BaseUrl.ToString().TrimEnd('/') + "/batches")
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
