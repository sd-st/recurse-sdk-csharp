using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Exceptions;

namespace RecurseCenter.Models.Profiles.ProfileListParamsProperties;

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
        Type typeToConvert,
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
