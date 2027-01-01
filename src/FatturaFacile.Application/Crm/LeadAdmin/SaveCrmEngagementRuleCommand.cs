// <copyright file="SaveCrmEngagementRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Creates or changes a field or activity rule.</summary>
public sealed record SaveCrmEngagementRuleCommand : ICommand<CrmEngagementRuleDto>
{
    /// <summary>Gets the rule, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets "field" or "activity".</summary>
    public string? RuleType { get; init; }

    /// <summary>Gets the field compared.</summary>
    public Optional<string?> Field { get; init; }

    /// <summary>Gets the comparison.</summary>
    public Optional<string?> Operator { get; init; }

    /// <summary>Gets the expected value.</summary>
    public Optional<string?> Value { get; init; }

    /// <summary>Gets the activity type counted.</summary>
    public Optional<string?> ActivityType { get; init; }

    /// <summary>Gets the activity state counted.</summary>
    public Optional<string?> ActivityStatus { get; init; }

    /// <summary>Gets the points.</summary>
    public int? Points { get; init; }

    /// <summary>Gets the most points of the rule.</summary>
    public Optional<int?> MaxPoints { get; init; }

    /// <summary>Gets the order.</summary>
    public int? Sequence { get; init; }

    /// <summary>Gets a value indicating whether the rule applies.</summary>
    public bool? IsActive { get; init; }
}
