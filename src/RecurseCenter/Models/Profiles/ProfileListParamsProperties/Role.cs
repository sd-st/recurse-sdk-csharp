using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Exceptions;

namespace RecurseCenter.Models.Profiles.ProfileListParamsProperties;

/// <summary>
/// Filter to people who have a stint of a certain type
/// </summary>
[JsonConverter(typeof(RoleConverter))]
public enum Role
{
    Recurser,
    Resident,
    Facilitator,
    Faculty,
}

sealed class RoleConverter : JsonConverter<Role>
{
    public override Role Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "recurser" => Role.Recurser,
            "resident" => Role.Resident,
            "facilitator" => Role.Facilitator,
            "faculty" => Role.Faculty,
            _ => (Role)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Role value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Role.Recurser => "recurser",
                Role.Resident => "resident",
                Role.Facilitator => "facilitator",
                Role.Faculty => "faculty",
                _ => throw new RecurseCenterInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
