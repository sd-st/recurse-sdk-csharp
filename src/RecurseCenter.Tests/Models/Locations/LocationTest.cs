using System.Text.Json;
using RecurseCenter.Models.Locations;

namespace RecurseCenter.Tests.Models.Locations;

public class LocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Location
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            ShortName = "short_name",
            Type = "type",
        };

        long expectedID = 0;
        string expectedAsciiName = "ascii_name";
        string expectedName = "name";
        string expectedShortName = "short_name";
        string expectedType = "type";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAsciiName, model.AsciiName);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedShortName, model.ShortName);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Location
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            ShortName = "short_name",
            Type = "type",
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Location>(json);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Location
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            ShortName = "short_name",
            Type = "type",
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Location>(json);
        Assert.NotNull(deserialized);

        long expectedID = 0;
        string expectedAsciiName = "ascii_name";
        string expectedName = "name";
        string expectedShortName = "short_name";
        string expectedType = "type";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAsciiName, deserialized.AsciiName);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedShortName, deserialized.ShortName);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Location
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            ShortName = "short_name",
            Type = "type",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Location { ShortName = "short_name" };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.AsciiName);
        Assert.False(model.RawData.ContainsKey("ascii_name"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Location { ShortName = "short_name" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Location
        {
            ShortName = "short_name",

            // Null should be interpreted as omitted for these properties
            ID = null,
            AsciiName = null,
            Name = null,
            Type = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.AsciiName);
        Assert.False(model.RawData.ContainsKey("ascii_name"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Location
        {
            ShortName = "short_name",

            // Null should be interpreted as omitted for these properties
            ID = null,
            AsciiName = null,
            Name = null,
            Type = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Location
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            Type = "type",
        };

        Assert.Null(model.ShortName);
        Assert.False(model.RawData.ContainsKey("short_name"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Location
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            Type = "type",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Location
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            Type = "type",

            ShortName = null,
        };

        Assert.Null(model.ShortName);
        Assert.True(model.RawData.ContainsKey("short_name"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Location
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            Type = "type",

            ShortName = null,
        };

        model.Validate();
    }
}
