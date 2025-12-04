using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Core;

namespace RecurseCenter.Models.Locations;

[JsonConverter(typeof(ModelConverter<Location, LocationFromRaw>))]
public sealed record class Location : ModelBase
{
    public long? ID
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawData, "id"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "id", value);
        }
    }

    public string? AsciiName
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "ascii_name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "ascii_name", value);
        }
    }

    public string? Name
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "name", value);
        }
    }

    public string? ShortName
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "short_name"); }
        init { ModelBase.Set(this._rawData, "short_name", value); }
    }

    public string? Type
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "type"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "type", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AsciiName;
        _ = this.Name;
        _ = this.ShortName;
        _ = this.Type;
    }

    public Location() { }

    public Location(Location location)
        : base(location) { }

    public Location(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Location(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LocationFromRaw.FromRawUnchecked"/>
    public static Location FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LocationFromRaw : IFromRaw<Location>
{
    /// <inheritdoc/>
    public Location FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Location.FromRawUnchecked(rawData);
}
