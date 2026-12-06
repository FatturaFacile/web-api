// <copyright file="RetentionRuleTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// A default retention rule of the template catalogue.
/// </summary>
/// <param name="ModuleCode">The module code.</param>
/// <param name="EntityClass">The stored entity the rule applies to.</param>
/// <param name="RetentionDays">The retention period, in days.</param>
/// <param name="ActionOnExpiry">What happens at expiry.</param>
/// <param name="IsStatutoryLocked">Whether law fixes the period and action.</param>
/// <param name="LegalBasisNote">The legal basis note.</param>
public sealed record RetentionRuleTemplate(string ModuleCode, string EntityClass, int RetentionDays, string ActionOnExpiry, bool IsStatutoryLocked, string? LegalBasisNote);
