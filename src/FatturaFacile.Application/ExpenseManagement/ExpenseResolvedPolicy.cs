// <copyright file="ExpenseResolvedPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The expense policy that applies to a jurisdiction with its rules.</summary>
/// <param name="Policy">The policy.</param>
/// <param name="Rules">The rules.</param>
public sealed record ExpenseResolvedPolicy(ExpensePolicy Policy, IReadOnlyList<ExpensePolicyRule> Rules);
