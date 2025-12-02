using System;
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
}
