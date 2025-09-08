using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services.Tokens;

public class TokenServiceTest : TestBase
{
    [Fact(Skip = "Prism tests are disabled")]
    public async Task Create_Works()
    {
        var token = await this.client.Tokens.Create(new() { Description = "description" });
        token.Validate();
    }
}
