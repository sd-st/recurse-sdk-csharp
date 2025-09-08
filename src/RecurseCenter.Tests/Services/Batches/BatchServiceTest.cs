using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services.Batches;

public class BatchServiceTest : TestBase
{
    [Fact(Skip = "Prism tests are disabled")]
    public async Task Retrieve_Works()
    {
        var batch = await this.client.Batches.Retrieve(new() { BatchID = 0 });
        batch.Validate();
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task List_Works()
    {
        var batches = await this.client.Batches.List();
        foreach (var item in batches)
        {
            item.Validate();
        }
    }
}
