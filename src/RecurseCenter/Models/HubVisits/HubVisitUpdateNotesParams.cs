using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace RecurseCenter.Models.HubVisits;

/// <summary>
/// Replace existing notes. To remove notes, update with an empty string.
/// </summary>
public sealed record class HubVisitUpdateNotesParams : ParamsBase
{
    public Dictionary<string, JsonElement> BodyProperties { get; set; } = [];

    public required long PersonID;

    public required DateOnly Date;

    /// <summary>
    /// Overwrites existing notes
    /// </summary>
    public required string Notes
    {
        get
        {
            if (!this.BodyProperties.TryGetValue("notes", out JsonElement element))
                throw new ArgumentOutOfRangeException("notes", "Missing required argument");

            return JsonSerializer.Deserialize<string>(element, ModelBase.SerializerOptions)
                ?? throw new ArgumentNullException("notes");
        }
        set
        {
            this.BodyProperties["notes"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public override Uri Url(IRecurseCenterClient client)
    {
        return new UriBuilder(
            client.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/hub_visits/{0}/{1}/notes", this.PersonID, this.Date)
        )
        {
            Query = this.QueryString(client),
        }.Uri;
    }

    public StringContent BodyContent()
    {
        return new(
            JsonSerializer.Serialize(this.BodyProperties),
            Encoding.UTF8,
            "application/json"
        );
    }

    public void AddHeadersToRequest(HttpRequestMessage request, IRecurseCenterClient client)
    {
        ParamsBase.AddDefaultHeaders(request, client);
        foreach (var item in this.HeaderProperties)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }
}
