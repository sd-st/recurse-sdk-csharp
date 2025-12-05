using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using RecurseCenter.Core;

namespace RecurseCenter.Models.HubVisits;

/// <summary>
/// Show all visits. Ordered by date ascending.
/// </summary>
public sealed record class HubVisitListParams : ParamsBase
{
    /// <summary>
    /// Only show visits on this date
    /// </summary>
    public
#if NET
    DateOnly
#else
    DateTimeOffset
#endif
    ? Date
    {
        get { return ModelBase.GetNullableStruct<
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            >(this.RawQueryData, "date"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "date", value);
        }
    }

    /// <summary>
    /// Inclusive
    /// </summary>
    public
#if NET
    DateOnly
#else
    DateTimeOffset
#endif
    ? EndDate
    {
        get { return ModelBase.GetNullableStruct<
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            >(this.RawQueryData, "end_date"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "end_date", value);
        }
    }

    /// <summary>
    /// Page number
    /// </summary>
    public long? Page
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawQueryData, "page"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "page", value);
        }
    }

    /// <summary>
    /// Results per page
    /// </summary>
    public long? PerPage
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawQueryData, "per_page"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "per_page", value);
        }
    }

    /// <summary>
    /// Filter to a specific person
    /// </summary>
    public long? PersonID
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawQueryData, "person_id"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "person_id", value);
        }
    }

    /// <summary>
    /// Inclusive; defaults to today in America/New_York
    /// </summary>
    public
#if NET
    DateOnly
#else
    DateTimeOffset
#endif
    ? StartDate
    {
        get { return ModelBase.GetNullableStruct<
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            >(this.RawQueryData, "start_date"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "start_date", value);
        }
    }

    public HubVisitListParams() { }

    public HubVisitListParams(HubVisitListParams hubVisitListParams)
        : base(hubVisitListParams) { }

    public HubVisitListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = [.. rawHeaderData];
        this._rawQueryData = [.. rawQueryData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    HubVisitListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = [.. rawHeaderData];
        this._rawQueryData = [.. rawQueryData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRaw.FromRawUnchecked"/>
    public static HubVisitListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
        );
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/hub_visits")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }
}
