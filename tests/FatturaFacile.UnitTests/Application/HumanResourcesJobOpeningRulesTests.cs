// <copyright file="HumanResourcesJobOpeningRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the job openings: texts by language, the field rules, the pipeline switches and the careers texts.</summary>
public sealed class HumanResourcesJobOpeningRulesTests
{
    /// <summary>The languages of an opening keep the known locales once, and a broken value leaves none.</summary>
    [Fact]
    public void Languages_KeepTheKnownLocalesOnce()
    {
        Assert.Equal(["en", "it-CH"], JobOpeningTexts.Languages("""["en","xx",5,"it-CH","en"]"""));
        Assert.Empty(JobOpeningTexts.Languages(null));
        Assert.Empty(JobOpeningTexts.Languages("  "));
        Assert.Empty(JobOpeningTexts.Languages("{}"));
        Assert.Empty(JobOpeningTexts.Languages("not json"));
        Assert.Equal("""["en","de-CH"]""", JobOpeningTexts.WriteLanguages(["en", "de-CH", "en"]));
    }

    /// <summary>The texts are read by locale, a value that is not an object is left out and a field that is not text is empty.</summary>
    [Fact]
    public void Translations_AreReadByLocale()
    {
        var read = JobOpeningTexts.Translations(/*lang=json,strict*/ """{"en":{"title":"T","description":5,"requirements":"R","benefits":null},"de-CH":"x"}""");
        Assert.Equal(["en"], read.Keys);
        Assert.Equal("T", read["en"].Title);
        Assert.Null(read["en"].Description);
        Assert.Equal("R", read["en"].Requirements);
        Assert.Null(read["en"].Benefits);
        Assert.Empty(JobOpeningTexts.Translations(null));
        Assert.Empty(JobOpeningTexts.Translations("[]"));
        Assert.Empty(JobOpeningTexts.Translations("broken"));
        var written = JobOpeningTexts.WriteTranslations(read);
        Assert.Contains("\"title\":\"T\"", written, StringComparison.Ordinal);
        Assert.Equal("T", JobOpeningTexts.Translations(written)["en"].Title);
    }

    /// <summary>The texts a client sent keep the known locales and trim the title.</summary>
    [Fact]
    public void ParseSent_KeepsTheKnownLocales()
    {
        using var document = JsonDocument.Parse("""{"en":{"title":"  Engineer  "},"xx":{"title":"x"},"de-CH":7}""");
        var sent = JobOpeningTexts.ParseSent(document.RootElement);
        Assert.Equal(["en"], sent.Keys);
        Assert.Equal("Engineer", sent["en"].Title);
        using var list = JsonDocument.Parse("[]");
        Assert.Empty(JobOpeningTexts.ParseSent(list.RootElement));
        Assert.Empty(JobOpeningTexts.ParseSent(default));
    }

    /// <summary>A language is complete when it has a title (and a description for the description field).</summary>
    [Fact]
    public void IsWritten_NeedsTheText()
    {
        var texts = JobOpeningTexts.Translations(/*lang=json,strict*/ """{"en":{"title":"T","description":" "}}""");
        Assert.True(JobOpeningTexts.IsWritten(texts, "en", "title"));
        Assert.False(JobOpeningTexts.IsWritten(texts, "en", "description"));
        Assert.False(JobOpeningTexts.IsWritten(texts, "de-CH", "title"));
    }

