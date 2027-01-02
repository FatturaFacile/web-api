// <copyright file="SurveyTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// A survey campaign and its trigger rule: instrument, ERP event, channels, delay, cooldown, detractor threshold and texts.
/// </summary>
public sealed class SurveyTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 60;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 160;

    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the instrument.</summary>
    public string SurveyType { get; set; } = SurveyVocabulary.Nps;

    /// <summary>Gets or sets the ERP event.</summary>
    public string TriggerEvent { get; set; } = SurveyVocabulary.TicketClosed;

    /// <summary>Gets or sets the conditions of the rule.</summary>
    public SurveyTriggerFilters TriggerFilters { get; set; } = new();

    /// <summary>Gets or sets the order of the rules of one event; the lowest matching one fires.</summary>
    public int Priority { get; set; } = 100;

    /// <summary>Gets or sets the channels in order of preference.</summary>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Mapped by a JSON converter.")]
    public List<string> Channels { get; set; } = [];

    /// <summary>Gets or sets the hours between the event and the invitation.</summary>
    public int DelayHours { get; set; }

    /// <summary>Gets or sets the days a customer is left alone after a survey.</summary>
    public int CooldownDays { get; set; } = 60;

    /// <summary>Gets or sets the detractor score; null uses the one of the instrument.</summary>
    public int? DetractorThreshold { get; set; }

    /// <summary>Gets or sets the hours to call a detractor back.</summary>
    public int SlaHours { get; set; } = 24;

    /// <summary>Gets or sets a value indicating whether the customer can record a voice note.</summary>
    public bool AllowVoiceComment { get; set; }

    /// <summary>Gets or sets the invitation texts by locale.</summary>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Mapped by a JSON converter.")]
    public Dictionary<string, SurveyMessageText> Messages { get; set; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets or sets the follow-up questions by score band ("low", "mid", "high") and locale.</summary>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Mapped by a JSON converter.")]
    public Dictionary<string, Dictionary<string, string>> FollowUpConfig { get; set; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets or sets the default dimensions.</summary>
    public SurveyDimensions Dimensions { get; set; } = new();

    /// <summary>Gets or sets a value indicating whether the rule fires.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets the detractor score in force.</summary>
    public int EffectiveDetractorThreshold => DetractorThreshold ?? SurveyScale.For(SurveyType).DetractorThreshold;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
