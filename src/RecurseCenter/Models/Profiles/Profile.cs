using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using RecurseCenter.Core;
using RecurseCenter.Exceptions;
using RecurseCenter.Models.Locations;
using System = System;

namespace RecurseCenter.Models.Profiles;

[JsonConverter(typeof(ModelConverter<Profile, ProfileFromRaw>))]
public sealed record class Profile : ModelBase
{
    public long? ID
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawData, "id"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "id", value);
        }
    }

    public string? BeforeRcHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "before_rc_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "before_rc_hl", value);
        }
    }

    public bool? BeforeRcMatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "before_rc_match"); }
        init { ModelBase.Set(this._rawData, "before_rc_match", value); }
    }

    public string? BeforeRcRendered
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "before_rc_rendered"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "before_rc_rendered", value);
        }
    }

    public string? BeforeRcTruncated
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "before_rc_truncated"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "before_rc_truncated", value);
        }
    }

    public string? BioHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "bio_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "bio_hl", value);
        }
    }

    public bool? BioMatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "bio_match"); }
        init { ModelBase.Set(this._rawData, "bio_match", value); }
    }

    public string? BioRendered
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "bio_rendered"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "bio_rendered", value);
        }
    }

    public string? BioTruncated
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "bio_truncated"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "bio_truncated", value);
        }
    }

    public Company? Company
    {
        get { return ModelBase.GetNullableClass<Company>(this.RawData, "company"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "company", value);
        }
    }

    public Location? CurrentLocation
    {
        get { return ModelBase.GetNullableClass<Location>(this.RawData, "current_location"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "current_location", value);
        }
    }

    public string? DuringRcHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "during_rc_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "during_rc_hl", value);
        }
    }

    public bool? DuringRcMatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "during_rc_match"); }
        init { ModelBase.Set(this._rawData, "during_rc_match", value); }
    }

    public string? DuringRcRendered
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "during_rc_rendered"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "during_rc_rendered", value);
        }
    }

    public string? DuringRcTruncated
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "during_rc_truncated"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "during_rc_truncated", value);
        }
    }

    public string? Email
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "email"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "email", value);
        }
    }

    public string? EmailHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "email_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "email_hl", value);
        }
    }

    public bool? EmailMatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "email_match"); }
        init { ModelBase.Set(this._rawData, "email_match", value); }
    }

    public string? EmailRendered
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "email_rendered"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "email_rendered", value);
        }
    }

    public string? EmailTruncated
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "email_truncated"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "email_truncated", value);
        }
    }

    public string? EmployerInfoHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "employer_info_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "employer_info_hl", value);
        }
    }

    public bool? EmployerInfoMatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "employer_info_match"); }
        init { ModelBase.Set(this._rawData, "employer_info_match", value); }
    }

    public string? EmployerInfoRendered
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "employer_info_rendered"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "employer_info_rendered", value);
        }
    }

    public string? EmployerInfoTruncated
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "employer_info_truncated"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "employer_info_truncated", value);
        }
    }

    public string? EmployerRole
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "employer_role"); }
        init { ModelBase.Set(this._rawData, "employer_role", value); }
    }

    public string? FirstName
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "first_name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "first_name", value);
        }
    }

    public string? GitHub
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "github"); }
        init { ModelBase.Set(this._rawData, "github", value); }
    }

    public string? GitHubHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "github_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "github_hl", value);
        }
    }

    public bool? GitHubMatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "github_match"); }
        init { ModelBase.Set(this._rawData, "github_match", value); }
    }

    public string? GitHubRendered
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "github_rendered"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "github_rendered", value);
        }
    }

    public string? GitHubTruncated
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "github_truncated"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "github_truncated", value);
        }
    }

    public string? ImagePath
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "image_path"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "image_path", value);
        }
    }

    public string? InterestsHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "interests_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "interests_hl", value);
        }
    }

    public bool? InterestsMatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "interests_match"); }
        init { ModelBase.Set(this._rawData, "interests_match", value); }
    }

    public string? InterestsRendered
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "interests_rendered"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "interests_rendered", value);
        }
    }

    public string? InterestsTruncated
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "interests_truncated"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "interests_truncated", value);
        }
    }

    public string? JoyOfComputingUsername
    {
        get
        {
            return ModelBase.GetNullableClass<string>(this.RawData, "joy_of_computing_username");
        }
        init { ModelBase.Set(this._rawData, "joy_of_computing_username", value); }
    }

    public string? LastName
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "last_name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "last_name", value);
        }
    }

    public string? Name
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "name", value);
        }
    }

    /// <summary>
    /// Highlighted name for search results
    /// </summary>
    public string? NameHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "name_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "name_hl", value);
        }
    }

    public string? PhoneNumber
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "phone_number"); }
        init { ModelBase.Set(this._rawData, "phone_number", value); }
    }

    public string? PhoneNumberHl
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "phone_number_hl"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "phone_number_hl", value);
        }
    }

    public bool? PhoneNumberMatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "phone_number_match"); }
        init { ModelBase.Set(this._rawData, "phone_number_match", value); }
    }

    public string? PhoneNumberRendered
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "phone_number_rendered"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "phone_number_rendered", value);
        }
    }

    public string? PhoneNumberTruncated
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "phone_number_truncated"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "phone_number_truncated", value);
        }
    }

    public string? Pronouns
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "pronouns"); }
        init { ModelBase.Set(this._rawData, "pronouns", value); }
    }

    /// <summary>
    /// Only present in search results
    /// </summary>
    public long? ResultsCount
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawData, "results_count"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "results_count", value);
        }
    }

    public string? Slug
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "slug"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "slug", value);
        }
    }

    public IReadOnlyList<Stint>? Stints
    {
        get { return ModelBase.GetNullableClass<List<Stint>>(this.RawData, "stints"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "stints", value);
        }
    }

    public string? Twitter
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "twitter"); }
        init { ModelBase.Set(this._rawData, "twitter", value); }
    }

    public string? UnformattedPhoneNumber
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "unformatted_phone_number"); }
        init { ModelBase.Set(this._rawData, "unformatted_phone_number", value); }
    }

    public string? ZoomURL
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "zoom_url"); }
        init { ModelBase.Set(this._rawData, "zoom_url", value); }
    }

    public long? ZulipID
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawData, "zulip_id"); }
        init { ModelBase.Set(this._rawData, "zulip_id", value); }
    }

    /// <inheritdoc/>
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

    public Profile(Profile profile)
        : base(profile) { }

    public Profile(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Profile(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProfileFromRaw.FromRawUnchecked"/>
    public static Profile FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProfileFromRaw : IFromRaw<Profile>
{
    /// <inheritdoc/>
    public Profile FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Profile.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ModelConverter<Company, CompanyFromRaw>))]
