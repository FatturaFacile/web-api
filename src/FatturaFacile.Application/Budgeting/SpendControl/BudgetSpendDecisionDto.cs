// <copyright file="BudgetSpendDecisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Would a spend pass the spend lock.</summary>
/// <param name="Outcome">ok, warning, overridden or blocked.</param>
/// <param name="Mode">The mode of the rule.</param>
/// <param name="RuleId">The rule applied.</param>
/// <param name="OverrideId">The override that lifted the block.</param>
/// <param name="CheckId">The logged check.</param>
/// <param name="Requested">The amount asked.</param>
/// <param name="Shortfall">The part beyond the threshold.</param>
/// <param name="Availability">The figures of the scope.</param>
public sealed record BudgetSpendDecisionDto(string Outcome, string? Mode, Guid? RuleId, Guid? OverrideId, Guid? CheckId, string Requested, string Shortfall, BudgetAvailabilityDto Availability);
