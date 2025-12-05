using System;
using System.Text.Json;
using RecurseCenter.Models.HubVisits;

namespace RecurseCenter.Tests.Models.HubVisits;

public class HubVisitTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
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

        JsonElement expectedAppData = JsonSerializer.Deserialize<JsonElement>("{}");
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCreatedByApp = "created_by_app";

#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        expectedDate =
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        .Parse("2019-12-27");
        string expectedNotes = "notes";
        Person expectedPerson = new() { ID = 0, Name = "name" };
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedUpdatedByApp = "updated_by_app";

        Assert.True(
            model.AppData.HasValue && JsonElement.DeepEquals(expectedAppData, model.AppData.Value)
        );
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedByApp, model.CreatedByApp);
        Assert.Equal(expectedDate, model.Date);
        Assert.Equal(expectedNotes, model.Notes);
        Assert.Equal(expectedPerson, model.Person);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedUpdatedByApp, model.UpdatedByApp);
    }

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

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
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
        Assert.NotNull(deserialized);

        JsonElement expectedAppData = JsonSerializer.Deserialize<JsonElement>("{}");
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCreatedByApp = "created_by_app";

#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        expectedDate =
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        .Parse("2019-12-27");
        string expectedNotes = "notes";
        Person expectedPerson = new() { ID = 0, Name = "name" };
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedUpdatedByApp = "updated_by_app";

        Assert.True(
            deserialized.AppData.HasValue
                && JsonElement.DeepEquals(expectedAppData, deserialized.AppData.Value)
        );
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedByApp, deserialized.CreatedByApp);
        Assert.Equal(expectedDate, deserialized.Date);
        Assert.Equal(expectedNotes, deserialized.Notes);
        Assert.Equal(expectedPerson, deserialized.Person);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedUpdatedByApp, deserialized.UpdatedByApp);
    }

    [Fact]
    public void Validation_Works()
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

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new HubVisit
        {
            CreatedByApp = "created_by_app",
            UpdatedByApp = "updated_by_app",
        };

        Assert.Null(model.AppData);
        Assert.False(model.RawData.ContainsKey("app_data"));
        Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.Date);
        Assert.False(model.RawData.ContainsKey("date"));
        Assert.Null(model.Notes);
        Assert.False(model.RawData.ContainsKey("notes"));
        Assert.Null(model.Person);
        Assert.False(model.RawData.ContainsKey("person"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new HubVisit
        {
            CreatedByApp = "created_by_app",
            UpdatedByApp = "updated_by_app",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new HubVisit
        {
            CreatedByApp = "created_by_app",
            UpdatedByApp = "updated_by_app",

            // Null should be interpreted as omitted for these properties
            AppData = null,
            CreatedAt = null,
            Date = null,
            Notes = null,
            Person = null,
            UpdatedAt = null,
        };

        Assert.Null(model.AppData);
        Assert.False(model.RawData.ContainsKey("app_data"));
        Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.Date);
        Assert.False(model.RawData.ContainsKey("date"));
        Assert.Null(model.Notes);
        Assert.False(model.RawData.ContainsKey("notes"));
        Assert.Null(model.Person);
        Assert.False(model.RawData.ContainsKey("person"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new HubVisit
        {
            CreatedByApp = "created_by_app",
            UpdatedByApp = "updated_by_app",

            // Null should be interpreted as omitted for these properties
            AppData = null,
            CreatedAt = null,
            Date = null,
            Notes = null,
            Person = null,
            UpdatedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new HubVisit
        {
            AppData = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
        };

        Assert.Null(model.CreatedByApp);
        Assert.False(model.RawData.ContainsKey("created_by_app"));
        Assert.Null(model.UpdatedByApp);
        Assert.False(model.RawData.ContainsKey("updated_by_app"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new HubVisit
        {
            AppData = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new HubVisit
        {
            AppData = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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

            CreatedByApp = null,
            UpdatedByApp = null,
        };

        Assert.Null(model.CreatedByApp);
        Assert.True(model.RawData.ContainsKey("created_by_app"));
        Assert.Null(model.UpdatedByApp);
        Assert.True(model.RawData.ContainsKey("updated_by_app"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new HubVisit
        {
            AppData = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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

            CreatedByApp = null,
            UpdatedByApp = null,
        };

        model.Validate();
    }
}

public class PersonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Person { ID = 0, Name = "name" };

        long expectedID = 0;
        string expectedName = "name";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Person { ID = 0, Name = "name" };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Person>(json);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Person { ID = 0, Name = "name" };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Person>(json);
        Assert.NotNull(deserialized);

        long expectedID = 0;
        string expectedName = "name";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
    }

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
