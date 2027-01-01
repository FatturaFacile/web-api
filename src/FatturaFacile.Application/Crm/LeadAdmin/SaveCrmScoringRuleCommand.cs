// <copyright file="SaveCrmScoringRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Creates or changes a demographic or behavioral rule.</summary>
public sealed record SaveCrmScoringRuleCommand : ICommand<CrmScoringRuleDto>
{
    /// <summary>Gets the rule, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the category.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the field compared.</summary>
    public Optional<string?> Field { get; init; }

    /// <summary>Gets the event counted.</summary>
    public Optional<string?> EventType { get; init; }

    /// <summary>Gets the comparison.</summary>
    public Optional<string?> Operator { get; init; }

    /// <summary>Gets the expected value.</summary>
    public Optional<JsonElement?> Value { get; init; }

    /// <summary>Gets the points.</summary>
    public int? Points { get; init; }

    /// <summary>Gets the most times the rule counts.</summary>
    public Optional<int?> MaxApplications { get; init; }

    /// <summary>Gets the days after which behaviour stops counting.</summary>
    public Optional<int?> DecayDays { get; init; }

    /// <summary>Gets a value indicating whether the rule applies.</summary>
    public bool? IsActive { get; init; }
}
