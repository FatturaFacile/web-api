// <copyright file="SurveyLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The lookups of the module.
/// </summary>
public sealed record SurveyLookupsDto
{
    /// <summary>Gets the instruments.</summary>
    public IReadOnlyList<string> SurveyTypes { get; } = SurveyVocabulary.SurveyTypes;

    /// <summary>Gets the scales by instrument.</summary>
    public IReadOnlyDictionary<string, SurveyScale> Scales { get; } =
        SurveyVocabulary.SurveyTypes.ToDictionary(t => t, SurveyScale.For, StringComparer.Ordinal);

    /// <summary>Gets the events.</summary>
    public IReadOnlyList<string> TriggerEvents { get; } = SurveyVocabulary.TriggerEvents;

    /// <summary>Gets the channels.</summary>
    public IReadOnlyList<string> Channels { get; } = SurveyVocabulary.Channels;

    /// <summary>Gets the dispatch statuses.</summary>
    public IReadOnlyList<string> DispatchStatuses { get; } = SurveyVocabulary.DispatchStatuses;

    /// <summary>Gets the throttle reasons.</summary>
    public IReadOnlyList<string> ThrottleReasons { get; } = SurveyVocabulary.ThrottleReasons;

    /// <summary>Gets the bands.</summary>
    public IReadOnlyList<string> Bands { get; } = SurveyVocabulary.Bands;

    /// <summary>Gets the case statuses.</summary>
    public IReadOnlyList<string> RecoveryStatuses { get; } = SurveyVocabulary.RecoveryStatuses;

    /// <summary>Gets the case priorities.</summary>
    public IReadOnlyList<string> RecoveryPriorities { get; } = SurveyVocabulary.RecoveryPriorities;

    /// <summary>Gets the analytics dimensions.</summary>
    public IReadOnlyList<string> GroupBy { get; } = SurveyVocabulary.GroupBy;

    /// <summary>Gets the ways an answer arrives.</summary>
    public IReadOnlyList<string> SubmittedVia { get; } = SurveyVocabulary.SubmittedVia;

    /// <summary>Gets the locales.</summary>
    public IReadOnlyList<string> Locales { get; } = SurveyLocales.Supported;

    /// <summary>Gets the root causes.</summary>
    public IReadOnlyList<string> RootCauses { get; } = SurveyVocabulary.RootCauses;

    /// <summary>Gets the members.</summary>
    public required IReadOnlyList<SurveyMemberDto> Members { get; init; }
}
