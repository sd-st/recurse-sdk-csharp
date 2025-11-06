using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Core;
using RecurseCenter.Exceptions;
using RecurseCenter.Models.Locations;
using System = System;

namespace RecurseCenter.Models.Profiles;

[JsonConverter(typeof(ModelConverter<Profile>))]
public sealed record class Profile : ModelBase, IFromRaw<Profile>
{
    public long? ID
    {
        get
        {
            if (!this.Properties.TryGetValue("id", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["id"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? BeforeRcHl
    {
        get
        {
            if (!this.Properties.TryGetValue("before_rc_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["before_rc_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? BeforeRcMatch
    {
        get
        {
            if (!this.Properties.TryGetValue("before_rc_match", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["before_rc_match"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? BeforeRcRendered
    {
        get
        {
            if (!this.Properties.TryGetValue("before_rc_rendered", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["before_rc_rendered"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? BeforeRcTruncated
    {
        get
        {
            if (!this.Properties.TryGetValue("before_rc_truncated", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["before_rc_truncated"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? BioHl
    {
        get
        {
            if (!this.Properties.TryGetValue("bio_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["bio_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? BioMatch
    {
        get
        {
            if (!this.Properties.TryGetValue("bio_match", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["bio_match"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? BioRendered
    {
        get
        {
            if (!this.Properties.TryGetValue("bio_rendered", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["bio_rendered"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? BioTruncated
    {
        get
        {
            if (!this.Properties.TryGetValue("bio_truncated", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["bio_truncated"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public Company? Company
    {
        get
        {
            if (!this.Properties.TryGetValue("company", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<Company?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["company"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public Location? CurrentLocation
    {
        get
        {
            if (!this.Properties.TryGetValue("current_location", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<Location?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["current_location"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? DuringRcHl
    {
        get
        {
            if (!this.Properties.TryGetValue("during_rc_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["during_rc_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? DuringRcMatch
    {
        get
        {
            if (!this.Properties.TryGetValue("during_rc_match", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["during_rc_match"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? DuringRcRendered
    {
        get
        {
            if (!this.Properties.TryGetValue("during_rc_rendered", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["during_rc_rendered"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? DuringRcTruncated
    {
        get
        {
            if (!this.Properties.TryGetValue("during_rc_truncated", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["during_rc_truncated"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Email
    {
        get
        {
            if (!this.Properties.TryGetValue("email", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["email"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? EmailHl
    {
        get
        {
            if (!this.Properties.TryGetValue("email_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["email_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? EmailMatch
    {
        get
        {
            if (!this.Properties.TryGetValue("email_match", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["email_match"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? EmailRendered
    {
        get
        {
            if (!this.Properties.TryGetValue("email_rendered", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["email_rendered"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? EmailTruncated
    {
        get
        {
            if (!this.Properties.TryGetValue("email_truncated", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["email_truncated"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? EmployerInfoHl
    {
        get
        {
            if (!this.Properties.TryGetValue("employer_info_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["employer_info_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? EmployerInfoMatch
    {
        get
        {
            if (!this.Properties.TryGetValue("employer_info_match", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["employer_info_match"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? EmployerInfoRendered
    {
        get
        {
            if (!this.Properties.TryGetValue("employer_info_rendered", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["employer_info_rendered"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? EmployerInfoTruncated
    {
        get
        {
            if (!this.Properties.TryGetValue("employer_info_truncated", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["employer_info_truncated"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? EmployerRole
    {
        get
        {
            if (!this.Properties.TryGetValue("employer_role", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["employer_role"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? FirstName
    {
        get
        {
            if (!this.Properties.TryGetValue("first_name", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["first_name"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? GitHub
    {
        get
        {
            if (!this.Properties.TryGetValue("github", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["github"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? GitHubHl
    {
        get
        {
            if (!this.Properties.TryGetValue("github_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["github_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? GitHubMatch
    {
        get
        {
            if (!this.Properties.TryGetValue("github_match", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["github_match"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? GitHubRendered
    {
        get
        {
            if (!this.Properties.TryGetValue("github_rendered", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["github_rendered"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? GitHubTruncated
    {
        get
        {
            if (!this.Properties.TryGetValue("github_truncated", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["github_truncated"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? ImagePath
    {
        get
        {
            if (!this.Properties.TryGetValue("image_path", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["image_path"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? InterestsHl
    {
        get
        {
            if (!this.Properties.TryGetValue("interests_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["interests_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? InterestsMatch
    {
        get
        {
            if (!this.Properties.TryGetValue("interests_match", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["interests_match"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? InterestsRendered
    {
        get
        {
            if (!this.Properties.TryGetValue("interests_rendered", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["interests_rendered"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? InterestsTruncated
    {
        get
        {
            if (!this.Properties.TryGetValue("interests_truncated", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["interests_truncated"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? JoyOfComputingUsername
    {
        get
        {
            if (!this.Properties.TryGetValue("joy_of_computing_username", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["joy_of_computing_username"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? LastName
    {
        get
        {
            if (!this.Properties.TryGetValue("last_name", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["last_name"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Name
    {
        get
        {
            if (!this.Properties.TryGetValue("name", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["name"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    /// <summary>
    /// Highlighted name for search results
    /// </summary>
    public string? NameHl
    {
        get
        {
            if (!this.Properties.TryGetValue("name_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["name_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? PhoneNumber
    {
        get
        {
            if (!this.Properties.TryGetValue("phone_number", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["phone_number"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? PhoneNumberHl
    {
        get
        {
            if (!this.Properties.TryGetValue("phone_number_hl", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["phone_number_hl"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? PhoneNumberMatch
    {
        get
        {
            if (!this.Properties.TryGetValue("phone_number_match", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["phone_number_match"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? PhoneNumberRendered
    {
        get
        {
            if (!this.Properties.TryGetValue("phone_number_rendered", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["phone_number_rendered"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? PhoneNumberTruncated
    {
        get
        {
            if (!this.Properties.TryGetValue("phone_number_truncated", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["phone_number_truncated"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Pronouns
    {
        get
        {
            if (!this.Properties.TryGetValue("pronouns", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["pronouns"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    /// <summary>
    /// Only present in search results
    /// </summary>
    public long? ResultsCount
    {
        get
        {
            if (!this.Properties.TryGetValue("results_count", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["results_count"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Slug
    {
        get
        {
            if (!this.Properties.TryGetValue("slug", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["slug"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public List<Stint>? Stints
    {
        get
        {
            if (!this.Properties.TryGetValue("stints", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<List<Stint>?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["stints"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Twitter
    {
        get
        {
            if (!this.Properties.TryGetValue("twitter", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["twitter"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? UnformattedPhoneNumber
    {
        get
        {
            if (!this.Properties.TryGetValue("unformatted_phone_number", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["unformatted_phone_number"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? ZoomURL
    {
        get
        {
            if (!this.Properties.TryGetValue("zoom_url", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["zoom_url"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public long? ZulipID
    {
        get
        {
            if (!this.Properties.TryGetValue("zulip_id", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["zulip_id"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public override void Validate()
    {
        _ = this.ID;
        _ = this.BeforeRcHl;
        _ = this.BeforeRcMatch;
        _ = this.BeforeRcRendered;
        _ = this.BeforeRcTruncated;
        _ = this.BioHl;
        _ = this.BioMatch;
        _ = this.BioRendered;
        _ = this.BioTruncated;
        this.Company?.Validate();
        this.CurrentLocation?.Validate();
        _ = this.DuringRcHl;
        _ = this.DuringRcMatch;
        _ = this.DuringRcRendered;
        _ = this.DuringRcTruncated;
        _ = this.Email;
        _ = this.EmailHl;
        _ = this.EmailMatch;
        _ = this.EmailRendered;
        _ = this.EmailTruncated;
        _ = this.EmployerInfoHl;
        _ = this.EmployerInfoMatch;
        _ = this.EmployerInfoRendered;
        _ = this.EmployerInfoTruncated;
        _ = this.EmployerRole;
        _ = this.FirstName;
        _ = this.GitHub;
        _ = this.GitHubHl;
        _ = this.GitHubMatch;
        _ = this.GitHubRendered;
        _ = this.GitHubTruncated;
        _ = this.ImagePath;
        _ = this.InterestsHl;
        _ = this.InterestsMatch;
        _ = this.InterestsRendered;
        _ = this.InterestsTruncated;
        _ = this.JoyOfComputingUsername;
        _ = this.LastName;
        _ = this.Name;
        _ = this.NameHl;
        _ = this.PhoneNumber;
        _ = this.PhoneNumberHl;
        _ = this.PhoneNumberMatch;
        _ = this.PhoneNumberRendered;
        _ = this.PhoneNumberTruncated;
        _ = this.Pronouns;
        _ = this.ResultsCount;
        _ = this.Slug;
        foreach (var item in this.Stints ?? [])
        {
            item.Validate();
        }
        _ = this.Twitter;
        _ = this.UnformattedPhoneNumber;
        _ = this.ZoomURL;
        _ = this.ZulipID;
    }

    public Profile() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Profile(Dictionary<string, JsonElement> properties)
    {
        Properties = properties;
    }
#pragma warning restore CS8618

    public static Profile FromRawUnchecked(Dictionary<string, JsonElement> properties)
    {
        return new(properties);
    }
}

[JsonConverter(typeof(ModelConverter<Company>))]
public sealed record class Company : ModelBase, IFromRaw<Company>
{
    public long? ID
    {
        get
        {
            if (!this.Properties.TryGetValue("id", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["id"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Name
    {
        get
        {
            if (!this.Properties.TryGetValue("name", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["name"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public override void Validate()
    {
        _ = this.ID;
        _ = this.Name;
    }

    public Company() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Company(Dictionary<string, JsonElement> properties)
    {
        Properties = properties;
    }
#pragma warning restore CS8618

    public static Company FromRawUnchecked(Dictionary<string, JsonElement> properties)
    {
        return new(properties);
    }
}

[JsonConverter(typeof(ModelConverter<Stint>))]
public sealed record class Stint : ModelBase, IFromRaw<Stint>
{
    public long? ID
    {
        get
        {
            if (!this.Properties.TryGetValue("id", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["id"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public Batch? Batch
    {
        get
        {
            if (!this.Properties.TryGetValue("batch", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<Batch?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["batch"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public System::DateOnly? EndDate
    {
        get
        {
            if (!this.Properties.TryGetValue("end_date", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<System::DateOnly?>(
                element,
                ModelBase.SerializerOptions
            );
        }
        set
        {
            this.Properties["end_date"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? ForHalfBatch
    {
        get
        {
            if (!this.Properties.TryGetValue("for_half_batch", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["for_half_batch"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool? InProgress
    {
        get
        {
            if (!this.Properties.TryGetValue("in_progress", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<bool?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["in_progress"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public System::DateOnly? StartDate
    {
        get
        {
            if (!this.Properties.TryGetValue("start_date", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<System::DateOnly?>(
                element,
                ModelBase.SerializerOptions
            );
        }
        set
        {
            this.Properties["start_date"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Title
    {
        get
        {
            if (!this.Properties.TryGetValue("title", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["title"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public ApiEnum<string, global::RecurseCenter.Models.Profiles.Type>? Type
    {
        get
        {
            if (!this.Properties.TryGetValue("type", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<ApiEnum<
                string,
                global::RecurseCenter.Models.Profiles.Type
            >?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["type"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public override void Validate()
    {
        _ = this.ID;
        this.Batch?.Validate();
        _ = this.EndDate;
        _ = this.ForHalfBatch;
        _ = this.InProgress;
        _ = this.StartDate;
        _ = this.Title;
        this.Type?.Validate();
    }

    public Stint() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Stint(Dictionary<string, JsonElement> properties)
    {
        Properties = properties;
    }
#pragma warning restore CS8618

    public static Stint FromRawUnchecked(Dictionary<string, JsonElement> properties)
    {
        return new(properties);
    }
}

[JsonConverter(typeof(ModelConverter<Batch>))]
public sealed record class Batch : ModelBase, IFromRaw<Batch>
{
    public long? ID
    {
        get
        {
            if (!this.Properties.TryGetValue("id", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<long?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["id"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? AltName
    {
        get
        {
            if (!this.Properties.TryGetValue("alt_name", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["alt_name"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? Name
    {
        get
        {
            if (!this.Properties.TryGetValue("name", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["name"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string? ShortName
    {
        get
        {
            if (!this.Properties.TryGetValue("short_name", out JsonElement element))
                return null;

            return JsonSerializer.Deserialize<string?>(element, ModelBase.SerializerOptions);
        }
        set
        {
            this.Properties["short_name"] = JsonSerializer.SerializeToElement(
                value,
                ModelBase.SerializerOptions
            );
        }
    }

    public override void Validate()
    {
        _ = this.ID;
        _ = this.AltName;
        _ = this.Name;
        _ = this.ShortName;
    }

    public Batch() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Batch(Dictionary<string, JsonElement> properties)
    {
        Properties = properties;
    }
#pragma warning restore CS8618

    public static Batch FromRawUnchecked(Dictionary<string, JsonElement> properties)
    {
        return new(properties);
    }
}

[JsonConverter(typeof(TypeConverter))]
public enum Type
{
    Employment,
    Retreat,
    Residency,
}

sealed class TypeConverter : JsonConverter<global::RecurseCenter.Models.Profiles.Type>
{
    public override global::RecurseCenter.Models.Profiles.Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "employment" => global::RecurseCenter.Models.Profiles.Type.Employment,
            "retreat" => global::RecurseCenter.Models.Profiles.Type.Retreat,
            "residency" => global::RecurseCenter.Models.Profiles.Type.Residency,
            _ => (global::RecurseCenter.Models.Profiles.Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::RecurseCenter.Models.Profiles.Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                global::RecurseCenter.Models.Profiles.Type.Employment => "employment",
                global::RecurseCenter.Models.Profiles.Type.Retreat => "retreat",
                global::RecurseCenter.Models.Profiles.Type.Residency => "residency",
                _ => throw new RecurseCenterInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
