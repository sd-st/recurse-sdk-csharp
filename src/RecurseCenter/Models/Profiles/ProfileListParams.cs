using System;
using System.Net.Http;
using System.Text.Json;
using RecurseCenter.Core;
using RecurseCenter.Models.Profiles.ProfileListParamsProperties;

namespace RecurseCenter.Models.Profiles;

/// <summary>
/// Search and filter members of the RC community. This is the endpoint used by the
/// RC Directory.
/// </summary>
public sealed record class ProfileListParams : ParamsBase
{
    /// <summary>
    /// Filter to people who have a stint for this batch ID
    /// </summary>
    public long? BatchID
    {
        get
        {
            if (!this.QueryProperties.TryGetValue("batch_id", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.QueryProperties["batch_id"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    /// <summary>
    /// Limit the number of results returned
    /// </summary>
    public long? Limit
    {
        get
        {
            if (!this.QueryProperties.TryGetValue("limit", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.QueryProperties["limit"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    /// <summary>
    /// Filter to people who live near this location
    /// </summary>
    public long? LocationID
    {
        get
        {
            if (!this.QueryProperties.TryGetValue("location_id", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.QueryProperties["location_id"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    /// <summary>
    /// Offset the results by provided value for purposes of pagination
    /// </summary>
    public long? Offset
    {
        get
        {
            if (!this.QueryProperties.TryGetValue("offset", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.QueryProperties["offset"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    /// <summary>
    /// Search by name, skills, profile questions. An empty query will cause results
    /// to be returned in descending order by profile creation date.
    /// </summary>
    public string? Query
    {
        get
        {
            if (!this.QueryProperties.TryGetValue("query", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.QueryProperties["query"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    /// <summary>
    /// Filter to people who have a stint of a certain type
    /// </summary>
    public ApiEnum<string, Role>? Role
    {
        get
        {
            if (!this.QueryProperties.TryGetValue("role", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<ApiEnum<string, Role>?>(
                element,
                ModelBase.SerializerOptions
            );
        }
        set
        {
            this.QueryProperties["role"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    /// <summary>
    /// Narrow the search space to a certain group of people
    /// </summary>
    public ApiEnum<string, Scope>? Scope
    {
        get
        {
            if (!this.QueryProperties.TryGetValue("scope", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<ApiEnum<string, Scope>?>(
                element,
                ModelBase.SerializerOptions
            );
        }
        set
        {
            this.QueryProperties["scope"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public override Uri Url(IRecurseCenterClient client)
    {
        return new UriBuilder(client.BaseUrl.ToString().TrimEnd('/') + "/profiles")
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
