using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Core;
using RecurseCenter.Exceptions;
using System = System;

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
        get { return ModelBase.GetNullableStruct<long>(this.RawQueryData, "batch_id"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "batch_id", value);
        }
    }

    /// <summary>
    /// Limit the number of results returned
    /// </summary>
    public long? Limit
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawQueryData, "limit"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "limit", value);
        }
    }

    /// <summary>
    /// Filter to people who live near this location
    /// </summary>
    public long? LocationID
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawQueryData, "location_id"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "location_id", value);
        }
    }

    /// <summary>
    /// Offset the results by provided value for purposes of pagination
    /// </summary>
    public long? Offset
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawQueryData, "offset"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "offset", value);
        }
    }

    /// <summary>
    /// Search by name, skills, profile questions. An empty query will cause results
    /// to be returned in descending order by profile creation date.
    /// </summary>
    public string? Query
    {
        get { return ModelBase.GetNullableClass<string>(this.RawQueryData, "query"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "query", value);
        }
    }

    /// <summary>
    /// Filter to people who have a stint of a certain type
    /// </summary>
    public ApiEnum<string, Role>? Role
    {
        get { return ModelBase.GetNullableClass<ApiEnum<string, Role>>(this.RawQueryData, "role"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "role", value);
        }
    }

    /// <summary>
    /// Narrow the search space to a certain group of people
    /// </summary>
    public ApiEnum<string, Scope>? Scope
    {
        get
        {
            return ModelBase.GetNullableClass<ApiEnum<string, Scope>>(this.RawQueryData, "scope");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawQueryData, "scope", value);
        }
    }

    public ProfileListParams() { }

    public ProfileListParams(ProfileListParams profileListParams)
        : base(profileListParams) { }

    public ProfileListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = [.. rawHeaderData];
        this._rawQueryData = [.. rawQueryData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProfileListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = [.. rawHeaderData];
        this._rawQueryData = [.. rawQueryData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRaw.FromRawUnchecked"/>
    public static ProfileListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
        );
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/profiles")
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

/// <summary>
/// Filter to people who have a stint of a certain type
/// </summary>
[JsonConverter(typeof(RoleConverter))]
public enum Role
{
    Recurser,
    Resident,
    Facilitator,
    Faculty,
}

sealed class RoleConverter : JsonConverter<Role>
{
    public override Role Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "recurser" => Role.Recurser,
            "resident" => Role.Resident,
            "facilitator" => Role.Facilitator,
            "faculty" => Role.Faculty,
            _ => (Role)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Role value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Role.Recurser => "recurser",
                Role.Resident => "resident",
                Role.Facilitator => "facilitator",
                Role.Faculty => "faculty",
                _ => throw new RecurseCenterInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Narrow the search space to a certain group of people
/// </summary>
[JsonConverter(typeof(ScopeConverter))]
public enum Scope
{
    Current,
    Overlap,
}

sealed class ScopeConverter : JsonConverter<Scope>
{
    public override Scope Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "current" => Scope.Current,
            "overlap" => Scope.Overlap,
            _ => (Scope)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Scope value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Scope.Current => "current",
                Scope.Overlap => "overlap",
                _ => throw new RecurseCenterInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
