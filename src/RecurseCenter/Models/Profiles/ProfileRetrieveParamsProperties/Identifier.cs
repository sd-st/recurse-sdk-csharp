using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Exceptions;
using IdentifierVariants = RecurseCenter.Models.Profiles.ProfileRetrieveParamsProperties.IdentifierVariants;

namespace RecurseCenter.Models.Profiles.ProfileRetrieveParamsProperties;

[JsonConverter(typeof(IdentifierConverter))]
public abstract record class Identifier
{
    internal Identifier() { }

    public static implicit operator Identifier(long value) => new IdentifierVariants::Long(value);

    public static implicit operator Identifier(string value) =>
        new IdentifierVariants::String(value);

    public bool TryPickLong([NotNullWhen(true)] out long? value)
    {
        value = (this as IdentifierVariants::Long)?.Value;
        return value != null;
    }

    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = (this as IdentifierVariants::String)?.Value;
        return value != null;
    }

    public void Switch(
        Action<IdentifierVariants::Long> @long,
        Action<IdentifierVariants::String> @string
    )
    {
        switch (this)
        {
            case IdentifierVariants::Long inner:
                @long(inner);
                break;
            case IdentifierVariants::String inner:
                @string(inner);
                break;
            default:
                throw new RecurseCenterInvalidDataException(
                    "Data did not match any variant of Identifier"
                );
        }
    }

    public T Match<T>(
        Func<IdentifierVariants::Long, T> @long,
        Func<IdentifierVariants::String, T> @string
    )
    {
        return this switch
        {
            IdentifierVariants::Long inner => @long(inner),
            IdentifierVariants::String inner => @string(inner),
            _ => throw new RecurseCenterInvalidDataException(
                "Data did not match any variant of Identifier"
            ),
        };
    }

    public abstract void Validate();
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
            return new IdentifierVariants::Long(
                JsonSerializer.Deserialize<long>(ref reader, options)
            );
        }
        catch (JsonException e)
        {
            exceptions.Add(
                new RecurseCenterInvalidDataException(
                    "Data does not match union variant IdentifierVariants::Long",
                    e
                )
            );
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(ref reader, options);
            if (deserialized != null)
            {
                return new IdentifierVariants::String(deserialized);
            }
        }
        catch (JsonException e)
        {
            exceptions.Add(
                new RecurseCenterInvalidDataException(
                    "Data does not match union variant IdentifierVariants::String",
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
        object variant = value switch
        {
            IdentifierVariants::Long(var @long) => @long,
            IdentifierVariants::String(var @string) => @string,
            _ => throw new RecurseCenterInvalidDataException(
                "Data did not match any variant of Identifier"
            ),
        };
        JsonSerializer.Serialize(writer, variant, options);
    }
}
