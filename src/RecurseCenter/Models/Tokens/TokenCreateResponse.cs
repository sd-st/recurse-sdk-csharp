using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Core;

namespace RecurseCenter.Models.Tokens;

[JsonConverter(typeof(ModelConverter<TokenCreateResponse, TokenCreateResponseFromRaw>))]
public sealed record class TokenCreateResponse : ModelBase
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

    public string? Token
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "token"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "token", value);
        }
    }

    public string? Description
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "description"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "description", value);
        }
    }

    public DateTimeOffset? LastUsedAt
    {
        get { return ModelBase.GetNullableStruct<DateTimeOffset>(this.RawData, "last_used_at"); }
        init { ModelBase.Set(this._rawData, "last_used_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Token;
        _ = this.Description;
        _ = this.LastUsedAt;
    }

    public TokenCreateResponse() { }

    public TokenCreateResponse(TokenCreateResponse tokenCreateResponse)
        : base(tokenCreateResponse) { }

    public TokenCreateResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TokenCreateResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TokenCreateResponseFromRaw.FromRawUnchecked"/>
    public static TokenCreateResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TokenCreateResponseFromRaw : IFromRaw<TokenCreateResponse>
{
    /// <inheritdoc/>
    public TokenCreateResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TokenCreateResponse.FromRawUnchecked(rawData);
}
