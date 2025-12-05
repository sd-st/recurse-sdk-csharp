using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services;

public class BatchServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var batch = await this.client.Batches.Retrieve(0);
        batch.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var batches = await this.client.Batches.List();
        foreach (var item in batches)
        {
            item.Validate();
        }
    }
}