    /// <summary>The text shown is the language asked for, else English, else the first one published, else the reference.</summary>
    [Fact]
    public void Localized_FallsBack()
    {
        var opening = new JobOpening
        {
            Reference = "JOB-1",
            PublishedLanguages = """["de-CH","en"]""",
            Translations = /*lang=json,strict*/ """{"de-CH":{"title":"Ingenieur","description":"Bauen"},"en":{"title":"Engineer","description":"Build"},"fr-CH":{"title":"Ingénieur","description":"Construire"}}""",
        };
        Assert.Equal(("de-CH", "Ingenieur"), Pick(opening, "de-CH"));
        Assert.Equal(("en", "Engineer"), Pick(opening, "fr-CH"));
        Assert.Equal(("en", "Engineer"), Pick(opening, null));
        opening.Translations = /*lang=json,strict*/ """{"de-CH":{"title":"Ingenieur","description":"Bauen"},"en":{"title":" "}}""";
        Assert.Equal(("de-CH", "Ingenieur"), Pick(opening, "it-CH"));
        opening.PublishedLanguages = "[]";
        Assert.Equal(("de-CH", "Ingenieur"), Pick(opening, null));
        opening.Translations = "{}";
        Assert.Equal(("it-CH", "JOB-1"), Pick(opening, "it-CH"));
        Assert.Equal(("en", "JOB-1"), Pick(opening, null));
    }

    /// <summary>The seats left, the money and the salary range are computed from the opening.</summary>
    [Fact]
    public void Seats_AndSalary_AreComputed()
    {
        Assert.Equal(1, JobOpeningTexts.Remaining(new JobOpening { OpeningsCount = 3, HiresCount = 2 }));
        Assert.Equal(0, JobOpeningTexts.Remaining(new JobOpening { OpeningsCount = 1, HiresCount = 4 }));
        Assert.Equal("1234.50", JobOpeningTexts.Money(1234.5m));
        Assert.Null(JobOpeningViews.SalaryOf(new JobOpening()));
        var range = JobOpeningViews.SalaryOf(new JobOpening { SalaryMin = 100.005m, SalaryCurrency = "CHF" });
        Assert.Equal(100.01m, range!.Min);
        Assert.Null(range.Max);
        Assert.Equal("CHF", range.Currency);
        Assert.Equal("EUR", JobOpeningViews.SalaryOf(new JobOpening { SalaryMax = 5m })!.Currency);
    }

    /// <summary>Numbers are read from JSON numbers and numeric text only.</summary>
    [Fact]
    public void Numbers_AreReadFromNumbersAndText()
    {
        Assert.Equal(12.5m, JobOpeningNumbers.Read(Json("12.5")));
        Assert.Equal(7m, JobOpeningNumbers.Read(Json("\"7\"")));
        Assert.Null(JobOpeningNumbers.Read(Json("\"abc\"")));
        Assert.Null(JobOpeningNumbers.Read(Json("true")));
        Assert.Null(JobOpeningNumbers.Read(default));
    }

    /// <summary>The salary range sent is rounded, defaulted to EUR or cleared.</summary>
    [Fact]
    public void ApplySalary_RoundsDefaultsAndClears()
    {
        var opening = new JobOpening { SalaryMin = 1, SalaryMax = 2, SalaryCurrency = "CHF" };
        JobOpeningChanges.ApplySalary(opening, Json(/*lang=json,strict*/ """{"min":"10.005","max":20,"currency":"CHF"}"""));
        AssertSalary(opening, 10.01m, 20m, "CHF");
        JobOpeningChanges.ApplySalary(opening, Json(/*lang=json,strict*/ """{"min":5}"""));
        AssertSalary(opening, 5m, null, "EUR");
        JobOpeningChanges.ApplySalary(opening, Json(/*lang=json,strict*/ """{"min":null,"max":"x"}"""));
        AssertSalary(opening, null, null, null);
        JobOpeningChanges.ApplySalary(opening, Json(/*lang=json,strict*/ """{"min":3,"currency":5}"""));
        Assert.Equal("EUR", opening.SalaryCurrency);
        JobOpeningChanges.ApplySalary(opening, null);
        Assert.Null(opening.SalaryMin);
        JobOpeningChanges.ApplySalary(opening, Json("[1]"));
        Assert.Null(opening.SalaryMax);
    }

