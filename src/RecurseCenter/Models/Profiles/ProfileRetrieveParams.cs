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
/// Get a profile by person ID or email address
/// </summary>
public sealed record class ProfileRetrieveParams : ParamsBase
{
    public required Identifier Identifier { get; init; }

    public ProfileRetrieveParams() { }

    public ProfileRetrieveParams(
        IReadOnlyDictionary<string, JsonElement> headerProperties,
        IReadOnlyDictionary<string, JsonElement> queryProperties
    )
    {
        this._headerProperties = [.. headerProperties];
        this._queryProperties = [.. queryProperties];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProfileRetrieveParams(
        FrozenDictionary<string, JsonElement> headerProperties,
        FrozenDictionary<string, JsonElement> queryProperties
    )
    {
        this._headerProperties = [.. headerProperties];
        this._queryProperties = [.. queryProperties];
    }
#pragma warning restore CS8618

    public static ProfileRetrieveParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> headerProperties,
        IReadOnlyDictionary<string, JsonElement> queryProperties
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(headerProperties),
            FrozenDictionary.ToFrozenDictionary(queryProperties)
        );
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/profiles/{0}", this.Identifier)
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.HeaderProperties)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }
}

[JsonConverter(typeof(IdentifierConverter))]
public record class Identifier
{
    public object? Value { get; } = null;

    JsonElement? _json = null;

    public JsonElement Json
    {
        get { return this._json ??= JsonSerializer.SerializeToElement(this.Value); }
    }

    public Identifier(long value, JsonElement? json = null)
    {
        this.Value = value;
        this._json = json;
    }

    public Identifier(string value, JsonElement? json = null)
    {
        this.Value = value;
        this._json = json;
    }

    public Identifier(JsonElement json)
    {
        this._json = json;
    }

    public bool TryPickLong([NotNullWhen(true)] out long? value)
    {
        value = this.Value as long?;
        return value != null;
    }

    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
    }

    public void Switch(System::Action<long> @long, System::Action<string> @string)
    {
        switch (this.Value)
        {
            case long value:
                @long(value);
                break;
            case string value:
                @string(value);
                break;
            default:
                throw new RecurseCenterInvalidDataException(
                    "Data did not match any variant of Identifier"
                );
        }
    }

    public T Match<T>(System::Func<long, T> @long, System::Func<string, T> @string)
    {
        return this.Value switch
        {
            long value => @long(value),
            string value => @string(value),
            _ => throw new RecurseCenterInvalidDataException(
                "Data did not match any variant of Identifier"
            ),
        };
    }

    public static implicit operator Identifier(long value) => new(value);

    public static implicit operator Identifier(string value) => new(value);

    public void Validate()
    {
        if (this.Value == null)
        {
            throw new RecurseCenterInvalidDataException(
                "Data did not match any variant of Identifier"
            );
        }
    }
}

sealed class IdentifierConverter : JsonConverter<Identifier>
{
    public override Identifier? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var json = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            return new(JsonSerializer.Deserialize<long>(json, options));
        }
        catch (System::Exception e)
            when (e is JsonException || e is RecurseCenterInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(json, options);
            if (deserialized != null)
            {
                return new(deserialized, json);
            }
        }
        catch (System::Exception e)
            when (e is JsonException || e is RecurseCenterInvalidDataException)
        {
            // ignore
        }

        return new(json);
    }

    public override void Write(
        Utf8JsonWriter writer,
        Identifier value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
