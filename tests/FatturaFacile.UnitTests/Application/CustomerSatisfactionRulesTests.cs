// <copyright file="CustomerSatisfactionRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.CustomerSatisfaction;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>
/// Unit tests of the survey rules and messages.
/// </summary>
public sealed class CustomerSatisfactionRulesTests
{
    /// <summary>The locale falls back to the language and then to English.</summary>
    /// <param name="input">The code.</param>
    /// <param name="expected">The supported locale.</param>
    [Theory]
    [InlineData("it_ch", "it-CH")]
    [InlineData("de-AT", "de-CH")]
    [InlineData("fr", "fr-CH")]
    [InlineData("es", "en")]
    [InlineData(null, "en")]
    public void Normalize_PicksASupportedLocale(string? input, string expected) => Assert.Equal(expected, SurveyLocales.Normalize(input));

    /// <summary>A text of the same language comes before the English one.</summary>
    [Fact]
    public void Pick_PrefersTheLanguage()
    {
        var texts = new Dictionary<string, string>(StringComparer.Ordinal) { ["en"] = "hello", ["it-CH"] = "ciao" };
        Assert.Equal("ciao", SurveyLocales.Pick(texts, "it-IT"));
        Assert.Equal("hello", SurveyLocales.Pick(texts, "de-CH"));
    }

    /// <summary>Every condition of a rule must hold.</summary>
    [Fact]
    public void Filters_RequireEveryCondition()
    {
        var filters = new SurveyTriggerFilters { BranchCode = ["LUG"], MinAmount = 100m };
        Assert.True(filters.Accepts(new SurveyEventFacts { BranchCode = "LUG", Amount = 100m }));
        Assert.False(filters.Accepts(new SurveyEventFacts { BranchCode = "LUG", Amount = 99m }));
        Assert.False(filters.Accepts(new SurveyEventFacts { Amount = 200m }));
    }

    /// <summary>An email carries one link per score and the opt-out; an SMS carries the landing page.</summary>
    [Fact]
    public void Compose_BuildsTheLinks()
    {
        var composer = new SurveyMessageComposer(
            Options.Create(new CustomerSatisfactionOptions { ApiUrl = "https://api.test/" }),
            Options.Create(new ReportLinkOptions { FrontendUrl = "https://app.test" }));
        var template = new SurveyTemplate { SurveyType = SurveyVocabulary.Csat, Name = "CSAT" };
        template.Messages["en"] = new SurveyMessageText { Subject = "Hi {customer_name}", Body = "Rate us" };
        var dispatch = new SurveyDispatch { DispatchToken = "abc", Locale = "en" };

        var email = composer.Compose(dispatch, template, "Ada");
        Assert.Equal("Hi Ada", email.Subject);
        Assert.Contains("https://api.test/api/v1/public/surveys/abc/rate/5", email.Body, StringComparison.Ordinal);
        Assert.EndsWith("/abc/opt-out", email.Body, StringComparison.Ordinal);

        dispatch.Channel = SurveyVocabulary.Sms;
        Assert.Contains("https://app.test/survey/abc", composer.Compose(dispatch, template, "Ada").Body, StringComparison.Ordinal);
    }

    /// <summary>A new rule needs its code, name, instrument, event and channels; a change only what it names.</summary>
    [Fact]
    public void Validator_ChecksTheNamedFields()
    {
        var validator = new SaveSurveyTemplateCommandValidator();
        Assert.False(validator.Validate(new SaveSurveyTemplateCommand()).IsValid);
        Assert.True(validator.Validate(new SaveSurveyTemplateCommand { Id = Guid.NewGuid() }).IsValid);
    }
}