public sealed record class Company : ModelBase
{
    public long? ID
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawData, "id"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "id", value);
        }
    }

    public string? Name
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "name", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Name;
    }

    public Company() { }

    public Company(Company company)
        : base(company) { }

    public Company(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Company(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CompanyFromRaw.FromRawUnchecked"/>
    public static Company FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CompanyFromRaw : IFromRaw<Company>
{
    /// <inheritdoc/>
    public Company FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Company.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ModelConverter<Stint, StintFromRaw>))]
public sealed record class Stint : ModelBase
{
    public long? ID
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawData, "id"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "id", value);
        }
    }

    public Batch? Batch
    {
        get { return ModelBase.GetNullableClass<Batch>(this.RawData, "batch"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "batch", value);
        }
    }

    public
#if NET
    System::DateOnly
#else
    System::DateTimeOffset
#endif
    ? EndDate
    {
        get { return ModelBase.GetNullableStruct<
#if NET
            System::DateOnly
#else
            System::DateTimeOffset
#endif
            >(this.RawData, "end_date"); }
        init { ModelBase.Set(this._rawData, "end_date", value); }
    }

    public bool? ForHalfBatch
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "for_half_batch"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "for_half_batch", value);
        }
    }

    public bool? InProgress
    {
        get { return ModelBase.GetNullableStruct<bool>(this.RawData, "in_progress"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "in_progress", value);
        }
    }

    public
#if NET
    System::DateOnly
#else
    System::DateTimeOffset
#endif
    ? StartDate
    {
        get { return ModelBase.GetNullableStruct<
#if NET
            System::DateOnly
#else
            System::DateTimeOffset
#endif
            >(this.RawData, "start_date"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "start_date", value);
        }
    }

    public string? Title
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "title"); }
        init { ModelBase.Set(this._rawData, "title", value); }
    }

    public ApiEnum<string, global::RecurseCenter.Models.Profiles.Type>? Type
    {
        get
        {
            return ModelBase.GetNullableClass<
                ApiEnum<string, global::RecurseCenter.Models.Profiles.Type>
            >(this.RawData, "type");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "type", value);
        }
    }

    /// <inheritdoc/>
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

    public Stint(Stint stint)
        : base(stint) { }

    public Stint(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Stint(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="StintFromRaw.FromRawUnchecked"/>
    public static Stint FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class StintFromRaw : IFromRaw<Stint>
{
    /// <inheritdoc/>
    public Stint FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Stint.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ModelConverter<Batch, BatchFromRaw>))]
public sealed record class Batch : ModelBase
{
    public long? ID
    {
        get { return ModelBase.GetNullableStruct<long>(this.RawData, "id"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "id", value);
        }
    }

    public string? AltName
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "alt_name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "alt_name", value);
        }
    }

    public string? Name
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "name", value);
        }
    }

    public string? ShortName
    {
        get { return ModelBase.GetNullableClass<string>(this.RawData, "short_name"); }
        init
        {
            if (value == null)
            {
                return;
            }

            ModelBase.Set(this._rawData, "short_name", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AltName;
        _ = this.Name;
        _ = this.ShortName;
    }

    public Batch() { }

    public Batch(Batch batch)
        : base(batch) { }

    public Batch(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Batch(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = [.. rawData];
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BatchFromRaw.FromRawUnchecked"/>
    public static Batch FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BatchFromRaw : IFromRaw<Batch>
{
    /// <inheritdoc/>
    public Batch FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Batch.FromRawUnchecked(rawData);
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
