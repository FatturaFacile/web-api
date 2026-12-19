// <copyright file="ExpensePolicyRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A limit of an expense policy as returned to clients.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="CategoryCode">The category the rule applies to; null for every category.</param>
/// <param name="RuleType">The kind of limit.</param>
/// <param name="LimitAmount">The limit.</param>
/// <param name="Severity">The severity of a violation.</param>
public sealed record ExpensePolicyRuleDto(Guid Id, string? CategoryCode, string RuleType, decimal LimitAmount, string Severity);
