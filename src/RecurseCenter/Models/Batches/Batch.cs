using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Core;

namespace RecurseCenter.Models.Batches;

[JsonConverter(typeof(ModelConverter<Batch, BatchFromRaw>))]
public sealed record class Batch : ModelBase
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
            >(this.RawData, "end_date"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "end_date", value);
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
            >(this.RawData, "start_date"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "start_date", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.EndDate;
        _ = this.Name;
        _ = this.StartDate;
    }

    public Batch() { }

    public Batch(Batch batch)
        : base(batch) { }

    public Batch(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Batch(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BatchFromRaw.FromRawUnchecked"/>
    public static Batch FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BatchFromRaw : IFromRaw<Batch>
{
    /// <inheritdoc/>
    public Batch FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Batch.FromRawUnchecked(rawData);
}
