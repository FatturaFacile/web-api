// <copyright file="CrmScoringRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>A demographic or behavioral scoring rule.</summary>
public sealed class CrmScoringRuleDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string? Code { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string? Category { get; set; }

    /// <summary>Gets or sets the field compared.</summary>
    public string? Field { get; set; }

    /// <summary>Gets or sets the event counted.</summary>
    public string? EventType { get; set; }

    /// <summary>Gets or sets the comparison.</summary>
    public string? Operator { get; set; }

    /// <summary>Gets or sets the expected value.</summary>
    public JsonElement? Value { get; set; }

    /// <summary>Gets or sets the points.</summary>
    public int Points { get; set; }

    /// <summary>Gets or sets the most times the rule counts.</summary>
    public int? MaxApplications { get; set; }

    /// <summary>Gets or sets the days after which behaviour stops counting.</summary>
    public int? DecayDays { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule applies.</summary>
    public bool IsActive { get; set; }

    /// <summary>Builds the answer of a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The answer.</returns>
    public static CrmScoringRuleDto From(CrmLeadScoringRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new CrmScoringRuleDto
        {
            Id = rule.Id,
            Code = rule.Code,
            Name = rule.Name,
            Category = rule.Category,
            Field = rule.Field,
            EventType = rule.EventType,
            Operator = rule.Operator,
            Value = string.IsNullOrEmpty(rule.Value) ? null : JsonSerializer.Deserialize<JsonElement>(rule.Value),
            Points = rule.Points,
            MaxApplications = rule.MaxApplications,
            DecayDays = rule.DecayDays,
            IsActive = rule.IsActive,
        };
    }
}
