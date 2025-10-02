using System;
using System.Net.Http;
using RecurseCenter.Core;

namespace RecurseCenter.Models.HubVisits;

/// <summary>
/// Deletes the visit for the given person and date. Noop if the visit doesn't exist.
/// </summary>
public sealed record class HubVisitDeleteParams : ParamsBase
{
    public required long PersonID;

    public required DateOnly Date;

    public override Uri Url(IRecurseCenterClient client)
    {
        return new UriBuilder(
            client.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/hub_visits/{0}/{1}", this.PersonID, this.Date)
        )
        {
            Query = this.QueryString(client),
        }.Uri;
    }

    internal override void AddHeadersToRequest(
        HttpRequestMessage request,
        IRecurseCenterClient client
    )
    {
        ParamsBase.AddDefaultHeaders(request, client);
        foreach (var item in this.HeaderProperties)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }
}
