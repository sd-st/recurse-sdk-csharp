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
}
