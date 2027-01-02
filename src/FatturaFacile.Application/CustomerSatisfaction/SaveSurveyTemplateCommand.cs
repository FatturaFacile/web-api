// <copyright file="SaveSurveyTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CustomerSatisfaction;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Creates a survey rule, or changes the named fields of one.
/// </summary>
public sealed record SaveSurveyTemplateCommand : IRequest<SurveyTemplateDto>
{
    /// <summary>Gets the rule to change; null to create.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Optional<string?> SurveyType { get; init; }

    /// <summary>Gets the event.</summary>
    public Optional<string?> TriggerEvent { get; init; }

    /// <summary>Gets the conditions.</summary>
    public Optional<SurveyTriggerFilters?> TriggerFilters { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets the channels.</summary>
    public Optional<IReadOnlyList<string>?> Channels { get; init; }

    /// <summary>Gets the delay.</summary>
    public Optional<int?> DelayHours { get; init; }

    /// <summary>Gets the cooldown.</summary>
    public Optional<int?> CooldownDays { get; init; }

    /// <summary>Gets the detractor score.</summary>
    public Optional<int?> DetractorThreshold { get; init; }

    /// <summary>Gets the callback time.</summary>
    public Optional<int?> SlaHours { get; init; }

    /// <summary>Gets whether voice notes are accepted.</summary>
    public Optional<bool?> AllowVoiceComment { get; init; }

    /// <summary>Gets the texts by locale.</summary>
    public Optional<Dictionary<string, SurveyMessageText>?> Messages { get; init; }

    /// <summary>Gets the follow-up questions.</summary>
    public Optional<Dictionary<string, Dictionary<string, string>>?> FollowUpConfig { get; init; }

    /// <summary>Gets the default dimensions.</summary>
    public Optional<SurveyDimensions?> Dimensions { get; init; }

    /// <summary>Gets whether the rule fires.</summary>
    public Optional<bool?> IsActive { get; init; }
}
