// <copyright file="LedgerBudgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// A budget as the API returns it (Laravel "LedgerBudgetResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="Name">The name.</param>
/// <param name="Version">The version.</param>
/// <param name="Status">The status: draft or approved.</param>
/// <param name="Notes">The notes.</param>
/// <param name="ApprovedBy">The user who approved the budget.</param>
/// <param name="ApprovedAt">The instant of the approval.</param>
/// <param name="Lines">The lines, when they are loaded.</param>
public sealed record LedgerBudgetDto(
    Guid Id,
    Guid FiscalYearId,
    string Name,
    int Version,
    string Status,
    string? Notes,
    Guid? ApprovedBy,
    string? ApprovedAt,
    IReadOnlyList<LedgerBudgetLineDto>? Lines)
{
    /// <summary>
    /// Builds the DTO of a budget.
    /// </summary>
    /// <param name="budget">The budget.</param>
    /// <param name="lines">The lines, or <see langword="null"/> when they are not loaded.</param>
    /// <returns>The DTO.</returns>
    public static LedgerBudgetDto From(LedgerBudget budget, IReadOnlyList<LedgerBudgetLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(budget);
        return new LedgerBudgetDto(
            budget.Id,
            budget.FiscalYearId,
            budget.Name,
            budget.Version,
            budget.Status,
            budget.Notes,
            budget.ApprovedBy,
            LedgerDateFormat.Instant(budget.ApprovedAt),
            lines is null ? null : [.. lines.Select(LedgerBudgetLineDto.From)]);
    }
}
