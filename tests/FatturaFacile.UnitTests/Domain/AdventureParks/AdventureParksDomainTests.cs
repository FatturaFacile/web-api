// <copyright file="AdventureParksDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.Domain.AdventureParks;

public sealed class AdventureParksDomainTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    [Fact]
    public void ADailyCheckPassesOnlyWhenEveryPointIsOk()
    {
        var passing = new DailyCourseCheck(Day, "Luca");
        var failing = new DailyCourseCheck(Day, "Luca");
        var fresh = new DailyCourseCheck(Day, "Luca");

        passing.Record([new DailyCheckItem("signage", Ok: true, Notes: null), new DailyCheckItem("first_aid_kit", Ok: true, Notes: "full")]);
        failing.Record([new DailyCheckItem("signage", Ok: true, Notes: null), new DailyCheckItem("safety_nets", Ok: false, Notes: "torn")]);

        Assert.Equal(InspectionOutcomes.Pass, passing.Outcome);
        Assert.Equal(2, passing.Items.Count);
        Assert.Equal(InspectionOutcomes.Fail, failing.Outcome);
        Assert.Equal(InspectionOutcomes.Pass, fresh.Outcome);
        Assert.Empty(fresh.Items);
        Assert.Throws<ArgumentNullException>(() => fresh.Record(null!));
        Assert.Throws<ArgumentException>(() => new DailyCourseCheck(Day, " "));
        fresh.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, fresh.TenantId);
    }

    [Fact]
    public void AnInspectionLogKeepsWhatItWasCreatedWith()
    {
        var assetId = Guid.CreateVersion7();

        var log = new PpeInspectionLog(assetId, InspectionTypes.AnnualEn365, InspectionOutcomes.Pass, Day);

        Assert.Equal(assetId, log.PpeAssetId);
        Assert.Equal(InspectionTypes.AnnualEn365, log.InspectionType);
        Assert.Equal(InspectionOutcomes.Pass, log.Outcome);
        Assert.Equal(Day, log.InspectedOn);
        Assert.Empty(log.Checklist);
        Assert.Throws<ArgumentException>(() => new PpeInspectionLog(assetId, " ", InspectionOutcomes.Pass, Day));
        Assert.Throws<ArgumentException>(() => new PpeInspectionLog(assetId, InspectionTypes.Incident, " ", Day));
        log.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, log.TenantId);
    }

    [Fact]
    public void AWorkshopNameFallsBackToEnglishThenToTheCode()
    {
        var workshop = new EducationalWorkshop("BEES")
        {
            NameTranslations = new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = "Api", ["en"] = "Bees", ["de"] = null },
        };
        var nameless = new EducationalWorkshop("GARDEN");

        Assert.Equal("Api", workshop.LocalizedName("it"));
        Assert.Equal("Bees", workshop.LocalizedName("fr"));
        Assert.Equal("Bees", workshop.LocalizedName("de"));
        Assert.Equal("GARDEN", nameless.LocalizedName("it"));
        Assert.Throws<ArgumentNullException>(() => workshop.LocalizedName(null!));
        Assert.Throws<ArgumentException>(() => new EducationalWorkshop(" "));
    }

    [Fact]
    public void ACopyHasTheValuesOfTheStandardWorkshopAndItsOwnTranslations()
    {
        var tenant = Guid.CreateVersion7();
        var standard = new EducationalWorkshop("BEES")
        {
            DurationMinutes = 90,
            MaxParticipants = 25,
            PricePerStudent = 7m,
            IsActive = false,
            NameTranslations = new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Bees" },
            DescriptionTranslations = new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "About bees" },
        };

        var copy = standard.CopyFor(tenant);
        copy.NameTranslations = new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Other" };

        Assert.NotEqual(standard.Id, copy.Id);
        Assert.Null(standard.TenantId);
        Assert.Equal(tenant, copy.TenantId);
        Assert.Equal("BEES", copy.Code);
        Assert.Equal((90, 25, 7m, false), (copy.DurationMinutes, copy.MaxParticipants, copy.PricePerStudent, copy.IsActive));
        Assert.Equal("About bees", copy.DescriptionTranslations["en"]);
        Assert.Equal("Bees", standard.NameTranslations["en"]);
    }

    [Fact]
    public void TheRuleExceptionKeepsItsCodeAndContext()
    {
        var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["serial_code"] = "AD-1" };

        var coded = new AdventureParksRuleException("ppe_in_use", "In use.", context);
        var plain = new AdventureParksRuleException("Plain.");
        var wrapped = new AdventureParksRuleException("Wrapped.", new InvalidOperationException("inner"));

        Assert.Equal("ppe_in_use", coded.Code);
        Assert.Equal("AD-1", coded.Parameters["serial_code"]);
        Assert.Equal("In use.", coded.Message);
        Assert.Equal("refused", new AdventureParksRuleException().Code);
        Assert.Equal("refused", plain.Code);
        Assert.Equal("Plain.", plain.Message);
        Assert.Equal("domain_error", wrapped.Code);
        Assert.IsType<InvalidOperationException>(wrapped.InnerException);
        Assert.Empty(new AdventureParksRuleException("c", "m").Parameters);
    }

    [Fact]
    public void TheVocabulariesListEveryValue()
    {
        Assert.Equal(7, PpeCategories.All.Count);
        Assert.Equal(5, PpeSizes.All.Count);
        Assert.Equal(5, PpeStatuses.All.Count);
        Assert.Equal(3, InspectionTypes.All.Count);
        Assert.Equal([InspectionOutcomes.Pass, InspectionOutcomes.Fail], InspectionOutcomes.All);
        Assert.Equal(10, AdventureParksDefaults.DailyCheckItems.Count);
        Assert.Equal(12, AdventureParksDefaults.AnnualInspectionMonths);
        Assert.Equal(30, AdventureParksDefaults.AlertDays);
        Assert.Equal(700_000, AdventureParksDefaults.SignatureMaxLength);
        Assert.Equal("LIFESPAN_EXPIRING", PpeAlertTypes.LifespanExpiring);
        Assert.Equal("INSPECTION_DUE_SOON", PpeAlertTypes.InspectionDueSoon);
    }
}
