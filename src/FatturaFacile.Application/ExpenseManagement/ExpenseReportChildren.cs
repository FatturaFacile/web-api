// <copyright file="ExpenseReportChildren.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Reads the allowances, payouts and mileage claims that hang from an expense report.</summary>
/// <param name="perDiems">The per-diem allowances.</param>
/// <param name="payouts">The payouts.</param>
/// <param name="mileage">The mileage claims.</param>
public sealed class ExpenseReportChildren(
    IRepository<ExpensePerDiem> perDiems,
    IRepository<ExpensePayout> payouts,
    IRepository<ExpenseMileageClaim> mileage)
{
    /// <summary>Lists the allowances of a report.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allowances.</returns>
    public Task<IReadOnlyList<ExpensePerDiem>> PerDiemsAsync(Guid reportId, CancellationToken cancellationToken) =>
        perDiems.ListAsync(p => p.ExpenseReportId == reportId, cancellationToken);

    /// <summary>Lists the payouts of a report.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payouts.</returns>
    public Task<IReadOnlyList<ExpensePayout>> PayoutsAsync(Guid reportId, CancellationToken cancellationToken) =>
        payouts.ListAsync(p => p.ExpenseReportId == reportId, cancellationToken);

    /// <summary>Lists the mileage claims of a report by the line they produced.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The claims by line.</returns>
    public async Task<IReadOnlyDictionary<Guid, ExpenseMileageClaim>> MileageByLineAsync(Guid reportId, CancellationToken cancellationToken) =>
        (await mileage.ListAsync(m => m.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.ExpenseLineId);

    /// <summary>Finds the mileage claim of a line.</summary>
    /// <param name="lineId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The claim, or null when the line is not a mileage line.</returns>
    public async Task<ExpenseMileageClaim?> MileageOfLineAsync(Guid lineId, CancellationToken cancellationToken) =>
        (await mileage.ListAsync(m => m.ExpenseLineId == lineId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
}
