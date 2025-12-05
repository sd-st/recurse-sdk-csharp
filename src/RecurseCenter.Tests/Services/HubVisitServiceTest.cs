using System;
using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services;

public class HubVisitServiceTest : TestBase
{
    [Fact(Skip = "Prism tests are disabled")]
    public async Task Retrieve_Works()
    {
        var hubVisit = await this.client.HubVisits.Retrieve(
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            new() { PersonID = 0 }
        );
        hubVisit.Validate();
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task Update_Works()
    {
        var hubVisit = await this.client.HubVisits.Update(
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            new() { PersonID = 0 }
        );
        hubVisit.Validate();
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task List_Works()
    {
        var page = await this.client.HubVisits.List();
        foreach (var item in page)
        {
            item.Validate();
        }
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task Delete_Works()
    {
        await this.client.HubVisits.Delete(
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"), new() { PersonID = 0 });
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task UpdateNotes_Works()
    {
        var hubVisit = await this.client.HubVisits.UpdateNotes(
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            new() { PersonID = 0, Notes = "notes" }
        );
        hubVisit.Validate();
    }
}