    /// <summary>An opening that is complete passes, and every missing text of a published language is reported.</summary>
    [Fact]
    public void Completeness_ReportsTheMissingTexts()
    {
        var complete = new JobOpening { PublishedLanguages = """["en"]""", Translations = /*lang=json,strict*/ """{"en":{"title":"T","description":"D"}}""" };
        Assert.Empty(JobOpeningCompleteness.Failures(complete));
        var gaps = JobOpeningCompleteness.Failures(new JobOpening { PublishedLanguages = """["en","fr-CH"]""", Translations = /*lang=json,strict*/ """{"en":{"title":"T"}}""" });
        Assert.Equal(["translations.en.description", "translations.fr-CH.title", "translations.fr-CH.description"], gaps.Select(x => x.PropertyName));
        Assert.Equal(["published_languages"], JobOpeningCompleteness.Failures(new JobOpening()).Select(x => x.PropertyName));
    }

    /// <summary>The field rules of an opening name every field that is wrong and pass a complete one.</summary>
    [Fact]
    public void InputRules_CheckEveryField()
    {
        var failures = new List<ValidationFailure>();
        JobOpeningInputRules.Check(failures, new JobOpeningInput(), Presence.Required);
        Assert.Equal(["position_id", "location_site", "employment_type", "published_languages", "translations"], failures.Select(x => x.PropertyName));

        failures.Clear();
        JobOpeningInputRules.Check(failures, new JobOpeningInput(), Presence.RequiredWhenSent);
        Assert.Empty(failures);
        JobOpeningInputRules.Check(
            failures,
            new JobOpeningInput { PublishedLanguages = new Optional<IReadOnlyList<string>?>(value: null), Translations = new Optional<JsonElement?>(value: null) },
            Presence.RequiredWhenSent);
        Assert.Equal(["published_languages", "translations"], failures.Select(x => x.PropertyName));

        failures.Clear();
        JobOpeningInputRules.Check(
            failures,
            new JobOpeningInput
            {
                PositionId = new Optional<Guid?>(Guid.NewGuid()),
                LocationSite = new Optional<string?>("Lugano"),
                EmploymentType = new Optional<string?>("seasonal"),
                OpeningsCount = new Optional<int?>(1000),
                SalaryRangePublic = new Optional<JsonElement?>(Json(/*lang=json,strict*/ """{"min":1,"max":"2","currency":"CHF"}""")),
                PublishedLanguages = new Optional<IReadOnlyList<string>?>(["en", "it-IT"]),
                Translations = new Optional<JsonElement?>(Json("[]")),
            },
            Presence.Required);
        Assert.Empty(failures);

        JobOpeningInputRules.Check(
            failures,
            new JobOpeningInput
            {
                OpeningsCount = new Optional<int?>(1001),
                SalaryRangePublic = new Optional<JsonElement?>(Json("5")),
                Translations = new Optional<JsonElement?>(Json(/*lang=json,strict*/ """{"en":{"title":5,"benefits":null,"description":"ok"}}""")),
            },
            Presence.Optional);
        Assert.Equal(["openings_count", "salary_range_public", "translations.en.title"], failures.Select(x => x.PropertyName));

        failures.Clear();
        JobOpeningInputRules.Check(
            failures,
            new JobOpeningInput { SalaryRangePublic = new Optional<JsonElement?>(Json(/*lang=json,strict*/ """{"min":"x","max":-1}""")), Translations = new Optional<JsonElement?>(Json("[1]")) },
            Presence.Optional);
        Assert.Equal(["salary_range_public.min", "salary_range_public.max", "translations"], failures.Select(x => x.PropertyName));
    }

