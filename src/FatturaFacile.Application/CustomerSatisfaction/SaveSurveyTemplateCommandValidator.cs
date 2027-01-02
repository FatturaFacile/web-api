// <copyright file="SaveSurveyTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FluentValidation;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The rules of a survey template; on a change only the named fields are checked.
/// </summary>
public sealed class SaveSurveyTemplateCommandValidator : AbstractValidator<SaveSurveyTemplateCommand>
{
    private static readonly string[] FollowUpBands = ["low", "mid", "high"];

    /// <summary>Initializes a new instance of the <see cref="SaveSurveyTemplateCommandValidator"/> class.</summary>
    public SaveSurveyTemplateCommandValidator()
    {
        _ = RuleFor(c => c.Code.Value).NotEmpty().MaximumLength(SurveyTemplate.CodeMaxLength).Matches("^[A-Z0-9_-]+$", System.Text.RegularExpressions.RegexOptions.None)
            .When(c => c.Id is null || c.Code.HasValue).OverridePropertyName("code");
        _ = RuleFor(c => c.Name.Value).NotEmpty().MaximumLength(SurveyTemplate.NameMaxLength)
            .When(c => c.Id is null || c.Name.HasValue).OverridePropertyName("name");
        _ = RuleFor(c => c.Description.Value).MaximumLength(SurveyTemplate.DescriptionMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.SurveyType.Value).NotEmpty().Must(v => v is not null && SurveyVocabulary.SurveyTypes.Contains(v, StringComparer.Ordinal))
            .When(c => c.Id is null || c.SurveyType.HasValue).OverridePropertyName("survey_type");
        _ = RuleFor(c => c.TriggerEvent.Value).NotEmpty().Must(v => v is not null && SurveyVocabulary.TriggerEvents.Contains(v, StringComparer.Ordinal))
            .When(c => c.Id is null || c.TriggerEvent.HasValue).OverridePropertyName("trigger_event");
        _ = RuleFor(c => c.Channels.Value).NotEmpty().Must(KnownAndDistinct)
            .When(c => c.Id is null || c.Channels.HasValue).OverridePropertyName("channels");
        _ = RuleFor(c => c.Priority.Value).InclusiveBetween(0, 1000).OverridePropertyName("priority");
        _ = RuleFor(c => c.DelayHours.Value).InclusiveBetween(0, 720).OverridePropertyName("delay_hours");
        _ = RuleFor(c => c.CooldownDays.Value).InclusiveBetween(0, 730).OverridePropertyName("cooldown_days");
        _ = RuleFor(c => c.DetractorThreshold.Value).InclusiveBetween(0, 10).OverridePropertyName("detractor_threshold");
        _ = RuleFor(c => c.SlaHours.Value).InclusiveBetween(1, 720).OverridePropertyName("sla_hours");
        _ = RuleFor(c => c.TriggerFilters.Value).Must(ValidFilters).OverridePropertyName("trigger_filters");
        _ = RuleFor(c => c.Messages.Value).Must(ValidMessages).OverridePropertyName("messages");
        _ = RuleFor(c => c.FollowUpConfig.Value).Must(ValidFollowUps).OverridePropertyName("follow_up_config");
        _ = RuleFor(c => c.Dimensions.Value).Must(ValidDimensions).OverridePropertyName("dimensions");
    }

    private static bool KnownAndDistinct(IReadOnlyList<string>? channels)
    {
        if (channels is null)
        {
            return true;
        }

        HashSet<string> distinct = [with(StringComparer.Ordinal), .. channels];
        return distinct.Count == channels.Count && distinct.IsSubsetOf(SurveyVocabulary.Channels);
    }

    private static bool Short(List<string>? values, int maximum) => values?.TrueForAll(v => v is not null && v.Length <= maximum) != false;

    private static bool Short(string? value, int maximum) => value is null || value.Length <= maximum;

    private static bool ValidFilters(SurveyTriggerFilters? filters)
    {
        if (filters is null)
        {
            return true;
        }

        var organisation = Short(filters.DepartmentCode, 60) && Short(filters.BranchCode, 60);
        var offer = Short(filters.ProductLineCode, 60) && Short(filters.CustomerTier, 30);
        return organisation && offer && filters.MinAmount is null or >= 0m;
    }

    private static bool ValidMessages(Dictionary<string, SurveyMessageText>? messages) => messages?.Values.All(ValidMessage) != false;

    private static bool ValidMessage(SurveyMessageText? message)
    {
        if (message is null)
        {
            return false;
        }

        var subject = !string.IsNullOrWhiteSpace(message.Subject) && message.Subject.Length <= 200;
        var body = !string.IsNullOrWhiteSpace(message.Body) && message.Body.Length <= 4000;
        return subject && body && Short(message.OneClickLabel, 200);
    }

    private static bool ValidFollowUps(Dictionary<string, Dictionary<string, string>>? config) => config?.All(ValidQuestions) != false;

    private static bool ValidQuestions(KeyValuePair<string, Dictionary<string, string>> band)
    {
        var known = FollowUpBands.Contains(band.Key, StringComparer.Ordinal);
        return known && band.Value?.Values.All(v => v is not null && v.Length <= 500) == true;
    }

    private static bool ValidDimensions(SurveyDimensions? dimensions)
    {
        if (dimensions is null)
        {
            return true;
        }

        return Short(dimensions.DepartmentCode, 60) && Short(dimensions.ProductLineCode, 60) && Short(dimensions.BranchCode, 60);
    }
}
