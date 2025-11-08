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

    public override System::Uri Url(IRecurseCenterClient client)
    {
        return new System::UriBuilder(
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

[JsonConverter(typeof(IdentifierConverter))]
public record class Identifier
{
    public object Value { get; private init; }

    public Identifier(long value)
    {
        Value = value;
    }

    public Identifier(string value)
    {
        Value = value;
    }

    Identifier(UnknownVariant value)
    {
        Value = value;
    }

    public static Identifier CreateUnknownVariant(JsonElement value)
    {
        return new(new UnknownVariant(value));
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
        if (this.Value is UnknownVariant)
        {
            throw new RecurseCenterInvalidDataException(
                "Data did not match any variant of Identifier"
            );
        }
    }

    record struct UnknownVariant(JsonElement value);
}

sealed class IdentifierConverter : JsonConverter<Identifier>
{
    public override Identifier? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        List<RecurseCenterInvalidDataException> exceptions = [];

        try
        {
            return new Identifier(JsonSerializer.Deserialize<long>(ref reader, options));
        }
        catch (System::Exception e)
            when (e is JsonException || e is RecurseCenterInvalidDataException)
        {
            exceptions.Add(
                new RecurseCenterInvalidDataException("Data does not match union variant 'long'", e)
            );
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(ref reader, options);
            if (deserialized != null)
            {
                return new Identifier(deserialized);
            }
        }
        catch (System::Exception e)
            when (e is JsonException || e is RecurseCenterInvalidDataException)
        {
            exceptions.Add(
                new RecurseCenterInvalidDataException(
                    "Data does not match union variant 'string'",
                    e
                )
            );
        }

        throw new System::AggregateException(exceptions);
    }

    public override void Write(
        Utf8JsonWriter writer,
        Identifier value,
        JsonSerializerOptions options
    )
    {
        object variant = value.Value;
        JsonSerializer.Serialize(writer, variant, options);
    }
}