    /// <summary>The stage switches fall back to the defaults, merge what is sent and survive broken JSON.</summary>
    [Fact]
    public void PipelineConfig_MergesTheSwitches()
    {
        var defaults = RecruitingPipelineConfig.Stages(null);
        Assert.Equal(7, defaults.Count);
        Assert.Equal([true, false, true, true, false, false, true], defaults.Select(x => x.AutoEmail));
        Assert.All(defaults, x => Assert.True(x.Enabled));
        Assert.Equal("Offer extended", defaults[4].Labels["en"]);

        var stored = RecruitingPipelineConfig.Apply(
            "not json",
            [
                StageOf(ApplicationStages.OfferExtended, enabled: false, autoEmail: true, labels: new Dictionary<string, string?> { ["en"] = "Offer out", ["xx"] = "ignored", ["de-CH"] = null }),
                StageOf(ApplicationStages.Hired, enabled: false),
            ]);
        var merged = RecruitingPipelineConfig.Stages(stored);
        Assert.False(merged[4].Enabled);
        Assert.True(merged[4].AutoEmail);
        Assert.Equal("Offer out", merged[4].Labels["en"]);
        Assert.Equal("Angebot versendet", merged[4].Labels["de-CH"]);
        Assert.True(merged[5].Enabled);
        var again = RecruitingPipelineConfig.Stages(RecruitingPipelineConfig.Apply(stored, [StageOf(ApplicationStages.OfferExtended, enabled: true)]));
        Assert.True(again[4].Enabled);
        Assert.Equal("Offer out", again[4].Labels["en"]);
        Assert.Equal(7, RecruitingPipelineConfig.Stages(/*lang=json,strict*/ """{"hr_screening":5,"applied":{"auto_email":"x","labels":{"en":" "}}}""").Count);
        Assert.Equal(7, RecruitingPipelineConfig.Stages("[1]").Count);
        Assert.Equal("Applied", RecruitingPipelineConfig.Stages(/*lang=json,strict*/ """{"applied":{"labels":{"en":" "}}}""")[0].Labels["en"]);
    }

    /// <summary>The built-in texts and the locale of a request are chosen by language.</summary>
    [Fact]
    public void Texts_AreChosenByLanguage()
    {
        Assert.Equal("Gespräch mit der Führungskraft", RecruitingTexts.StageLabel(ApplicationStages.ManagerInterview, "de-CH"));
        Assert.True(RecruitingTexts.AutoEmail(ApplicationStages.Rejected));
        Assert.False(RecruitingTexts.AutoEmail(ApplicationStages.Hired));
        Assert.Equal("Merci, votre candidature a bien été reçue.", RecruitingTexts.ApplicationReceived("fr-CH"));
        Assert.Equal("Requisiti", RecruitingTexts.SectionLabel("requirements", "it-IT"));
        Assert.Equal("What we offer", RecruitingTexts.SectionLabel("benefits", "en"));
        Assert.Equal("it-IT", RecruitingTexts.LocaleOf("IT-it"));
        Assert.Equal("it-CH", RecruitingTexts.LocaleOf("it"));
        Assert.Equal("de-CH", RecruitingTexts.LocaleOf("de-AT"));
        Assert.Equal("fr-CH", RecruitingTexts.LocaleOf("fr"));
        Assert.Equal("en", RecruitingTexts.LocaleOf("pt"));
        Assert.Equal("en", RecruitingTexts.LocaleOf(null));
        Assert.Equal("en", RecruitingTexts.LocaleOf("x"));
        Assert.Equal("de-CH", PublicLocale.Of("de-CH"));
        Assert.Null(PublicLocale.Of("de"));
        Assert.Null(PublicLocale.Of(null));
    }

    /// <summary>The CV of a candidate must be a real pdf, doc or docx within the size limit.</summary>
    [Fact]
    public void CvRules_CheckTheTypeAndTheBytes()
    {
        Assert.Equal("application/pdf", CandidateCvRules.ContentTypeOf(new EmployeeDocumentUpload("cv.PDF", "%PDF-1"u8.ToArray())));
        Assert.Equal("application/msword", CandidateCvRules.ContentTypeOf(new EmployeeDocumentUpload("cv.doc", new byte[] { 0xD0, 0xCF, 0x11, 0xE0 })));
        Assert.Null(CandidateCvRules.ContentTypeOf(new EmployeeDocumentUpload("cv.png", new byte[] { 0x89, 0x50, 0x4E, 0x47 })));
        Assert.Null(CandidateCvRules.ContentTypeOf(new EmployeeDocumentUpload("cv.pdf", "text"u8.ToArray())));
    }

