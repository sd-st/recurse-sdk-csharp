using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Exceptions;

namespace RecurseCenter.Models.Profiles.ProfileRetrieveParamsProperties;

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

    public void Switch(Action<long> @long, Action<string> @string)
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

    public T Match<T>(Func<long, T> @long, Func<string, T> @string)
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

    public void Validate()
    {
        if (this.Value is not UnknownVariant)
        {
            throw new RecurseCenterInvalidDataException(
                "Data did not match any variant of Identifier"
            );
        }
    }

    private record struct UnknownVariant(JsonElement value);
}

sealed class IdentifierConverter : JsonConverter<Identifier>
{
    public override Identifier? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        List<RecurseCenterInvalidDataException> exceptions = [];

        try
        {
            return new Identifier(JsonSerializer.Deserialize<long>(ref reader, options));
        }
        catch (Exception e) when (e is JsonException || e is RecurseCenterInvalidDataException)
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
        catch (Exception e) when (e is JsonException || e is RecurseCenterInvalidDataException)
        {
            exceptions.Add(
                new RecurseCenterInvalidDataException(
                    "Data does not match union variant 'string'",
                    e
                )
            );
        }

        throw new AggregateException(exceptions);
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
