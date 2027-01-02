// <copyright file="SurveyTemplateDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The stock NPS, CSAT and CES rules of the five events, with the seeded "SURVEY." texts of the five locales.
/// </summary>
public static class SurveyTemplateDefaults
{
    private static readonly string[] Bands = ["low", "mid", "high"];

    /// <summary>Gets the stock rules.</summary>
    public static IReadOnlyList<SurveyTemplateDefinition> All { get; } =
    [
        new("NPS-TICKET-CLOSED", SurveyVocabulary.Nps, SurveyVocabulary.TicketClosed, [SurveyVocabulary.Email, SurveyVocabulary.Sms], 2, AllowVoiceComment: false),
        new("CSAT-ORDER-DELIVERED", SurveyVocabulary.Csat, SurveyVocabulary.OrderDelivered, [SurveyVocabulary.Email, SurveyVocabulary.Sms, SurveyVocabulary.Whatsapp], 24, AllowVoiceComment: false),
        new("CES-FIELD-INTERVENTION", SurveyVocabulary.Ces, SurveyVocabulary.FieldInterventionSigned, [SurveyVocabulary.Email, SurveyVocabulary.Sms], 4, AllowVoiceComment: true),
        new("CSAT-ONBOARDING", SurveyVocabulary.Csat, SurveyVocabulary.OnboardingCompleted, [SurveyVocabulary.Email], 48, AllowVoiceComment: false),
        new("NPS-SEMI-ANNUAL", SurveyVocabulary.Nps, SurveyVocabulary.SemiAnnualActiveClient, [SurveyVocabulary.Email], 0, AllowVoiceComment: false),
    ];

    /// <summary>Builds a stock rule with its texts.</summary>
    /// <param name="definition">The stock rule.</param>
    /// <param name="translator">The translator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule, not yet owned by a company.</returns>
    public static Task<SurveyTemplate> BuildAsync(SurveyTemplateDefinition definition, ITranslator translator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(translator);
        return BuildCoreAsync(definition, translator, cancellationToken);
    }

    private static async Task<SurveyTemplate> BuildCoreAsync(SurveyTemplateDefinition definition, ITranslator translator, CancellationToken cancellationToken)
    {
        async Task<string> TextAsync(string key, string locale)
        {
            var qualified = "SURVEY." + key;
            return await translator.TranslateAsync(qualified, LocaleCode.ResolveBestMatch(locale), parameters: null, cancellationToken).ConfigureAwait(false) ?? qualified;
        }

        var template = new SurveyTemplate
        {
            Code = definition.Code,
            SurveyType = definition.SurveyType,
            TriggerEvent = definition.TriggerEvent,
            Channels = [.. definition.Channels],
            DelayHours = definition.DelayHours,
            AllowVoiceComment = definition.AllowVoiceComment,
            Name = await translator.TranslateAsync("SURVEY.NAME." + definition.Code, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? definition.Code,
            Description = await translator.TranslateAsync("SURVEY.DESCRIPTION." + definition.Code, locale: null, parameters: null, cancellationToken).ConfigureAwait(false),
        };
        foreach (var locale in SurveyLocales.Supported)
        {
            template.Messages[locale] = new SurveyMessageText
            {
                Subject = await TextAsync("SUBJECT." + definition.TriggerEvent, locale).ConfigureAwait(false),
                Body = await TextAsync("BODY." + definition.SurveyType, locale).ConfigureAwait(false),
                OneClickLabel = await TextAsync("ONE_CLICK", locale).ConfigureAwait(false),
            };
        }

        foreach (var band in Bands)
        {
            var questions = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var locale in SurveyLocales.Supported)
            {
                questions[locale] = await TextAsync($"FOLLOW_UP.{band}.{definition.SurveyType}", locale).ConfigureAwait(false);
            }

            template.FollowUpConfig[band] = questions;
        }

        return template;
    }
}
