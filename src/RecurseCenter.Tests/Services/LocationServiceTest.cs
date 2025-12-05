using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services;

public class LocationServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var locations = await this.client.Locations.List();
        foreach (var item in locations)
        {
            item.Validate();
        }
    }
}
