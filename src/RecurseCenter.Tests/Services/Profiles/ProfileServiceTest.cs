using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services.Profiles;

public class ProfileServiceTest : TestBase
{
    [Fact(Skip = "Prism tests are disabled")]
    public async Task Retrieve_Works()
    {
        var profile = await this.client.Profiles.Retrieve(new() { Identifier = new(0) });
        profile.Validate();
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task List_Works()
    {
        var page = await this.client.Profiles.List();
        foreach (var item in page)
        {
            item.Validate();
        }
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task RetrieveCurrent_Works()
    {
        var profile = await this.client.Profiles.RetrieveCurrent();
        profile.Validate();
    }
}
