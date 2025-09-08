using System;
using RecurseCenter;

namespace RecurseCenter.Tests;

public class TestBase
{
    protected IRecurseCenterClient client;

    public TestBase()
    {
        client = new RecurseCenterClient()
        {
            BaseUrl = new Uri(
                Environment.GetEnvironmentVariable("TEST_API_BASE_URL") ?? "http://localhost:4010"
            ),
            APIKey = "My API Key",
        };
    }
}
