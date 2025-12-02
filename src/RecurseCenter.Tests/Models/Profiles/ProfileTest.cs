using System;
using System.Collections.Generic;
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
}
