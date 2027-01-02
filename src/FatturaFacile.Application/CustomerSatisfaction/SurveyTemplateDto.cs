// <copyright file="SurveyTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// A survey rule.
/// </summary>
public sealed record SurveyTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public required string Code { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the instrument.</summary>
    public required string SurveyType { get; init; }

    /// <summary>Gets the scale.</summary>
    public required SurveyScaleDto Scale { get; init; }

    /// <summary>Gets the ERP event.</summary>
    public required string TriggerEvent { get; init; }

    /// <summary>Gets the conditions.</summary>
    public required SurveyTriggerFilters TriggerFilters { get; init; }

    /// <summary>Gets the order among the rules of the event.</summary>
    public required int Priority { get; init; }

    /// <summary>Gets the channels.</summary>
    public required IReadOnlyList<string> Channels { get; init; }

    /// <summary>Gets the delay.</summary>
    public required int DelayHours { get; init; }

    /// <summary>Gets the cooldown.</summary>
    public required int CooldownDays { get; init; }

    /// <summary>Gets the configured detractor score.</summary>
    public int? DetractorThreshold { get; init; }

    /// <summary>Gets the detractor score in force.</summary>
    public required int EffectiveDetractorThreshold { get; init; }

    /// <summary>Gets the callback time.</summary>
    public required int SlaHours { get; init; }

    /// <summary>Gets a value indicating whether voice notes are accepted.</summary>
    public required bool AllowVoiceComment { get; init; }

    /// <summary>Gets the texts by locale.</summary>
    public required IReadOnlyDictionary<string, SurveyMessageText> Messages { get; init; }

    /// <summary>Gets the follow-up questions.</summary>
    public required IReadOnlyDictionary<string, Dictionary<string, string>> FollowUpConfig { get; init; }

    /// <summary>Gets the default dimensions.</summary>
    public required SurveyDimensions Dimensions { get; init; }

    /// <summary>Gets a value indicating whether the rule fires.</summary>
    public required bool IsActive { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
