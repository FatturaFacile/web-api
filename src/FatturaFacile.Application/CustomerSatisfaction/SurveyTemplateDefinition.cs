// <copyright file="SurveyTemplateDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// A stock survey rule.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="SurveyType">The instrument.</param>
/// <param name="TriggerEvent">The event.</param>
/// <param name="Channels">The channels.</param>
/// <param name="DelayHours">The delay.</param>
/// <param name="AllowVoiceComment">Whether voice notes are accepted.</param>
public sealed record SurveyTemplateDefinition(
    string Code,
    string SurveyType,
    string TriggerEvent,
    IReadOnlyList<string> Channels,
    int DelayHours,
    bool AllowVoiceComment);
