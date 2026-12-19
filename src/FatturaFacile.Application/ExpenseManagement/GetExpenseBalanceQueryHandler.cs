// <copyright file="GetExpenseBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="GetExpenseBalanceQuery"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="perDiems">The per-diem allowances.</param>
/// <param name="trips">The business trips.</param>
/// <param name="actors">The actors.</param>
/// <param name="tenantContext">The company defaults.</param>
/// <param name="clock">The clock.</param>
public sealed class GetExpenseBalanceQueryHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpensePerDiem> perDiems,
    IRepository<TravelTrip> trips,
    ExpenseActors actors,
    ExpenseTenantContext tenantContext,
    TimeProvider clock)
    : IRequestHandler<GetExpenseBalanceQuery, ExpenseBalanceDto>
{
    /// <inheritdoc/>
    public Task<ExpenseBalanceDto> Handle(GetExpenseBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseBalanceDto> HandleCoreAsync(GetExpenseBalanceQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var userId = request.EmployeeId is { } asked && await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false) ? asked : actors.RequireUserId();
        var currency = await tenantContext.BaseCurrencyAsync(cancellationToken).ConfigureAwait(false);
        string[] open = [.. ExpenseReportStatuses.Open];
        string[] unpaid = [.. ExpenseReportStatuses.Unpaid];
        var mine = await reports.ListAsync(r => r.UserId == userId, cancellationToken).ConfigureAwait(false);
        var openReports = mine.Where(r => open.Contains(r.Status, StringComparer.Ordinal)).ToList();
        var unpaidReports = mine.Where(r => unpaid.Contains(r.Status, StringComparer.Ordinal)).ToList();

        var year = clock.GetUtcNow().Year;
        var yearIds = mine
            .Where(r => !string.Equals(r.Status, ExpenseReportStatuses.Cancelled, StringComparison.Ordinal) && r.PeriodStart.Year == year)
            .Select(r => r.Id)
            .ToList();
        var allowances = yearIds.Count == 0
            ? []
            : await perDiems.ListAsync(p => yearIds.Contains(p.ExpenseReportId), cancellationToken).ConfigureAwait(false);
        var advances = await trips.ListAsync(t => t.UserId == userId && t.AdvancePaidAt != null && t.ReconciledAt == null, cancellationToken).ConfigureAwait(false);

        return new ExpenseBalanceDto(
            openReports.Count,
            openReports.Sum(r => r.TotalAmount),
            unpaidReports.Sum(r => r.ApprovedAmount),
            advances.Sum(t => t.AdvanceAmount),
            allowances.Sum(p => p.TaxableExcessAmount),
            currency);
    }
}
