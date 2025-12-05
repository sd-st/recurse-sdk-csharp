using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services;

public class TokenServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var token = await this.client.Tokens.Create(new() { Description = "description" });
        token.Validate();
    }
}
