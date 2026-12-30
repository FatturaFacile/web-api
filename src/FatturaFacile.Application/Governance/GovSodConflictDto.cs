// <copyright file="GovSodConflictDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A conflict a tested assignment would have.</summary>
/// <param name="RuleId">The rule.</param>
/// <param name="RuleCode">The code of the rule.</param>
/// <param name="RuleTitle">The title of the rule.</param>
/// <param name="Severity">The severity.</param>
/// <param name="DutyA">The held duty of group A.</param>
/// <param name="DutyB">The held duty of group B.</param>
/// <param name="Excepted">Whether an active exception covers the given member.</param>
public sealed record GovSodConflictDto(Guid RuleId, string RuleCode, string RuleTitle, string Severity, string DutyA, string DutyB, bool Excepted);
