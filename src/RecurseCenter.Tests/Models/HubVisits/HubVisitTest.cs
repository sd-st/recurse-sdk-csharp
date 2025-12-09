using System;
using System.Text.Json;
using RecurseCenter.Models.HubVisits;

namespace RecurseCenter.Tests.Models.HubVisits;

public class HubVisitTest : TestBase
{
    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new HubVisit
        {
            AppData = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedByApp = "created_by_app",
            Date =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Notes = "notes",
            Person = new() { ID = 0, Name = "name" },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedByApp = "updated_by_app",
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<HubVisit>(json);

        Assert.Equal(model, deserialized);
    }
}

public class PersonTest : TestBase
{

    [Fact]
    public void Validation_Works()
    {
        var model = new Person { ID = 0, Name = "name" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Person { };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Person { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Person
        {
            // Null should be interpreted as omitted for these properties
            ID = null,
            Name = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Person
        {
            // Null should be interpreted as omitted for these properties
            ID = null,
            Name = null,
        };

        model.Validate();
    }
}
