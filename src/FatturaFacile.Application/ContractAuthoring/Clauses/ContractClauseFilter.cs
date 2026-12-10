// <copyright file="ContractClauseFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// The filters of the clause library list.
/// </summary>
/// <param name="Status">The state to keep, or null.</param>
/// <param name="Category">The category to keep, or null.</param>
/// <param name="Search">The text to look for in the code and the title, or null.</param>
public sealed record ContractClauseFilter(string? Status, string? Category, string? Search);
