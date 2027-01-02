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

    private static bool KnownAndDistinct(IReadOnlyList<string>? channels) =>
        channels is null
        || (channels.All(c => SurveyVocabulary.Channels.Contains(c, StringComparer.Ordinal)) && channels.Distinct(StringComparer.Ordinal).Count() == channels.Count);

    private static bool Short(List<string>? values, int maximum) => values is null || values.TrueForAll(v => v is not null && v.Length <= maximum);

    private static bool Short(string? value, int maximum) => value is null || value.Length <= maximum;

    private static bool ValidFilters(SurveyTriggerFilters? filters) =>
        filters is null
        || (Short(filters.DepartmentCode, 60) && Short(filters.BranchCode, 60) && Short(filters.ProductLineCode, 60) && Short(filters.CustomerTier, 30)
            && filters.MinAmount is null or >= 0m);

    private static bool ValidMessages(Dictionary<string, SurveyMessageText>? messages) =>
        messages is null
        || messages.Values.All(m => m is not null && !string.IsNullOrWhiteSpace(m.Subject) && m.Subject.Length <= 200
            && !string.IsNullOrWhiteSpace(m.Body) && m.Body.Length <= 4000 && Short(m.OneClickLabel, 200));

    private static bool ValidFollowUps(Dictionary<string, Dictionary<string, string>>? config) =>
        config is null
        || config.All(band => band.Key is "low" or "mid" or "high" && band.Value is not null && band.Value.Values.All(v => v is not null && v.Length <= 500));

    private static bool ValidDimensions(SurveyDimensions? dimensions) =>
        dimensions is null
        || (Short(dimensions.DepartmentCode, 60) && Short(dimensions.ProductLineCode, 60) && Short(dimensions.BranchCode, 60));
}
