using System.Net.Http;
using RecurseCenter.Core;
using System = System;

namespace RecurseCenter.Models.Profiles;

/// <summary>
/// Get the current user's profile
/// </summary>
public sealed record class ProfileRetrieveCurrentParams : ParamsBase
{
    public override System::Uri Url(IRecurseCenterClient client)
    {
        return new System::UriBuilder(client.BaseUrl.ToString().TrimEnd('/') + "/profiles/me")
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
