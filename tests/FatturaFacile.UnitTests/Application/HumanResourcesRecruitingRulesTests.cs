// <copyright file="HumanResourcesRecruitingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The default recruiting e-mails, the stages and locales, and the rules of the e-mail template form.</summary>
public sealed class HumanResourcesRecruitingRulesTests
{
    /// <summary>The locales map to a language, and Italy shares the Swiss Italian text.</summary>
    [Fact]
    public void Locales_MapToTheirLanguage()
    {
        Assert.Equal(["it", "de", "fr", "it", "en"], RecruitingLocales.All.Select(RecruitingLocales.LanguageOf));
        Assert.Equal("en", RecruitingLocales.LanguageOf("xx"));
        Assert.Equal(7, ApplicationStages.All.Count);
        Assert.Equal(4, ApplicationStages.Configurable.Count);
        Assert.All(ApplicationStages.Configurable, x => Assert.Contains(x, ApplicationStages.All));
    }

    /// <summary>The default e-mail greets, states the stage with a capital letter and closes, in the language of the locale.</summary>
    [Fact]
    public void DefaultEmail_FollowsTheFrame()
    {
        var (subject, body) = RecruitingDefaults.EmailTemplate(ApplicationStages.Applied, RecruitingLocales.English);
        Assert.Equal("{{company_name}} - {{job_title}}: {{stage_label}}", subject);
        Assert.StartsWith("Dear {{candidate_name}},\n\nWe have received your application", body, StringComparison.Ordinal);
        Assert.EndsWith("\n\nKind regards,\n{{company_name}}", body, StringComparison.Ordinal);

        Assert.Contains(" : ", RecruitingDefaults.EmailTemplate(ApplicationStages.Hired, RecruitingLocales.FrenchSwitzerland).Subject, StringComparison.Ordinal);
        Assert.StartsWith("Guten Tag {{candidate_name}},", RecruitingDefaults.EmailTemplate(ApplicationStages.Rejected, RecruitingLocales.GermanSwitzerland).Body, StringComparison.Ordinal);
        Assert.StartsWith("Gentile {{candidate_name}},", RecruitingDefaults.EmailTemplate(ApplicationStages.OfferExtended, RecruitingLocales.ItalianSwitzerland).Body, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => RecruitingDefaults.EmailTemplate(null!, RecruitingLocales.English));
        Assert.Throws<ArgumentNullException>(() => RecruitingDefaults.EmailTemplate(ApplicationStages.Applied, null!));
    }

    /// <summary>Every stage has a default e-mail in every locale, and Italy reads like Switzerland.</summary>
    [Fact]
    public void DefaultEmail_ExistsForEveryStageAndLocale()
    {
        foreach (var stage in ApplicationStages.All)
        {
            foreach (var locale in RecruitingLocales.All)
            {
                var (subject, body) = RecruitingDefaults.EmailTemplate(stage, locale);
                Assert.NotEmpty(subject);
                Assert.Contains("{{job_title}}", body, StringComparison.Ordinal);
            }

            Assert.Equal(RecruitingDefaults.EmailTemplate(stage, RecruitingLocales.ItalianSwitzerland), RecruitingDefaults.EmailTemplate(stage, RecruitingLocales.ItalianItaly));
        }
    }

    /// <summary>The views show a stored template and a default one, and refuse nothing.</summary>
    [Fact]
    public void Views_ShowStoredAndDefaultTemplates()
    {
        var stored = RecruitingEmailTemplateViews.StoredOf(new RecruitingEmailTemplate { Stage = ApplicationStages.Hired, Locale = RecruitingLocales.GermanSwitzerland, Subject = "S", Body = "B", IsEnabled = false });
        Assert.False(stored.IsDefault);
        Assert.False(stored.IsEnabled);
        Assert.Equal("S", stored.Subject);
        var fallback = RecruitingEmailTemplateViews.DefaultOf(ApplicationStages.Hired, RecruitingLocales.English, isEnabled: true);
        Assert.True(fallback.IsDefault);
        Assert.True(fallback.IsEnabled);
        Assert.Throws<ArgumentNullException>(() => RecruitingEmailTemplateViews.StoredOf(null!));
    }

    /// <summary>The form needs a subject, a body and the flag, and limits their length.</summary>
    [Fact]
    public void Validator_ChecksTheTemplateForm()
    {
        var validator = new UpsertRecruitingEmailTemplateCommandValidator();
        var empty = validator.Validate(new UpsertRecruitingEmailTemplateCommand { Stage = "applied", Locale = "en" });
        Assert.Equal(["subject", "body", "is_enabled"], empty.Errors.Select(x => x.PropertyName));

        var tooLong = validator.Validate(new UpsertRecruitingEmailTemplateCommand
        {
            Subject = new Optional<string?>(new string('s', UpsertRecruitingEmailTemplateCommandValidator.MaximumSubject + 1)),
            Body = new Optional<string?>(new string('b', UpsertRecruitingEmailTemplateCommandValidator.MaximumBody + 1)),
            IsEnabled = new Optional<bool?>(true),
        });
        Assert.Equal(["subject", "body"], tooLong.Errors.Select(x => x.PropertyName));

        var valid = validator.Validate(new UpsertRecruitingEmailTemplateCommand { Subject = new Optional<string?>("Hello"), Body = new Optional<string?>("World"), IsEnabled = new Optional<bool?>(false) });
        Assert.True(valid.IsValid);
    }
}