    /// <summary>A card shows the decrypted personal data, and an erased application keeps its fixed text.</summary>
    [Fact]
    public void Cards_ShowThePersonalData()
    {
        var protector = new Mock<ISecretProtector>();
        protector.Setup(x => x.Unprotect(It.IsAny<string>())).Returns((string value) => value.ToUpperInvariant());
        var live = new CandidateApplication { FirstName = "ada", LastName = "lovelace", Email = "a@x.test", Phone = "1", Skills = """["C#"]""", Stage = ApplicationStages.Applied };
        var card = CandidateViews.CardOf(live, "Engineer", protector.Object);
        Assert.Equal("ADA LOVELACE", card.FullName);
        Assert.Equal("A@X.TEST", card.Email);
        Assert.Equal(["C#"], card.Skills);
        Assert.False(card.IsAnonymized);
        var erased = CandidateViews.CardOf(new CandidateApplication { FirstName = "Anonymized", LastName = "Candidate", Skills = "broken", AnonymizedAt = DateTime.UtcNow }, null, protector.Object);
        Assert.Equal("Anonymized Candidate", erased.FullName);
        Assert.Null(erased.Email);
        Assert.Empty(erased.Skills);
        Assert.True(erased.IsAnonymized);
        Assert.Empty(CandidateViews.CardOf(new CandidateApplication { FirstName = "a", LastName = "b", Skills = " " }, null, protector.Object).Skills);
        Assert.Null(CandidateViews.Plain(string.Empty, erased: false, protector.Object));
    }

    /// <summary>An opening is shown to the public in the language chosen, with its link and salary.</summary>
    [Fact]
    public void PublicJob_ShowsTheChosenLanguage()
    {
        var opening = new JobOpening
        {
            Reference = "JOB-9",
            PublishedLanguages = """["en"]""",
            Translations = /*lang=json,strict*/ """{"en":{"title":"Engineer","description":"Build","requirements":"C#"}}""",
            LocationSite = "Lugano",
            EmploymentType = "full_time",
            SalaryMin = 1,
        };
        var job = JobOpeningViews.PublicOf(opening, "it-CH", "Engineering", "https://example.test/job");
        Assert.Equal("Engineer", job.Title);
        Assert.Equal("en", job.Locale);
        Assert.Equal("C#", job.Requirements);
        Assert.Equal("Engineering", job.DepartmentName);
        Assert.Equal("https://example.test/job", job.ApplyUrl);
        Assert.NotNull(job.SalaryRangePublic);
        var plain = JobOpeningViews.OpeningOf(opening, "Position", null, 4);
        Assert.Equal(4, plain.ApplicationsCount);
        Assert.Equal("Position", plain.PositionTitle);
    }

    private static void AssertSalary(JobOpening opening, decimal? min, decimal? max, string? currency)
    {
        Assert.Equal(min, opening.SalaryMin);
        Assert.Equal(max, opening.SalaryMax);
        Assert.Equal(currency, opening.SalaryCurrency);
    }

    private static (string Locale, string Title) Pick(JobOpening opening, string? locale)
    {
        var (chosen, texts) = JobOpeningTexts.Localized(opening, locale);
        return (chosen, texts.Title!);
    }

    private static PipelineStageInput StageOf(string stage, bool? enabled = null, bool? autoEmail = null, IReadOnlyDictionary<string, string?>? labels = null) => new()
    {
        Stage = new Optional<string?>(stage),
        Enabled = enabled is null ? default : new Optional<bool?>(enabled),
        AutoEmail = autoEmail is null ? default : new Optional<bool?>(autoEmail),
        Labels = labels is null ? default : new Optional<IReadOnlyDictionary<string, string?>?>(labels),
    };

    private static JsonElement Json(string text)
    {
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }
}
