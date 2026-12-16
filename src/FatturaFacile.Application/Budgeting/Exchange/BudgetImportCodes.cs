// <copyright file="BudgetImportCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>The ids of the codes a file may use.</summary>
/// <param name="Accounts">The accounts.</param>
/// <param name="CostCenters">The cost centers.</param>
/// <param name="Projects">The projects.</param>
public sealed record BudgetImportCodes(
    IReadOnlyDictionary<string, Guid> Accounts,
    IReadOnlyDictionary<string, Guid> CostCenters,
    IReadOnlyDictionary<string, Guid> Projects);
