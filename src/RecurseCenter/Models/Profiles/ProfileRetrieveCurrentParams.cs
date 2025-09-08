using System;
using System.Net.Http;

namespace RecurseCenter.Models.Profiles;

/// <summary>
/// Get the current user's profile
/// </summary>
public sealed record class ProfileRetrieveCurrentParams : ParamsBase
{
    public override Uri Url(IRecurseCenterClient client)
    {
        return new UriBuilder(client.BaseUrl.ToString().TrimEnd('/') + "/profiles/me")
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
