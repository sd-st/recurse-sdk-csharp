using System;
using System.Collections.Generic;
using System.Text.Json;
using RecurseCenter.Core;
using RecurseCenter.Models.Locations;
using Profiles = RecurseCenter.Models.Profiles;

namespace RecurseCenter.Tests.Models.Profiles;

public class ProfileTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Profiles::Profile
        {
            ID = 0,
            BeforeRcHl = "before_rc_hl",
            BeforeRcMatch = true,
            BeforeRcRendered = "before_rc_rendered",
            BeforeRcTruncated = "before_rc_truncated",
            BioHl = "bio_hl",
            BioMatch = true,
            BioRendered = "bio_rendered",
            BioTruncated = "bio_truncated",
            Company = new() { ID = 0, Name = "name" },
            CurrentLocation = new()
            {
                ID = 0,
                AsciiName = "ascii_name",
                Name = "name",
                ShortName = "short_name",
                Type = "type",
            },
            DuringRcHl = "during_rc_hl",
            DuringRcMatch = true,
            DuringRcRendered = "during_rc_rendered",
            DuringRcTruncated = "during_rc_truncated",
            Email = "dev@stainless.com",
            EmailHl = "email_hl",
            EmailMatch = true,
            EmailRendered = "email_rendered",
            EmailTruncated = "email_truncated",
            EmployerInfoHl = "employer_info_hl",
            EmployerInfoMatch = true,
            EmployerInfoRendered = "employer_info_rendered",
            EmployerInfoTruncated = "employer_info_truncated",
            EmployerRole = "employer_role",
            FirstName = "first_name",
            GitHub = "github",
            GitHubHl = "github_hl",
            GitHubMatch = true,
            GitHubRendered = "github_rendered",
            GitHubTruncated = "github_truncated",
            ImagePath = "image_path",
            InterestsHl = "interests_hl",
            InterestsMatch = true,
            InterestsRendered = "interests_rendered",
            InterestsTruncated = "interests_truncated",
            JoyOfComputingUsername = "joy_of_computing_username",
            LastName = "last_name",
            Name = "name",
            NameHl = "name_hl",
            PhoneNumber = "phone_number",
            PhoneNumberHl = "phone_number_hl",
            PhoneNumberMatch = true,
            PhoneNumberRendered = "phone_number_rendered",
            PhoneNumberTruncated = "phone_number_truncated",
            Pronouns = "pronouns",
            ResultsCount = 0,
            Slug = "slug",
            Stints =
            [
                new()
                {
                    ID = 0,
                    Batch = new()
                    {
                        ID = 0,
                        AltName = "alt_name",
                        Name = "name",
                        ShortName = "short_name",
                    },
                    EndDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    ForHalfBatch = true,
                    InProgress = true,
                    StartDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    Title = "title",
                    Type = Profiles::Type.Employment,
                },
            ],
            Twitter = "twitter",
            UnformattedPhoneNumber = "unformatted_phone_number",
            ZoomURL = "zoom_url",
            ZulipID = 0,
        };

        long expectedID = 0;
        string expectedBeforeRcHl = "before_rc_hl";
        bool expectedBeforeRcMatch = true;
        string expectedBeforeRcRendered = "before_rc_rendered";
        string expectedBeforeRcTruncated = "before_rc_truncated";
        string expectedBioHl = "bio_hl";
        bool expectedBioMatch = true;
        string expectedBioRendered = "bio_rendered";
        string expectedBioTruncated = "bio_truncated";
        Profiles::Company expectedCompany = new() { ID = 0, Name = "name" };
        Location expectedCurrentLocation = new()
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            ShortName = "short_name",
            Type = "type",
        };
        string expectedDuringRcHl = "during_rc_hl";
        bool expectedDuringRcMatch = true;
        string expectedDuringRcRendered = "during_rc_rendered";
        string expectedDuringRcTruncated = "during_rc_truncated";
        string expectedEmail = "dev@stainless.com";
        string expectedEmailHl = "email_hl";
        bool expectedEmailMatch = true;
        string expectedEmailRendered = "email_rendered";
        string expectedEmailTruncated = "email_truncated";
        string expectedEmployerInfoHl = "employer_info_hl";
        bool expectedEmployerInfoMatch = true;
        string expectedEmployerInfoRendered = "employer_info_rendered";
        string expectedEmployerInfoTruncated = "employer_info_truncated";
        string expectedEmployerRole = "employer_role";
        string expectedFirstName = "first_name";
        string expectedGitHub = "github";
        string expectedGitHubHl = "github_hl";
        bool expectedGitHubMatch = true;
        string expectedGitHubRendered = "github_rendered";
        string expectedGitHubTruncated = "github_truncated";
        string expectedImagePath = "image_path";
        string expectedInterestsHl = "interests_hl";
        bool expectedInterestsMatch = true;
        string expectedInterestsRendered = "interests_rendered";
        string expectedInterestsTruncated = "interests_truncated";
        string expectedJoyOfComputingUsername = "joy_of_computing_username";
        string expectedLastName = "last_name";
        string expectedName = "name";
        string expectedNameHl = "name_hl";
        string expectedPhoneNumber = "phone_number";
        string expectedPhoneNumberHl = "phone_number_hl";
        bool expectedPhoneNumberMatch = true;
        string expectedPhoneNumberRendered = "phone_number_rendered";
        string expectedPhoneNumberTruncated = "phone_number_truncated";
        string expectedPronouns = "pronouns";
        long expectedResultsCount = 0;
        string expectedSlug = "slug";
        List<Profiles::Stint> expectedStints =
        [
            new()
            {
                ID = 0,
                Batch = new()
                {
                    ID = 0,
                    AltName = "alt_name",
                    Name = "name",
                    ShortName = "short_name",
                },
                EndDate =
#if NET
                DateOnly
#else
                DateTimeOffset
#endif
                .Parse("2019-12-27"),
                ForHalfBatch = true,
                InProgress = true,
                StartDate =
#if NET
                DateOnly
#else
                DateTimeOffset
#endif
                .Parse("2019-12-27"),
                Title = "title",
                Type = Profiles::Type.Employment,
            },
        ];
        string expectedTwitter = "twitter";
        string expectedUnformattedPhoneNumber = "unformatted_phone_number";
        string expectedZoomURL = "zoom_url";
        long expectedZulipID = 0;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBeforeRcHl, model.BeforeRcHl);
        Assert.Equal(expectedBeforeRcMatch, model.BeforeRcMatch);
        Assert.Equal(expectedBeforeRcRendered, model.BeforeRcRendered);
        Assert.Equal(expectedBeforeRcTruncated, model.BeforeRcTruncated);
        Assert.Equal(expectedBioHl, model.BioHl);
        Assert.Equal(expectedBioMatch, model.BioMatch);
        Assert.Equal(expectedBioRendered, model.BioRendered);
        Assert.Equal(expectedBioTruncated, model.BioTruncated);
        Assert.Equal(expectedCompany, model.Company);
        Assert.Equal(expectedCurrentLocation, model.CurrentLocation);
        Assert.Equal(expectedDuringRcHl, model.DuringRcHl);
        Assert.Equal(expectedDuringRcMatch, model.DuringRcMatch);
        Assert.Equal(expectedDuringRcRendered, model.DuringRcRendered);
        Assert.Equal(expectedDuringRcTruncated, model.DuringRcTruncated);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedEmailHl, model.EmailHl);
        Assert.Equal(expectedEmailMatch, model.EmailMatch);
        Assert.Equal(expectedEmailRendered, model.EmailRendered);
        Assert.Equal(expectedEmailTruncated, model.EmailTruncated);
        Assert.Equal(expectedEmployerInfoHl, model.EmployerInfoHl);
        Assert.Equal(expectedEmployerInfoMatch, model.EmployerInfoMatch);
        Assert.Equal(expectedEmployerInfoRendered, model.EmployerInfoRendered);
        Assert.Equal(expectedEmployerInfoTruncated, model.EmployerInfoTruncated);
        Assert.Equal(expectedEmployerRole, model.EmployerRole);
        Assert.Equal(expectedFirstName, model.FirstName);
        Assert.Equal(expectedGitHub, model.GitHub);
        Assert.Equal(expectedGitHubHl, model.GitHubHl);
        Assert.Equal(expectedGitHubMatch, model.GitHubMatch);
        Assert.Equal(expectedGitHubRendered, model.GitHubRendered);
        Assert.Equal(expectedGitHubTruncated, model.GitHubTruncated);
        Assert.Equal(expectedImagePath, model.ImagePath);
        Assert.Equal(expectedInterestsHl, model.InterestsHl);
        Assert.Equal(expectedInterestsMatch, model.InterestsMatch);
        Assert.Equal(expectedInterestsRendered, model.InterestsRendered);
        Assert.Equal(expectedInterestsTruncated, model.InterestsTruncated);
        Assert.Equal(expectedJoyOfComputingUsername, model.JoyOfComputingUsername);
        Assert.Equal(expectedLastName, model.LastName);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedNameHl, model.NameHl);
        Assert.Equal(expectedPhoneNumber, model.PhoneNumber);
        Assert.Equal(expectedPhoneNumberHl, model.PhoneNumberHl);
        Assert.Equal(expectedPhoneNumberMatch, model.PhoneNumberMatch);
        Assert.Equal(expectedPhoneNumberRendered, model.PhoneNumberRendered);
        Assert.Equal(expectedPhoneNumberTruncated, model.PhoneNumberTruncated);
        Assert.Equal(expectedPronouns, model.Pronouns);
        Assert.Equal(expectedResultsCount, model.ResultsCount);
        Assert.Equal(expectedSlug, model.Slug);
        Assert.Equal(expectedStints.Count, model.Stints.Count);
        for (int i = 0; i < expectedStints.Count; i++)
        {
            Assert.Equal(expectedStints[i], model.Stints[i]);
        }
        Assert.Equal(expectedTwitter, model.Twitter);
        Assert.Equal(expectedUnformattedPhoneNumber, model.UnformattedPhoneNumber);
        Assert.Equal(expectedZoomURL, model.ZoomURL);
        Assert.Equal(expectedZulipID, model.ZulipID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Profiles::Profile
        {
            ID = 0,
            BeforeRcHl = "before_rc_hl",
            BeforeRcMatch = true,
            BeforeRcRendered = "before_rc_rendered",
            BeforeRcTruncated = "before_rc_truncated",
            BioHl = "bio_hl",
            BioMatch = true,
            BioRendered = "bio_rendered",
            BioTruncated = "bio_truncated",
            Company = new() { ID = 0, Name = "name" },
            CurrentLocation = new()
            {
                ID = 0,
                AsciiName = "ascii_name",
                Name = "name",
                ShortName = "short_name",
                Type = "type",
            },
            DuringRcHl = "during_rc_hl",
            DuringRcMatch = true,
            DuringRcRendered = "during_rc_rendered",
            DuringRcTruncated = "during_rc_truncated",
            Email = "dev@stainless.com",
            EmailHl = "email_hl",
            EmailMatch = true,
            EmailRendered = "email_rendered",
            EmailTruncated = "email_truncated",
            EmployerInfoHl = "employer_info_hl",
            EmployerInfoMatch = true,
            EmployerInfoRendered = "employer_info_rendered",
            EmployerInfoTruncated = "employer_info_truncated",
            EmployerRole = "employer_role",
            FirstName = "first_name",
            GitHub = "github",
            GitHubHl = "github_hl",
            GitHubMatch = true,
            GitHubRendered = "github_rendered",
            GitHubTruncated = "github_truncated",
            ImagePath = "image_path",
            InterestsHl = "interests_hl",
            InterestsMatch = true,
            InterestsRendered = "interests_rendered",
            InterestsTruncated = "interests_truncated",
            JoyOfComputingUsername = "joy_of_computing_username",
            LastName = "last_name",
            Name = "name",
            NameHl = "name_hl",
            PhoneNumber = "phone_number",
            PhoneNumberHl = "phone_number_hl",
            PhoneNumberMatch = true,
            PhoneNumberRendered = "phone_number_rendered",
            PhoneNumberTruncated = "phone_number_truncated",
            Pronouns = "pronouns",
            ResultsCount = 0,
            Slug = "slug",
            Stints =
            [
                new()
                {
                    ID = 0,
                    Batch = new()
                    {
                        ID = 0,
                        AltName = "alt_name",
                        Name = "name",
                        ShortName = "short_name",
                    },
                    EndDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    ForHalfBatch = true,
                    InProgress = true,
                    StartDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    Title = "title",
                    Type = Profiles::Type.Employment,
                },
            ],
            Twitter = "twitter",
            UnformattedPhoneNumber = "unformatted_phone_number",
            ZoomURL = "zoom_url",
            ZulipID = 0,
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Profiles::Profile>(json);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Profiles::Profile
        {
            ID = 0,
            BeforeRcHl = "before_rc_hl",
            BeforeRcMatch = true,
            BeforeRcRendered = "before_rc_rendered",
            BeforeRcTruncated = "before_rc_truncated",
            BioHl = "bio_hl",
            BioMatch = true,
            BioRendered = "bio_rendered",
            BioTruncated = "bio_truncated",
            Company = new() { ID = 0, Name = "name" },
            CurrentLocation = new()
            {
                ID = 0,
                AsciiName = "ascii_name",
                Name = "name",
                ShortName = "short_name",
                Type = "type",
            },
            DuringRcHl = "during_rc_hl",
            DuringRcMatch = true,
            DuringRcRendered = "during_rc_rendered",
            DuringRcTruncated = "during_rc_truncated",
            Email = "dev@stainless.com",
            EmailHl = "email_hl",
            EmailMatch = true,
            EmailRendered = "email_rendered",
            EmailTruncated = "email_truncated",
            EmployerInfoHl = "employer_info_hl",
            EmployerInfoMatch = true,
            EmployerInfoRendered = "employer_info_rendered",
            EmployerInfoTruncated = "employer_info_truncated",
            EmployerRole = "employer_role",
            FirstName = "first_name",
            GitHub = "github",
            GitHubHl = "github_hl",
            GitHubMatch = true,
            GitHubRendered = "github_rendered",
            GitHubTruncated = "github_truncated",
            ImagePath = "image_path",
            InterestsHl = "interests_hl",
            InterestsMatch = true,
            InterestsRendered = "interests_rendered",
            InterestsTruncated = "interests_truncated",
            JoyOfComputingUsername = "joy_of_computing_username",
            LastName = "last_name",
            Name = "name",
            NameHl = "name_hl",
            PhoneNumber = "phone_number",
            PhoneNumberHl = "phone_number_hl",
            PhoneNumberMatch = true,
            PhoneNumberRendered = "phone_number_rendered",
            PhoneNumberTruncated = "phone_number_truncated",
            Pronouns = "pronouns",
            ResultsCount = 0,
            Slug = "slug",
            Stints =
            [
                new()
                {
                    ID = 0,
                    Batch = new()
                    {
                        ID = 0,
                        AltName = "alt_name",
                        Name = "name",
                        ShortName = "short_name",
                    },
                    EndDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    ForHalfBatch = true,
                    InProgress = true,
                    StartDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    Title = "title",
                    Type = Profiles::Type.Employment,
                },
            ],
            Twitter = "twitter",
            UnformattedPhoneNumber = "unformatted_phone_number",
            ZoomURL = "zoom_url",
            ZulipID = 0,
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Profiles::Profile>(json);
        Assert.NotNull(deserialized);

        long expectedID = 0;
        string expectedBeforeRcHl = "before_rc_hl";
        bool expectedBeforeRcMatch = true;
        string expectedBeforeRcRendered = "before_rc_rendered";
        string expectedBeforeRcTruncated = "before_rc_truncated";
        string expectedBioHl = "bio_hl";
        bool expectedBioMatch = true;
        string expectedBioRendered = "bio_rendered";
        string expectedBioTruncated = "bio_truncated";
        Profiles::Company expectedCompany = new() { ID = 0, Name = "name" };
        Location expectedCurrentLocation = new()
        {
            ID = 0,
            AsciiName = "ascii_name",
            Name = "name",
            ShortName = "short_name",
            Type = "type",
        };
        string expectedDuringRcHl = "during_rc_hl";
        bool expectedDuringRcMatch = true;
        string expectedDuringRcRendered = "during_rc_rendered";
        string expectedDuringRcTruncated = "during_rc_truncated";
        string expectedEmail = "dev@stainless.com";
        string expectedEmailHl = "email_hl";
        bool expectedEmailMatch = true;
        string expectedEmailRendered = "email_rendered";
        string expectedEmailTruncated = "email_truncated";
        string expectedEmployerInfoHl = "employer_info_hl";
        bool expectedEmployerInfoMatch = true;
        string expectedEmployerInfoRendered = "employer_info_rendered";
        string expectedEmployerInfoTruncated = "employer_info_truncated";
        string expectedEmployerRole = "employer_role";
        string expectedFirstName = "first_name";
        string expectedGitHub = "github";
        string expectedGitHubHl = "github_hl";
        bool expectedGitHubMatch = true;
        string expectedGitHubRendered = "github_rendered";
        string expectedGitHubTruncated = "github_truncated";
        string expectedImagePath = "image_path";
        string expectedInterestsHl = "interests_hl";
        bool expectedInterestsMatch = true;
        string expectedInterestsRendered = "interests_rendered";
        string expectedInterestsTruncated = "interests_truncated";
        string expectedJoyOfComputingUsername = "joy_of_computing_username";
        string expectedLastName = "last_name";
        string expectedName = "name";
        string expectedNameHl = "name_hl";
        string expectedPhoneNumber = "phone_number";
        string expectedPhoneNumberHl = "phone_number_hl";
        bool expectedPhoneNumberMatch = true;
        string expectedPhoneNumberRendered = "phone_number_rendered";
        string expectedPhoneNumberTruncated = "phone_number_truncated";
        string expectedPronouns = "pronouns";
        long expectedResultsCount = 0;
        string expectedSlug = "slug";
        List<Profiles::Stint> expectedStints =
        [
            new()
            {
                ID = 0,
                Batch = new()
                {
                    ID = 0,
                    AltName = "alt_name",
                    Name = "name",
                    ShortName = "short_name",
                },
                EndDate =
#if NET
                DateOnly
#else
                DateTimeOffset
#endif
                .Parse("2019-12-27"),
                ForHalfBatch = true,
                InProgress = true,
                StartDate =
#if NET
                DateOnly
#else
                DateTimeOffset
#endif
                .Parse("2019-12-27"),
                Title = "title",
                Type = Profiles::Type.Employment,
            },
        ];
        string expectedTwitter = "twitter";
        string expectedUnformattedPhoneNumber = "unformatted_phone_number";
        string expectedZoomURL = "zoom_url";
        long expectedZulipID = 0;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBeforeRcHl, deserialized.BeforeRcHl);
        Assert.Equal(expectedBeforeRcMatch, deserialized.BeforeRcMatch);
        Assert.Equal(expectedBeforeRcRendered, deserialized.BeforeRcRendered);
        Assert.Equal(expectedBeforeRcTruncated, deserialized.BeforeRcTruncated);
        Assert.Equal(expectedBioHl, deserialized.BioHl);
        Assert.Equal(expectedBioMatch, deserialized.BioMatch);
        Assert.Equal(expectedBioRendered, deserialized.BioRendered);
        Assert.Equal(expectedBioTruncated, deserialized.BioTruncated);
        Assert.Equal(expectedCompany, deserialized.Company);
        Assert.Equal(expectedCurrentLocation, deserialized.CurrentLocation);
        Assert.Equal(expectedDuringRcHl, deserialized.DuringRcHl);
        Assert.Equal(expectedDuringRcMatch, deserialized.DuringRcMatch);
        Assert.Equal(expectedDuringRcRendered, deserialized.DuringRcRendered);
        Assert.Equal(expectedDuringRcTruncated, deserialized.DuringRcTruncated);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedEmailHl, deserialized.EmailHl);
        Assert.Equal(expectedEmailMatch, deserialized.EmailMatch);
        Assert.Equal(expectedEmailRendered, deserialized.EmailRendered);
        Assert.Equal(expectedEmailTruncated, deserialized.EmailTruncated);
        Assert.Equal(expectedEmployerInfoHl, deserialized.EmployerInfoHl);
        Assert.Equal(expectedEmployerInfoMatch, deserialized.EmployerInfoMatch);
        Assert.Equal(expectedEmployerInfoRendered, deserialized.EmployerInfoRendered);
        Assert.Equal(expectedEmployerInfoTruncated, deserialized.EmployerInfoTruncated);
        Assert.Equal(expectedEmployerRole, deserialized.EmployerRole);
        Assert.Equal(expectedFirstName, deserialized.FirstName);
        Assert.Equal(expectedGitHub, deserialized.GitHub);
        Assert.Equal(expectedGitHubHl, deserialized.GitHubHl);
        Assert.Equal(expectedGitHubMatch, deserialized.GitHubMatch);
        Assert.Equal(expectedGitHubRendered, deserialized.GitHubRendered);
        Assert.Equal(expectedGitHubTruncated, deserialized.GitHubTruncated);
        Assert.Equal(expectedImagePath, deserialized.ImagePath);
        Assert.Equal(expectedInterestsHl, deserialized.InterestsHl);
        Assert.Equal(expectedInterestsMatch, deserialized.InterestsMatch);
        Assert.Equal(expectedInterestsRendered, deserialized.InterestsRendered);
        Assert.Equal(expectedInterestsTruncated, deserialized.InterestsTruncated);
        Assert.Equal(expectedJoyOfComputingUsername, deserialized.JoyOfComputingUsername);
        Assert.Equal(expectedLastName, deserialized.LastName);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedNameHl, deserialized.NameHl);
        Assert.Equal(expectedPhoneNumber, deserialized.PhoneNumber);
        Assert.Equal(expectedPhoneNumberHl, deserialized.PhoneNumberHl);
        Assert.Equal(expectedPhoneNumberMatch, deserialized.PhoneNumberMatch);
        Assert.Equal(expectedPhoneNumberRendered, deserialized.PhoneNumberRendered);
        Assert.Equal(expectedPhoneNumberTruncated, deserialized.PhoneNumberTruncated);
        Assert.Equal(expectedPronouns, deserialized.Pronouns);
        Assert.Equal(expectedResultsCount, deserialized.ResultsCount);
        Assert.Equal(expectedSlug, deserialized.Slug);
        Assert.Equal(expectedStints.Count, deserialized.Stints.Count);
        for (int i = 0; i < expectedStints.Count; i++)
        {
            Assert.Equal(expectedStints[i], deserialized.Stints[i]);
        }
        Assert.Equal(expectedTwitter, deserialized.Twitter);
        Assert.Equal(expectedUnformattedPhoneNumber, deserialized.UnformattedPhoneNumber);
        Assert.Equal(expectedZoomURL, deserialized.ZoomURL);
        Assert.Equal(expectedZulipID, deserialized.ZulipID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Profiles::Profile
        {
            ID = 0,
            BeforeRcHl = "before_rc_hl",
            BeforeRcMatch = true,
            BeforeRcRendered = "before_rc_rendered",
            BeforeRcTruncated = "before_rc_truncated",
            BioHl = "bio_hl",
            BioMatch = true,
            BioRendered = "bio_rendered",
            BioTruncated = "bio_truncated",
            Company = new() { ID = 0, Name = "name" },
            CurrentLocation = new()
            {
                ID = 0,
                AsciiName = "ascii_name",
                Name = "name",
                ShortName = "short_name",
                Type = "type",
            },
            DuringRcHl = "during_rc_hl",
            DuringRcMatch = true,
            DuringRcRendered = "during_rc_rendered",
            DuringRcTruncated = "during_rc_truncated",
            Email = "dev@stainless.com",
            EmailHl = "email_hl",
            EmailMatch = true,
            EmailRendered = "email_rendered",
            EmailTruncated = "email_truncated",
            EmployerInfoHl = "employer_info_hl",
            EmployerInfoMatch = true,
            EmployerInfoRendered = "employer_info_rendered",
            EmployerInfoTruncated = "employer_info_truncated",
            EmployerRole = "employer_role",
            FirstName = "first_name",
            GitHub = "github",
            GitHubHl = "github_hl",
            GitHubMatch = true,
            GitHubRendered = "github_rendered",
            GitHubTruncated = "github_truncated",
            ImagePath = "image_path",
            InterestsHl = "interests_hl",
            InterestsMatch = true,
            InterestsRendered = "interests_rendered",
            InterestsTruncated = "interests_truncated",
            JoyOfComputingUsername = "joy_of_computing_username",
            LastName = "last_name",
            Name = "name",
            NameHl = "name_hl",
            PhoneNumber = "phone_number",
            PhoneNumberHl = "phone_number_hl",
            PhoneNumberMatch = true,
            PhoneNumberRendered = "phone_number_rendered",
            PhoneNumberTruncated = "phone_number_truncated",
            Pronouns = "pronouns",
            ResultsCount = 0,
            Slug = "slug",
            Stints =
            [
                new()
                {
                    ID = 0,
                    Batch = new()
                    {
                        ID = 0,
                        AltName = "alt_name",
                        Name = "name",
                        ShortName = "short_name",
                    },
                    EndDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    ForHalfBatch = true,
                    InProgress = true,
                    StartDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    Title = "title",
                    Type = Profiles::Type.Employment,
                },
            ],
            Twitter = "twitter",
            UnformattedPhoneNumber = "unformatted_phone_number",
            ZoomURL = "zoom_url",
            ZulipID = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Profiles::Profile
        {
            BeforeRcMatch = true,
            BioMatch = true,
            DuringRcMatch = true,
            EmailMatch = true,
            EmployerInfoMatch = true,
            EmployerRole = "employer_role",
            GitHub = "github",
            GitHubMatch = true,
            InterestsMatch = true,
            JoyOfComputingUsername = "joy_of_computing_username",
            PhoneNumber = "phone_number",
            PhoneNumberMatch = true,
            Pronouns = "pronouns",
            Twitter = "twitter",
            UnformattedPhoneNumber = "unformatted_phone_number",
            ZoomURL = "zoom_url",
            ZulipID = 0,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.BeforeRcHl);
        Assert.False(model.RawData.ContainsKey("before_rc_hl"));
        Assert.Null(model.BeforeRcRendered);
        Assert.False(model.RawData.ContainsKey("before_rc_rendered"));
        Assert.Null(model.BeforeRcTruncated);
        Assert.False(model.RawData.ContainsKey("before_rc_truncated"));
        Assert.Null(model.BioHl);
        Assert.False(model.RawData.ContainsKey("bio_hl"));
        Assert.Null(model.BioRendered);
        Assert.False(model.RawData.ContainsKey("bio_rendered"));
        Assert.Null(model.BioTruncated);
        Assert.False(model.RawData.ContainsKey("bio_truncated"));
        Assert.Null(model.Company);
        Assert.False(model.RawData.ContainsKey("company"));
        Assert.Null(model.CurrentLocation);
        Assert.False(model.RawData.ContainsKey("current_location"));
        Assert.Null(model.DuringRcHl);
        Assert.False(model.RawData.ContainsKey("during_rc_hl"));
        Assert.Null(model.DuringRcRendered);
        Assert.False(model.RawData.ContainsKey("during_rc_rendered"));
        Assert.Null(model.DuringRcTruncated);
        Assert.False(model.RawData.ContainsKey("during_rc_truncated"));
        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
        Assert.Null(model.EmailHl);
        Assert.False(model.RawData.ContainsKey("email_hl"));
        Assert.Null(model.EmailRendered);
        Assert.False(model.RawData.ContainsKey("email_rendered"));
        Assert.Null(model.EmailTruncated);
        Assert.False(model.RawData.ContainsKey("email_truncated"));
        Assert.Null(model.EmployerInfoHl);
        Assert.False(model.RawData.ContainsKey("employer_info_hl"));
        Assert.Null(model.EmployerInfoRendered);
        Assert.False(model.RawData.ContainsKey("employer_info_rendered"));
        Assert.Null(model.EmployerInfoTruncated);
        Assert.False(model.RawData.ContainsKey("employer_info_truncated"));
        Assert.Null(model.FirstName);
        Assert.False(model.RawData.ContainsKey("first_name"));
        Assert.Null(model.GitHubHl);
        Assert.False(model.RawData.ContainsKey("github_hl"));
        Assert.Null(model.GitHubRendered);
        Assert.False(model.RawData.ContainsKey("github_rendered"));
        Assert.Null(model.GitHubTruncated);
        Assert.False(model.RawData.ContainsKey("github_truncated"));
        Assert.Null(model.ImagePath);
        Assert.False(model.RawData.ContainsKey("image_path"));
        Assert.Null(model.InterestsHl);
        Assert.False(model.RawData.ContainsKey("interests_hl"));
        Assert.Null(model.InterestsRendered);
        Assert.False(model.RawData.ContainsKey("interests_rendered"));
        Assert.Null(model.InterestsTruncated);
        Assert.False(model.RawData.ContainsKey("interests_truncated"));
        Assert.Null(model.LastName);
        Assert.False(model.RawData.ContainsKey("last_name"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.NameHl);
        Assert.False(model.RawData.ContainsKey("name_hl"));
        Assert.Null(model.PhoneNumberHl);
        Assert.False(model.RawData.ContainsKey("phone_number_hl"));
        Assert.Null(model.PhoneNumberRendered);
        Assert.False(model.RawData.ContainsKey("phone_number_rendered"));
        Assert.Null(model.PhoneNumberTruncated);
        Assert.False(model.RawData.ContainsKey("phone_number_truncated"));
        Assert.Null(model.ResultsCount);
        Assert.False(model.RawData.ContainsKey("results_count"));
        Assert.Null(model.Slug);
        Assert.False(model.RawData.ContainsKey("slug"));
        Assert.Null(model.Stints);
        Assert.False(model.RawData.ContainsKey("stints"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Profiles::Profile
        {
            BeforeRcMatch = true,
            BioMatch = true,
            DuringRcMatch = true,
            EmailMatch = true,
            EmployerInfoMatch = true,
            EmployerRole = "employer_role",
            GitHub = "github",
            GitHubMatch = true,
            InterestsMatch = true,
            JoyOfComputingUsername = "joy_of_computing_username",
            PhoneNumber = "phone_number",
            PhoneNumberMatch = true,
            Pronouns = "pronouns",
            Twitter = "twitter",
            UnformattedPhoneNumber = "unformatted_phone_number",
            ZoomURL = "zoom_url",
            ZulipID = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Profiles::Profile
        {
            BeforeRcMatch = true,
            BioMatch = true,
            DuringRcMatch = true,
            EmailMatch = true,
            EmployerInfoMatch = true,
            EmployerRole = "employer_role",
            GitHub = "github",
            GitHubMatch = true,
            InterestsMatch = true,
            JoyOfComputingUsername = "joy_of_computing_username",
            PhoneNumber = "phone_number",
            PhoneNumberMatch = true,
            Pronouns = "pronouns",
            Twitter = "twitter",
            UnformattedPhoneNumber = "unformatted_phone_number",
            ZoomURL = "zoom_url",
            ZulipID = 0,

            // Null should be interpreted as omitted for these properties
            ID = null,
            BeforeRcHl = null,
            BeforeRcRendered = null,
            BeforeRcTruncated = null,
            BioHl = null,
            BioRendered = null,
            BioTruncated = null,
            Company = null,
            CurrentLocation = null,
            DuringRcHl = null,
            DuringRcRendered = null,
            DuringRcTruncated = null,
            Email = null,
            EmailHl = null,
            EmailRendered = null,
            EmailTruncated = null,
            EmployerInfoHl = null,
            EmployerInfoRendered = null,
            EmployerInfoTruncated = null,
            FirstName = null,
            GitHubHl = null,
            GitHubRendered = null,
            GitHubTruncated = null,
            ImagePath = null,
            InterestsHl = null,
            InterestsRendered = null,
            InterestsTruncated = null,
            LastName = null,
            Name = null,
            NameHl = null,
            PhoneNumberHl = null,
            PhoneNumberRendered = null,
            PhoneNumberTruncated = null,
            ResultsCount = null,
            Slug = null,
            Stints = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.BeforeRcHl);
        Assert.False(model.RawData.ContainsKey("before_rc_hl"));
        Assert.Null(model.BeforeRcRendered);
        Assert.False(model.RawData.ContainsKey("before_rc_rendered"));
        Assert.Null(model.BeforeRcTruncated);
        Assert.False(model.RawData.ContainsKey("before_rc_truncated"));
        Assert.Null(model.BioHl);
        Assert.False(model.RawData.ContainsKey("bio_hl"));
        Assert.Null(model.BioRendered);
        Assert.False(model.RawData.ContainsKey("bio_rendered"));
        Assert.Null(model.BioTruncated);
        Assert.False(model.RawData.ContainsKey("bio_truncated"));
        Assert.Null(model.Company);
        Assert.False(model.RawData.ContainsKey("company"));
        Assert.Null(model.CurrentLocation);
        Assert.False(model.RawData.ContainsKey("current_location"));
        Assert.Null(model.DuringRcHl);
        Assert.False(model.RawData.ContainsKey("during_rc_hl"));
        Assert.Null(model.DuringRcRendered);
        Assert.False(model.RawData.ContainsKey("during_rc_rendered"));
        Assert.Null(model.DuringRcTruncated);
        Assert.False(model.RawData.ContainsKey("during_rc_truncated"));
        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
        Assert.Null(model.EmailHl);
        Assert.False(model.RawData.ContainsKey("email_hl"));
        Assert.Null(model.EmailRendered);
        Assert.False(model.RawData.ContainsKey("email_rendered"));
        Assert.Null(model.EmailTruncated);
        Assert.False(model.RawData.ContainsKey("email_truncated"));
        Assert.Null(model.EmployerInfoHl);
        Assert.False(model.RawData.ContainsKey("employer_info_hl"));
        Assert.Null(model.EmployerInfoRendered);
        Assert.False(model.RawData.ContainsKey("employer_info_rendered"));
        Assert.Null(model.EmployerInfoTruncated);
        Assert.False(model.RawData.ContainsKey("employer_info_truncated"));
        Assert.Null(model.FirstName);
        Assert.False(model.RawData.ContainsKey("first_name"));
        Assert.Null(model.GitHubHl);
        Assert.False(model.RawData.ContainsKey("github_hl"));
        Assert.Null(model.GitHubRendered);
        Assert.False(model.RawData.ContainsKey("github_rendered"));
        Assert.Null(model.GitHubTruncated);
        Assert.False(model.RawData.ContainsKey("github_truncated"));
        Assert.Null(model.ImagePath);
        Assert.False(model.RawData.ContainsKey("image_path"));
        Assert.Null(model.InterestsHl);
        Assert.False(model.RawData.ContainsKey("interests_hl"));
        Assert.Null(model.InterestsRendered);
        Assert.False(model.RawData.ContainsKey("interests_rendered"));
        Assert.Null(model.InterestsTruncated);
        Assert.False(model.RawData.ContainsKey("interests_truncated"));
        Assert.Null(model.LastName);
        Assert.False(model.RawData.ContainsKey("last_name"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.NameHl);
        Assert.False(model.RawData.ContainsKey("name_hl"));
        Assert.Null(model.PhoneNumberHl);
        Assert.False(model.RawData.ContainsKey("phone_number_hl"));
        Assert.Null(model.PhoneNumberRendered);
        Assert.False(model.RawData.ContainsKey("phone_number_rendered"));
        Assert.Null(model.PhoneNumberTruncated);
        Assert.False(model.RawData.ContainsKey("phone_number_truncated"));
        Assert.Null(model.ResultsCount);
        Assert.False(model.RawData.ContainsKey("results_count"));
        Assert.Null(model.Slug);
        Assert.False(model.RawData.ContainsKey("slug"));
        Assert.Null(model.Stints);
        Assert.False(model.RawData.ContainsKey("stints"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Profiles::Profile
        {
            BeforeRcMatch = true,
            BioMatch = true,
            DuringRcMatch = true,
            EmailMatch = true,
            EmployerInfoMatch = true,
            EmployerRole = "employer_role",
            GitHub = "github",
            GitHubMatch = true,
            InterestsMatch = true,
            JoyOfComputingUsername = "joy_of_computing_username",
            PhoneNumber = "phone_number",
            PhoneNumberMatch = true,
            Pronouns = "pronouns",
            Twitter = "twitter",
            UnformattedPhoneNumber = "unformatted_phone_number",
            ZoomURL = "zoom_url",
            ZulipID = 0,

            // Null should be interpreted as omitted for these properties
            ID = null,
            BeforeRcHl = null,
            BeforeRcRendered = null,
            BeforeRcTruncated = null,
            BioHl = null,
            BioRendered = null,
            BioTruncated = null,
            Company = null,
            CurrentLocation = null,
            DuringRcHl = null,
            DuringRcRendered = null,
            DuringRcTruncated = null,
            Email = null,
            EmailHl = null,
            EmailRendered = null,
            EmailTruncated = null,
            EmployerInfoHl = null,
            EmployerInfoRendered = null,
            EmployerInfoTruncated = null,
            FirstName = null,
            GitHubHl = null,
            GitHubRendered = null,
            GitHubTruncated = null,
            ImagePath = null,
            InterestsHl = null,
            InterestsRendered = null,
            InterestsTruncated = null,
            LastName = null,
            Name = null,
            NameHl = null,
            PhoneNumberHl = null,
            PhoneNumberRendered = null,
            PhoneNumberTruncated = null,
            ResultsCount = null,
            Slug = null,
            Stints = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Profiles::Profile
        {
            ID = 0,
            BeforeRcHl = "before_rc_hl",
            BeforeRcRendered = "before_rc_rendered",
            BeforeRcTruncated = "before_rc_truncated",
            BioHl = "bio_hl",
            BioRendered = "bio_rendered",
            BioTruncated = "bio_truncated",
            Company = new() { ID = 0, Name = "name" },
            CurrentLocation = new()
            {
                ID = 0,
                AsciiName = "ascii_name",
                Name = "name",
                ShortName = "short_name",
                Type = "type",
            },
            DuringRcHl = "during_rc_hl",
            DuringRcRendered = "during_rc_rendered",
            DuringRcTruncated = "during_rc_truncated",
            Email = "dev@stainless.com",
            EmailHl = "email_hl",
            EmailRendered = "email_rendered",
            EmailTruncated = "email_truncated",
            EmployerInfoHl = "employer_info_hl",
            EmployerInfoRendered = "employer_info_rendered",
            EmployerInfoTruncated = "employer_info_truncated",
            FirstName = "first_name",
            GitHubHl = "github_hl",
            GitHubRendered = "github_rendered",
            GitHubTruncated = "github_truncated",
            ImagePath = "image_path",
            InterestsHl = "interests_hl",
            InterestsRendered = "interests_rendered",
            InterestsTruncated = "interests_truncated",
            LastName = "last_name",
            Name = "name",
            NameHl = "name_hl",
            PhoneNumberHl = "phone_number_hl",
            PhoneNumberRendered = "phone_number_rendered",
            PhoneNumberTruncated = "phone_number_truncated",
            ResultsCount = 0,
            Slug = "slug",
            Stints =
            [
                new()
                {
                    ID = 0,
                    Batch = new()
                    {
                        ID = 0,
                        AltName = "alt_name",
                        Name = "name",
                        ShortName = "short_name",
                    },
                    EndDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    ForHalfBatch = true,
                    InProgress = true,
                    StartDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    Title = "title",
                    Type = Profiles::Type.Employment,
                },
            ],
        };

        Assert.Null(model.BeforeRcMatch);
        Assert.False(model.RawData.ContainsKey("before_rc_match"));
        Assert.Null(model.BioMatch);
        Assert.False(model.RawData.ContainsKey("bio_match"));
        Assert.Null(model.DuringRcMatch);
        Assert.False(model.RawData.ContainsKey("during_rc_match"));
        Assert.Null(model.EmailMatch);
        Assert.False(model.RawData.ContainsKey("email_match"));
        Assert.Null(model.EmployerInfoMatch);
        Assert.False(model.RawData.ContainsKey("employer_info_match"));
        Assert.Null(model.EmployerRole);
        Assert.False(model.RawData.ContainsKey("employer_role"));
        Assert.Null(model.GitHub);
        Assert.False(model.RawData.ContainsKey("github"));
        Assert.Null(model.GitHubMatch);
        Assert.False(model.RawData.ContainsKey("github_match"));
        Assert.Null(model.InterestsMatch);
        Assert.False(model.RawData.ContainsKey("interests_match"));
        Assert.Null(model.JoyOfComputingUsername);
        Assert.False(model.RawData.ContainsKey("joy_of_computing_username"));
        Assert.Null(model.PhoneNumber);
        Assert.False(model.RawData.ContainsKey("phone_number"));
        Assert.Null(model.PhoneNumberMatch);
        Assert.False(model.RawData.ContainsKey("phone_number_match"));
        Assert.Null(model.Pronouns);
        Assert.False(model.RawData.ContainsKey("pronouns"));
        Assert.Null(model.Twitter);
        Assert.False(model.RawData.ContainsKey("twitter"));
        Assert.Null(model.UnformattedPhoneNumber);
        Assert.False(model.RawData.ContainsKey("unformatted_phone_number"));
        Assert.Null(model.ZoomURL);
        Assert.False(model.RawData.ContainsKey("zoom_url"));
        Assert.Null(model.ZulipID);
        Assert.False(model.RawData.ContainsKey("zulip_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Profiles::Profile
        {
            ID = 0,
            BeforeRcHl = "before_rc_hl",
            BeforeRcRendered = "before_rc_rendered",
            BeforeRcTruncated = "before_rc_truncated",
            BioHl = "bio_hl",
            BioRendered = "bio_rendered",
            BioTruncated = "bio_truncated",
            Company = new() { ID = 0, Name = "name" },
            CurrentLocation = new()
            {
                ID = 0,
                AsciiName = "ascii_name",
                Name = "name",
                ShortName = "short_name",
                Type = "type",
            },
            DuringRcHl = "during_rc_hl",
            DuringRcRendered = "during_rc_rendered",
            DuringRcTruncated = "during_rc_truncated",
            Email = "dev@stainless.com",
            EmailHl = "email_hl",
            EmailRendered = "email_rendered",
            EmailTruncated = "email_truncated",
            EmployerInfoHl = "employer_info_hl",
            EmployerInfoRendered = "employer_info_rendered",
            EmployerInfoTruncated = "employer_info_truncated",
            FirstName = "first_name",
            GitHubHl = "github_hl",
            GitHubRendered = "github_rendered",
            GitHubTruncated = "github_truncated",
            ImagePath = "image_path",
            InterestsHl = "interests_hl",
            InterestsRendered = "interests_rendered",
            InterestsTruncated = "interests_truncated",
            LastName = "last_name",
            Name = "name",
            NameHl = "name_hl",
            PhoneNumberHl = "phone_number_hl",
            PhoneNumberRendered = "phone_number_rendered",
            PhoneNumberTruncated = "phone_number_truncated",
            ResultsCount = 0,
            Slug = "slug",
            Stints =
            [
                new()
                {
                    ID = 0,
                    Batch = new()
                    {
                        ID = 0,
                        AltName = "alt_name",
                        Name = "name",
                        ShortName = "short_name",
                    },
                    EndDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    ForHalfBatch = true,
                    InProgress = true,
                    StartDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    Title = "title",
                    Type = Profiles::Type.Employment,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Profiles::Profile
        {
            ID = 0,
            BeforeRcHl = "before_rc_hl",
            BeforeRcRendered = "before_rc_rendered",
            BeforeRcTruncated = "before_rc_truncated",
            BioHl = "bio_hl",
            BioRendered = "bio_rendered",
            BioTruncated = "bio_truncated",
            Company = new() { ID = 0, Name = "name" },
            CurrentLocation = new()
            {
                ID = 0,
                AsciiName = "ascii_name",
                Name = "name",
                ShortName = "short_name",
                Type = "type",
            },
            DuringRcHl = "during_rc_hl",
            DuringRcRendered = "during_rc_rendered",
            DuringRcTruncated = "during_rc_truncated",
            Email = "dev@stainless.com",
            EmailHl = "email_hl",
            EmailRendered = "email_rendered",
            EmailTruncated = "email_truncated",
            EmployerInfoHl = "employer_info_hl",
            EmployerInfoRendered = "employer_info_rendered",
            EmployerInfoTruncated = "employer_info_truncated",
            FirstName = "first_name",
            GitHubHl = "github_hl",
            GitHubRendered = "github_rendered",
            GitHubTruncated = "github_truncated",
            ImagePath = "image_path",
            InterestsHl = "interests_hl",
            InterestsRendered = "interests_rendered",
            InterestsTruncated = "interests_truncated",
            LastName = "last_name",
            Name = "name",
            NameHl = "name_hl",
            PhoneNumberHl = "phone_number_hl",
            PhoneNumberRendered = "phone_number_rendered",
            PhoneNumberTruncated = "phone_number_truncated",
            ResultsCount = 0,
            Slug = "slug",
            Stints =
            [
                new()
                {
                    ID = 0,
                    Batch = new()
                    {
                        ID = 0,
                        AltName = "alt_name",
                        Name = "name",
                        ShortName = "short_name",
                    },
                    EndDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    ForHalfBatch = true,
                    InProgress = true,
                    StartDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    Title = "title",
                    Type = Profiles::Type.Employment,
                },
            ],

            BeforeRcMatch = null,
            BioMatch = null,
            DuringRcMatch = null,
            EmailMatch = null,
            EmployerInfoMatch = null,
            EmployerRole = null,
            GitHub = null,
            GitHubMatch = null,
            InterestsMatch = null,
            JoyOfComputingUsername = null,
            PhoneNumber = null,
            PhoneNumberMatch = null,
            Pronouns = null,
            Twitter = null,
            UnformattedPhoneNumber = null,
            ZoomURL = null,
            ZulipID = null,
        };

        Assert.Null(model.BeforeRcMatch);
        Assert.True(model.RawData.ContainsKey("before_rc_match"));
        Assert.Null(model.BioMatch);
        Assert.True(model.RawData.ContainsKey("bio_match"));
        Assert.Null(model.DuringRcMatch);
        Assert.True(model.RawData.ContainsKey("during_rc_match"));
        Assert.Null(model.EmailMatch);
        Assert.True(model.RawData.ContainsKey("email_match"));
        Assert.Null(model.EmployerInfoMatch);
        Assert.True(model.RawData.ContainsKey("employer_info_match"));
        Assert.Null(model.EmployerRole);
        Assert.True(model.RawData.ContainsKey("employer_role"));
        Assert.Null(model.GitHub);
        Assert.True(model.RawData.ContainsKey("github"));
        Assert.Null(model.GitHubMatch);
        Assert.True(model.RawData.ContainsKey("github_match"));
        Assert.Null(model.InterestsMatch);
        Assert.True(model.RawData.ContainsKey("interests_match"));
        Assert.Null(model.JoyOfComputingUsername);
        Assert.True(model.RawData.ContainsKey("joy_of_computing_username"));
        Assert.Null(model.PhoneNumber);
        Assert.True(model.RawData.ContainsKey("phone_number"));
        Assert.Null(model.PhoneNumberMatch);
        Assert.True(model.RawData.ContainsKey("phone_number_match"));
        Assert.Null(model.Pronouns);
        Assert.True(model.RawData.ContainsKey("pronouns"));
        Assert.Null(model.Twitter);
        Assert.True(model.RawData.ContainsKey("twitter"));
        Assert.Null(model.UnformattedPhoneNumber);
        Assert.True(model.RawData.ContainsKey("unformatted_phone_number"));
        Assert.Null(model.ZoomURL);
        Assert.True(model.RawData.ContainsKey("zoom_url"));
        Assert.Null(model.ZulipID);
        Assert.True(model.RawData.ContainsKey("zulip_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Profiles::Profile
        {
            ID = 0,
            BeforeRcHl = "before_rc_hl",
            BeforeRcRendered = "before_rc_rendered",
            BeforeRcTruncated = "before_rc_truncated",
            BioHl = "bio_hl",
            BioRendered = "bio_rendered",
            BioTruncated = "bio_truncated",
            Company = new() { ID = 0, Name = "name" },
            CurrentLocation = new()
            {
                ID = 0,
                AsciiName = "ascii_name",
                Name = "name",
                ShortName = "short_name",
                Type = "type",
            },
            DuringRcHl = "during_rc_hl",
            DuringRcRendered = "during_rc_rendered",
            DuringRcTruncated = "during_rc_truncated",
            Email = "dev@stainless.com",
            EmailHl = "email_hl",
            EmailRendered = "email_rendered",
            EmailTruncated = "email_truncated",
            EmployerInfoHl = "employer_info_hl",
            EmployerInfoRendered = "employer_info_rendered",
            EmployerInfoTruncated = "employer_info_truncated",
            FirstName = "first_name",
            GitHubHl = "github_hl",
            GitHubRendered = "github_rendered",
            GitHubTruncated = "github_truncated",
            ImagePath = "image_path",
            InterestsHl = "interests_hl",
            InterestsRendered = "interests_rendered",
            InterestsTruncated = "interests_truncated",
            LastName = "last_name",
            Name = "name",
            NameHl = "name_hl",
            PhoneNumberHl = "phone_number_hl",
            PhoneNumberRendered = "phone_number_rendered",
            PhoneNumberTruncated = "phone_number_truncated",
            ResultsCount = 0,
            Slug = "slug",
            Stints =
            [
                new()
                {
                    ID = 0,
                    Batch = new()
                    {
                        ID = 0,
                        AltName = "alt_name",
                        Name = "name",
                        ShortName = "short_name",
                    },
                    EndDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    ForHalfBatch = true,
                    InProgress = true,
                    StartDate =
#if NET
                    DateOnly
#else
                    DateTimeOffset
#endif
                    .Parse("2019-12-27"),
                    Title = "title",
                    Type = Profiles::Type.Employment,
                },
            ],

            BeforeRcMatch = null,
            BioMatch = null,
            DuringRcMatch = null,
            EmailMatch = null,
            EmployerInfoMatch = null,
            EmployerRole = null,
            GitHub = null,
            GitHubMatch = null,
            InterestsMatch = null,
            JoyOfComputingUsername = null,
            PhoneNumber = null,
            PhoneNumberMatch = null,
            Pronouns = null,
            Twitter = null,
            UnformattedPhoneNumber = null,
            ZoomURL = null,
            ZulipID = null,
        };

        model.Validate();
    }
}

public class CompanyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Profiles::Company { ID = 0, Name = "name" };

        long expectedID = 0;
        string expectedName = "name";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Profiles::Company { ID = 0, Name = "name" };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Profiles::Company>(json);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Profiles::Company { ID = 0, Name = "name" };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Profiles::Company>(json);
        Assert.NotNull(deserialized);

        long expectedID = 0;
        string expectedName = "name";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Profiles::Company { ID = 0, Name = "name" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Profiles::Company { };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Profiles::Company { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Profiles::Company
        {
            // Null should be interpreted as omitted for these properties
            ID = null,
            Name = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Profiles::Company
        {
            // Null should be interpreted as omitted for these properties
            ID = null,
            Name = null,
        };

        model.Validate();
    }
}

public class StintTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Profiles::Stint
        {
            ID = 0,
            Batch = new()
            {
                ID = 0,
                AltName = "alt_name",
                Name = "name",
                ShortName = "short_name",
            },
            EndDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            ForHalfBatch = true,
            InProgress = true,
            StartDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Title = "title",
            Type = Profiles::Type.Employment,
        };

        long expectedID = 0;
        Profiles::Batch expectedBatch = new()
        {
            ID = 0,
            AltName = "alt_name",
            Name = "name",
            ShortName = "short_name",
        };

#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        expectedEndDate =
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        .Parse("2019-12-27");
        bool expectedForHalfBatch = true;
        bool expectedInProgress = true;

#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        expectedStartDate =
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        .Parse("2019-12-27");
        string expectedTitle = "title";
        ApiEnum<string, Profiles::Type> expectedType = Profiles::Type.Employment;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBatch, model.Batch);
        Assert.Equal(expectedEndDate, model.EndDate);
        Assert.Equal(expectedForHalfBatch, model.ForHalfBatch);
        Assert.Equal(expectedInProgress, model.InProgress);
        Assert.Equal(expectedStartDate, model.StartDate);
        Assert.Equal(expectedTitle, model.Title);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Profiles::Stint
        {
            ID = 0,
            Batch = new()
            {
                ID = 0,
                AltName = "alt_name",
                Name = "name",
                ShortName = "short_name",
            },
            EndDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            ForHalfBatch = true,
            InProgress = true,
            StartDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Title = "title",
            Type = Profiles::Type.Employment,
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Profiles::Stint>(json);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Profiles::Stint
        {
            ID = 0,
            Batch = new()
            {
                ID = 0,
                AltName = "alt_name",
                Name = "name",
                ShortName = "short_name",
            },
            EndDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            ForHalfBatch = true,
            InProgress = true,
            StartDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Title = "title",
            Type = Profiles::Type.Employment,
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Profiles::Stint>(json);
        Assert.NotNull(deserialized);

        long expectedID = 0;
        Profiles::Batch expectedBatch = new()
        {
            ID = 0,
            AltName = "alt_name",
            Name = "name",
            ShortName = "short_name",
        };

#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        expectedEndDate =
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        .Parse("2019-12-27");
        bool expectedForHalfBatch = true;
        bool expectedInProgress = true;

#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        expectedStartDate =
#if NET
        DateOnly
#else
        DateTimeOffset
#endif
        .Parse("2019-12-27");
        string expectedTitle = "title";
        ApiEnum<string, Profiles::Type> expectedType = Profiles::Type.Employment;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBatch, deserialized.Batch);
        Assert.Equal(expectedEndDate, deserialized.EndDate);
        Assert.Equal(expectedForHalfBatch, deserialized.ForHalfBatch);
        Assert.Equal(expectedInProgress, deserialized.InProgress);
        Assert.Equal(expectedStartDate, deserialized.StartDate);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Profiles::Stint
        {
            ID = 0,
            Batch = new()
            {
                ID = 0,
                AltName = "alt_name",
                Name = "name",
                ShortName = "short_name",
            },
            EndDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            ForHalfBatch = true,
            InProgress = true,
            StartDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Title = "title",
            Type = Profiles::Type.Employment,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Profiles::Stint { EndDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"), Title = "title" };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Batch);
        Assert.False(model.RawData.ContainsKey("batch"));
        Assert.Null(model.ForHalfBatch);
        Assert.False(model.RawData.ContainsKey("for_half_batch"));
        Assert.Null(model.InProgress);
        Assert.False(model.RawData.ContainsKey("in_progress"));
        Assert.Null(model.StartDate);
        Assert.False(model.RawData.ContainsKey("start_date"));
        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Profiles::Stint { EndDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"), Title = "title" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Profiles::Stint
        {
            EndDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Title = "title",

            // Null should be interpreted as omitted for these properties
            ID = null,
            Batch = null,
            ForHalfBatch = null,
            InProgress = null,
            StartDate = null,
            Type = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Batch);
        Assert.False(model.RawData.ContainsKey("batch"));
        Assert.Null(model.ForHalfBatch);
        Assert.False(model.RawData.ContainsKey("for_half_batch"));
        Assert.Null(model.InProgress);
        Assert.False(model.RawData.ContainsKey("in_progress"));
        Assert.Null(model.StartDate);
        Assert.False(model.RawData.ContainsKey("start_date"));
        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Profiles::Stint
        {
            EndDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Title = "title",

            // Null should be interpreted as omitted for these properties
            ID = null,
            Batch = null,
            ForHalfBatch = null,
            InProgress = null,
            StartDate = null,
            Type = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Profiles::Stint
        {
            ID = 0,
            Batch = new()
            {
                ID = 0,
                AltName = "alt_name",
                Name = "name",
                ShortName = "short_name",
            },
            ForHalfBatch = true,
            InProgress = true,
            StartDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Type = Profiles::Type.Employment,
        };

        Assert.Null(model.EndDate);
        Assert.False(model.RawData.ContainsKey("end_date"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Profiles::Stint
        {
            ID = 0,
            Batch = new()
            {
                ID = 0,
                AltName = "alt_name",
                Name = "name",
                ShortName = "short_name",
            },
            ForHalfBatch = true,
            InProgress = true,
            StartDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Type = Profiles::Type.Employment,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Profiles::Stint
        {
            ID = 0,
            Batch = new()
            {
                ID = 0,
                AltName = "alt_name",
                Name = "name",
                ShortName = "short_name",
            },
            ForHalfBatch = true,
            InProgress = true,
            StartDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Type = Profiles::Type.Employment,

            EndDate = null,
            Title = null,
        };

        Assert.Null(model.EndDate);
        Assert.True(model.RawData.ContainsKey("end_date"));
        Assert.Null(model.Title);
        Assert.True(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Profiles::Stint
        {
            ID = 0,
            Batch = new()
            {
                ID = 0,
                AltName = "alt_name",
                Name = "name",
                ShortName = "short_name",
            },
            ForHalfBatch = true,
            InProgress = true,
            StartDate =
#if NET
            DateOnly
#else
            DateTimeOffset
#endif
            .Parse("2019-12-27"),
            Type = Profiles::Type.Employment,

            EndDate = null,
            Title = null,
        };

        model.Validate();
    }
}

public class BatchTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Profiles::Batch
        {
            ID = 0,
            AltName = "alt_name",
            Name = "name",
            ShortName = "short_name",
        };

        long expectedID = 0;
        string expectedAltName = "alt_name";
        string expectedName = "name";
        string expectedShortName = "short_name";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAltName, model.AltName);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedShortName, model.ShortName);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Profiles::Batch
        {
            ID = 0,
            AltName = "alt_name",
            Name = "name",
            ShortName = "short_name",
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Profiles::Batch>(json);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Profiles::Batch
        {
            ID = 0,
            AltName = "alt_name",
            Name = "name",
            ShortName = "short_name",
        };

        string json = JsonSerializer.Serialize(model);
        var deserialized = JsonSerializer.Deserialize<Profiles::Batch>(json);
        Assert.NotNull(deserialized);

        long expectedID = 0;
        string expectedAltName = "alt_name";
        string expectedName = "name";
        string expectedShortName = "short_name";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAltName, deserialized.AltName);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedShortName, deserialized.ShortName);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Profiles::Batch
        {
            ID = 0,
            AltName = "alt_name",
            Name = "name",
            ShortName = "short_name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Profiles::Batch { };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.AltName);
        Assert.False(model.RawData.ContainsKey("alt_name"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.ShortName);
        Assert.False(model.RawData.ContainsKey("short_name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Profiles::Batch { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Profiles::Batch
        {
            // Null should be interpreted as omitted for these properties
            ID = null,
            AltName = null,
            Name = null,
            ShortName = null,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.AltName);
        Assert.False(model.RawData.ContainsKey("alt_name"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.ShortName);
        Assert.False(model.RawData.ContainsKey("short_name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Profiles::Batch
        {
            // Null should be interpreted as omitted for these properties
            ID = null,
            AltName = null,
            Name = null,
            ShortName = null,
        };

        model.Validate();
    }
}
