using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Core;

namespace RecurseCenter.Models.HubVisits;

[JsonConverter(typeof(ModelConverter<HubVisit, HubVisitFromRaw>))]
public sealed record class HubVisit : ModelBase
{
    public JsonElement? AppData
    {
        get { return ModelBase.GetNullableStruct<JsonElement>(this.RawData, "app_data"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "app_data", value);
        }
    }

    public DateTimeOffset? CreatedAt
    {
        get { return ModelBase.GetNullableStruct<DateTimeOffset>(this.RawData, "created_at"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "created_at", value);
        }
    }

    public string? CreatedByApp
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "created_by_app"); }
        init { ModelBase.Set(this._rawData, "created_by_app", value); }
    }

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
            >(this.RawData, "date"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "date", value);
        }
    }

    public string? Notes
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "notes"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "notes", value);
        }
    }

    public Person? Person
    {
        get { return ModelBase.GetNullableClass<Person>(this.RawData, "person"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "person", value);
        }
    }

    public DateTimeOffset? UpdatedAt
    {
        get { return ModelBase.GetNullableStruct<DateTimeOffset>(this.RawData, "updated_at"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "updated_at", value);
        }
    }

    public string? UpdatedByApp
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "updated_by_app"); }
        init { ModelBase.Set(this._rawData, "updated_by_app", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AppData;
        _ = this.CreatedAt;
        _ = this.CreatedByApp;
        _ = this.Date;
        _ = this.Notes;
        this.Person?.Validate();
        _ = this.UpdatedAt;
        _ = this.UpdatedByApp;
    }

    public HubVisit() { }

    public HubVisit(HubVisit hubVisit)
        : base(hubVisit) { }

    public HubVisit(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    HubVisit(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="HubVisitFromRaw.FromRawUnchecked"/>
    public static HubVisit FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class HubVisitFromRaw : IFromRaw<HubVisit>
{
    /// <inheritdoc/>
    public HubVisit FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        HubVisit.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ModelConverter<Person, PersonFromRaw>))]
public sealed record class Person : ModelBase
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Name;
    }

    public Person() { }

    public Person(Person person)
        : base(person) { }

    public Person(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Person(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PersonFromRaw.FromRawUnchecked"/>
    public static Person FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PersonFromRaw : IFromRaw<Person>
{
    /// <inheritdoc/>
    public Person FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Person.FromRawUnchecked(rawData);
}
