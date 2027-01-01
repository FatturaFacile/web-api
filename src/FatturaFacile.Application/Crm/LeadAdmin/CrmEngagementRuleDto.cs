// <copyright file="CrmEngagementRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>A field or activity scoring rule.</summary>
public sealed class CrmEngagementRuleDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets "field" or "activity".</summary>
    public string? RuleType { get; set; }

    /// <summary>Gets or sets the field compared.</summary>
    public string? Field { get; set; }

    /// <summary>Gets or sets the comparison.</summary>
    public string? Operator { get; set; }

    /// <summary>Gets or sets the expected value.</summary>
    public string? Value { get; set; }

    /// <summary>Gets or sets the activity type counted.</summary>
    public string? ActivityType { get; set; }

    /// <summary>Gets or sets the activity state counted.</summary>
    public string? ActivityStatus { get; set; }

    /// <summary>Gets or sets the points.</summary>
    public int Points { get; set; }

    /// <summary>Gets or sets the most points of the rule.</summary>
    public int? MaxPoints { get; set; }

    /// <summary>Gets or sets the order.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule applies.</summary>
    public bool IsActive { get; set; }

    /// <summary>Builds the answer of a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The answer.</returns>
    public static CrmEngagementRuleDto From(CrmLeadScoringRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new CrmEngagementRuleDto
        {
            Id = rule.Id,
            Name = rule.Name,
            RuleType = rule.RuleType,
            Field = rule.Field,
            Operator = rule.Operator,
            Value = string.IsNullOrEmpty(rule.Value) ? null : JsonSerializer.Deserialize<string>(rule.Value),
            ActivityType = rule.ActivityType,
            ActivityStatus = rule.ActivityStatus,
            Points = rule.Points,
            MaxPoints = rule.MaxPoints,
            Sequence = rule.Sequence,
            IsActive = rule.IsActive,
        };
    }
}
