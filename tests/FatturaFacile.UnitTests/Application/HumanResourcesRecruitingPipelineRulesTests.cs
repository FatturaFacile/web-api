// <copyright file="HumanResourcesRecruitingPipelineRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The pure rules of the hiring pipeline: stage switches, careers texts, e-mail addresses and the views.</summary>
public sealed class HumanResourcesRecruitingPipelineRulesTests
{
    /// <summary>Only a configurable stage switched off in the settings is off.</summary>
    [Fact]
    public void StageSwitches_AreOffOnlyForAConfigurableStageSwitchedOff()
    {
        const string pipeline = /*lang=json,strict*/ """{"hr_screening":{"enabled":false},"technical_interview":{"enabled":true},"manager_interview":{"auto_email":true},"offer_extended":"off","applied":{"enabled":false}}""";
        Assert.False(RecruitingStageSwitches.IsEnabled(pipeline, ApplicationStages.HrScreening));
        Assert.True(RecruitingStageSwitches.IsEnabled(pipeline, ApplicationStages.TechnicalInterview));
        Assert.True(RecruitingStageSwitches.IsEnabled(pipeline, ApplicationStages.ManagerInterview));
        Assert.True(RecruitingStageSwitches.IsEnabled(pipeline, ApplicationStages.OfferExtended));
        Assert.True(RecruitingStageSwitches.IsEnabled(pipeline, ApplicationStages.Applied));
        Assert.True(RecruitingStageSwitches.IsEnabled(null, ApplicationStages.HrScreening));
        Assert.True(RecruitingStageSwitches.IsEnabled("  ", ApplicationStages.HrScreening));
        Assert.True(RecruitingStageSwitches.IsEnabled("[]", ApplicationStages.HrScreening));
        Assert.True(RecruitingStageSwitches.IsEnabled("{broken", ApplicationStages.HrScreening));
        Assert.Throws<ArgumentNullException>(() => RecruitingStageSwitches.IsEnabled(pipeline, null!));
    }

    /// <summary>The texts are read from a JSON object and chosen by locale, then English, then the first one written.</summary>
    [Fact]
    public void CareersTexts_ChooseTheTextByLocale()
    {
        const string texts = /*lang=json,strict*/ """{"de-CH":"Hallo","en":"Hello","it-CH":"Ciao","fr-CH":"","it-IT":4}""";
        Assert.Equal(["de-CH", "en", "it-CH"], CareersTexts.Read(texts).Keys.Order(StringComparer.Ordinal));
        Assert.Equal("Ciao", CareersTexts.Localized(texts, "it-CH"));
        Assert.Equal("Hello", CareersTexts.Localized(texts, "fr-CH"));
        Assert.Equal("Hello", CareersTexts.Localized(texts, null));
        Assert.Equal("Hallo", CareersTexts.Localized(/*lang=json,strict*/ """{"de-CH":"Hallo"}""", "it-CH"));
        Assert.Equal(string.Empty, CareersTexts.Localized("{}", "en"));
        Assert.Empty(CareersTexts.Read(null));
        Assert.Empty(CareersTexts.Read(" "));
        Assert.Empty(CareersTexts.Read("[1]"));
        Assert.Empty(CareersTexts.Read("null"));
        Assert.Empty(CareersTexts.Read("not json"));
    }

    /// <summary>Only a plain address with a dotted domain is accepted.</summary>
    [Fact]
    public void Email_AcceptsOnlyPlainAddresses()
    {
        Assert.True(RecruitingEmail.IsValid("ada@example.test"));
        Assert.False(RecruitingEmail.IsValid("ada@localhost"));
        Assert.False(RecruitingEmail.IsValid("Ada <ada@example.test>"));
        Assert.False(RecruitingEmail.IsValid("not-an-email"));
        Assert.Throws<ArgumentNullException>(() => RecruitingEmail.IsValid(null!));
    }

    /// <summary>The views show the records and refuse missing ones.</summary>
    [Fact]
    public void Views_ShowTheRecords_AndRefuseNull()
    {
        var posting = new JobPosting { Title = "Engineer", Status = JobPostingStatuses.Open, EmploymentType = "full_time" };
        Assert.Equal("Engineer", RecruitingViews.PostingOf(posting).Title);
        var stage = new PipelineStage { Name = "Offerta", SortOrder = 30, Outcome = PipelineOutcomes.Hired };
        var shown = RecruitingViews.StageOf(stage);
        Assert.Equal(30, shown.SortOrder);
        Assert.Equal(PipelineOutcomes.Hired, shown.Outcome);
        var stageEvent = new ApplicationStageEvent { PipelineStageId = stage.Id, OccurredAt = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc) };
        Assert.Equal(stage.Id, RecruitingViews.EventOf(stageEvent).PipelineStageId);
        Assert.Throws<ArgumentNullException>(() => RecruitingViews.PostingOf(null!));
        Assert.Throws<ArgumentNullException>(() => RecruitingViews.StageOf(null!));
        Assert.Throws<ArgumentNullException>(() => RecruitingViews.EventOf(null!));
        Assert.Throws<ArgumentNullException>(() => RecruitingViews.NoteOf(null!, null!));
        Assert.Throws<ArgumentNullException>(() => RecruitingViews.NoteOf(new InterviewNote(), null!));
        Assert.Throws<ArgumentNullException>(() => RecruitingViews.ApplicationOf(null!, null, null!));
        Assert.Throws<ArgumentNullException>(() => RecruitingViews.ApplicationOf(new JobApplication(), null, null!));
    }

    /// <summary>The statuses and the defaults of the settings are the ones the legacy module used.</summary>
    [Fact]
    public void Constants_MatchTheLegacyModule()
    {
        Assert.Equal(["draft", "open"], JobPostingStatuses.Creatable);
        Assert.Equal(180, RecruitingSetting.DefaultRetentionDays);
        Assert.Equal(6, RecruitingCareersSettings.DefaultRetentionMonths);
        Assert.Equal("v1", new RecruitingCareersSettings().ConsentTextVersion);
        Assert.Equal(JobApplicationStatuses.Active, new JobApplication().Status);
    }
}
