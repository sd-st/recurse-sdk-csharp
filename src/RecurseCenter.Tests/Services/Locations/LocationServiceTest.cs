using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services.Locations;

public class LocationServiceTest : TestBase
{
    [Fact(Skip = "Prism tests are disabled")]
    public async Task List_Works()
    {
        var locations = await this.client.Locations.List();
        foreach (var item in locations)
        {
            item.Validate();
        }
    }
}
