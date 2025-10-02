using System;
using System.Net.Http;
using RecurseCenter.Core;
using RecurseCenter.Models.Profiles.ProfileRetrieveParamsProperties;

namespace RecurseCenter.Models.Profiles;

/// <summary>
/// Get a profile by person ID or email address
/// </summary>
public sealed record class ProfileRetrieveParams : ParamsBase
{
    public required Identifier Identifier;

    public override Uri Url(IRecurseCenterClient client)
    {
        return new UriBuilder(
            client.BaseUrl.ToString().TrimEnd('/') + string.Format("/profiles/{0}", this.Identifier)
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
