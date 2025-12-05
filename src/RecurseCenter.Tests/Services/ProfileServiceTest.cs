using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services;

public class ProfileServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var profile = await this.client.Profiles.Retrieve(0);
        profile.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Profiles.List();
        foreach (var item in page)
        {
            item.Validate();
        }
    }

    [Fact]
    public async Task RetrieveCurrent_Works()
    {
        var profile = await this.client.Profiles.RetrieveCurrent();
        profile.Validate();
    }
}
