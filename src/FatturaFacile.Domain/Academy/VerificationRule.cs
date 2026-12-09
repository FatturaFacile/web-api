// <copyright file="VerificationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// The completion rule of a mission (Laravel "VerificationRuleSpec"): the awaited ERP domain event and a predicate on its
/// payload. The predicate is data, never code.
/// </summary>
/// <param name="TargetEvent">The name of the awaited event.</param>
/// <param name="Predicate">The predicate; empty matches every event of the type.</param>
/// <param name="SandboxOnly">Whether the mission can be started only in a sandbox tenant.</param>
public sealed record VerificationRule(string TargetEvent, string Predicate = "", bool SandboxOnly = true);
