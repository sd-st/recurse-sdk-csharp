using System.Text;
using RecurseCenter;
using RecurseCenter.Models.Profiles;
using RecurseCenter.Models.Tokens;

Console.Write("Email address? ");
string? email = Console.ReadLine();

string? pass = ReadPassword();

// token generation requires basic auth
RecurseCenterClient tokenClient = new() { Username = email, Password = pass };
var pat = await tokenClient.Tokens.Create(
    new TokenCreateParams() { Description = "Batchmates Example" }
);

// can create our normal client w/ an API key now
RecurseCenterClient client = new() { APIKey = pat.Token };

var me = await client.Profiles.RetrieveCurrent();
var latestBatch = me.Stints?.Select((stint) => stint.Batch).Last(batch => batch != null);
if (latestBatch == null)
{
    Console.WriteLine("Oops, it looks like you haven't had a batch yet!");
    return 1;
}

Console.WriteLine($"Your last batch: {latestBatch.Name}\nYour batch mates:");

var profiles = await client.Profiles.List(new ProfileListParams() { BatchID = latestBatch.ID });
foreach (var profile in profiles.OrderBy(profile => profile.Name))
{
    Console.WriteLine($"- {profile.Name}");
}

return 0;

// disables echoing to stdout
string ReadPassword(string prompt = "Password? ")
{
    Console.Write(prompt);
    StringBuilder password = new StringBuilder();
    ConsoleKeyInfo key;

    do
    {
        key = Console.ReadKey(true);

        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
            {
                password.Remove(password.Length - 1, 1);
            }
        }
        else if (key.Key != ConsoleKey.Enter)
        {
            password.Append(key.KeyChar);
        }
    } while (key.Key != ConsoleKey.Enter);

    Console.WriteLine();
    return password.ToString();
}
