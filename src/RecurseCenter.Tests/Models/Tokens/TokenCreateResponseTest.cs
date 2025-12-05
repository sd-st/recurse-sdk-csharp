using System;
using System.Text.Json;
using RecurseCenter.Models.Tokens;

namespace RecurseCenter.Tests.Models.Tokens;

public class TokenCreateResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TokenCreateResponse
        {
            ID = 0,
            Token = "token",
            Description = "description",
            LastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        long expectedID = 0;
        string expectedToken = "token";
        string expectedDescription = "description";
        DateTimeOffset expectedLastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedToken, model.Token);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedLastUsedAt, model.LastUsedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TokenCreateResponse
        {
            ID = 0,
            Token = "token",
            Description = "description",
            LastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<TokenCreateResponse>(json);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TokenCreateResponse
        {
            ID = 0,
            Token = "token",
            Description = "description",
            LastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<TokenCreateResponse>(json);
        Assert.NotNull(deserialized);

        long expectedID = 0;
        string expectedToken = "token";
        string expectedDescription = "description";
        DateTimeOffset expectedLastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedToken, deserialized.Token);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedLastUsedAt, deserialized.LastUsedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TokenCreateResponse
        {
            ID = 0,
            Token = "token",
            Description = "description",
            LastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TokenCreateResponse
        {
            LastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Token);
        Assert.False(model.RawData.ContainsKey("token"));
        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TokenCreateResponse
        {
            LastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TokenCreateResponse
        {
            LastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            ID = null,
            Token = null,
            Description = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Token);
        Assert.False(model.RawData.ContainsKey("token"));
        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TokenCreateResponse
        {
            LastUsedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            ID = null,
            Token = null,
            Description = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TokenCreateResponse
        {
            ID = 0,
            Token = "token",
            Description = "description",
        };

        Assert.Null(model.LastUsedAt);
        Assert.False(model.RawData.ContainsKey("last_used_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TokenCreateResponse
        {
            ID = 0,
            Token = "token",
            Description = "description",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TokenCreateResponse
        {
            ID = 0,
            Token = "token",
            Description = "description",

            LastUsedAt = null,
        };

        Assert.Null(model.LastUsedAt);
        Assert.True(model.RawData.ContainsKey("last_used_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TokenCreateResponse
        {
            ID = 0,
            Token = "token",
            Description = "description",

            LastUsedAt = null,
        };

        model.Validate();
    }
}
