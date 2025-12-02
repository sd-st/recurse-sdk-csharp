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
}
