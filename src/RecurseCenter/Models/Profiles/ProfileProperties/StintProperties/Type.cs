using System.Text.Json;
using System.Text.Json.Serialization;
using System = System;

namespace RecurseCenter.Models.Profiles.ProfileProperties.StintProperties;

[JsonConverter(typeof(TypeConverter))]
public enum Type
{
    Employment,
    Retreat,
    Residency,
}

sealed class TypeConverter : JsonConverter<Type>
{
    public override Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "employment" => StintProperties.Type.Employment,
            "retreat" => StintProperties.Type.Retreat,
            "residency" => StintProperties.Type.Residency,
            _ => (Type)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Type value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                StintProperties.Type.Employment => "employment",
                StintProperties.Type.Retreat => "retreat",
                StintProperties.Type.Residency => "residency",
                _ => throw new System::ArgumentOutOfRangeException(nameof(value)),
            },
            options
        );
    }
}
