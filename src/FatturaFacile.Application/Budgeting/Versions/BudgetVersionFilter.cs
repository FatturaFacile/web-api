// <copyright file="BudgetVersionFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>The filters of the list of versions, as sent in the query string.</summary>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="Status">The status.</param>
/// <param name="VersionType">The kind of version.</param>
public sealed record BudgetVersionFilter(string? FiscalYear, string? Status, string? VersionType);
