// <copyright file="SpendDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>The outcome of a spend control.</summary>
/// <param name="Outcome">ok, warning, overridden or blocked.</param>
/// <param name="Availability">The figures of the scope.</param>
/// <param name="Requested">The amount asked.</param>
/// <param name="Shortfall">The part beyond the threshold.</param>
/// <param name="RuleId">The rule applied.</param>
/// <param name="Mode">The mode of the rule.</param>
/// <param name="OverrideId">The override that lifted the block.</param>
/// <param name="CheckId">The logged check.</param>
public sealed record SpendDecision(string Outcome, SpendAvailability Availability, decimal Requested, decimal Shortfall, Guid? RuleId, string? Mode, Guid? OverrideId, Guid? CheckId = null);
