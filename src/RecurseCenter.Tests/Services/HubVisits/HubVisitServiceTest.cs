using System;
using System.Threading.Tasks;

namespace RecurseCenter.Tests.Services.HubVisits;

public class HubVisitServiceTest : TestBase
{
    [Fact(Skip = "Prism tests are disabled")]
    public async Task Retrieve_Works()
    {
        var hubVisit = await this.client.HubVisits.Retrieve(
            new() { PersonID = 0, Date = DateOnly.Parse("2019-12-27") }
        );
        hubVisit.Validate();
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task Update_Works()
    {
        var hubVisit = await this.client.HubVisits.Update(
            new() { PersonID = 0, Date = DateOnly.Parse("2019-12-27") }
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
            new() { PersonID = 0, Date = DateOnly.Parse("2019-12-27") }
        );
    }

    [Fact(Skip = "Prism tests are disabled")]
    public async Task UpdateNotes_Works()
    {
        var hubVisit = await this.client.HubVisits.UpdateNotes(
            new()
            {
                PersonID = 0,
                Date = DateOnly.Parse("2019-12-27"),
                Notes = "notes",
            }
        );
        hubVisit.Validate();
    }
}
