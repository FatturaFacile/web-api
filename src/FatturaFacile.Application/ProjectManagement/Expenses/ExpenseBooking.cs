// <copyright file="ExpenseBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>
/// Books the lines of an approved report on their projects as approved expense costs, in the accounting currency of the
/// company, and releases the billable lines to the billing queue.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="costing">The project costing.</param>
/// <param name="items">The line repository.</param>
/// <param name="tenants">The company.</param>
/// <param name="tenantProvider">The current company.</param>
/// <param name="rates">The exchange rates.</param>
public sealed class ExpenseBooking(
    ProjectBook projects,
    ProjectCosting costing,
    IRepository<PrjExpenseItem> items,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IRepository<ExchangeRate> rates)
{
    /// <summary>Books every line of the report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task BookAsync(PrjExpenseReport report, IReadOnlyList<PrjExpenseItem> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(lines);
        return BookCoreAsync(report, lines, cancellationToken);
    }

    private static string Describe(PrjExpenseItem line)
    {
        var text = $"[{line.CategoryCode}] {line.Description}";
        return text.Length > 300 ? text[..300] : text;
    }

    private async Task BookCoreAsync(PrjExpenseReport report, IReadOnlyList<PrjExpenseItem> lines, CancellationToken cancellationToken)
    {
        var company = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var baseCurrency = company?.DefaultCurrency ?? report.Currency;
        foreach (var line in lines)
        {
            var project = await projects.RequireAsync(line.ProjectId, cancellationToken).ConfigureAwait(false);
            var inReport = CostFigures.Amount(line.Amount * line.ExchangeRate);
            var rate = await RateAsync(report.Currency, baseCurrency, line.ExpenseDate, cancellationToken).ConfigureAwait(false);
            var total = CostFigures.Amount(inReport * rate);
            var entry = await costing.RecordAsync(
                project,
                new CostBooking
                {
                    Category = "expense",
                    SourceType = PrjExpenseVocabulary.CostSource,
                    SourceId = line.Id,
                    Description = Describe(line),
                    Quantity = 1m,
                    UnitCost = total,
                    TotalCost = total,
                    IncurredDate = line.ExpenseDate,
                    IsBillable = line.IsBillable,
                },
                cancellationToken).ConfigureAwait(false);
            if (line.IsReimbursable)
            {
                await costing.PostReimbursementAsync(entry, cancellationToken).ConfigureAwait(false);
            }

            line.ProjectCostEntryId = entry.Id;
            line.BillingStatus = line.IsBillable ? PrjTimesheetVocabulary.ReadyToBill : line.BillingStatus;
            items.Update(line);
        }
    }

    private async Task<decimal> RateAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        if (string.Equals(from, to, StringComparison.Ordinal))
        {
            return 1m;
        }

        var direct = await LatestAsync(from, to, date, cancellationToken).ConfigureAwait(false);
        var inverse = direct is null ? await LatestAsync(to, from, date, cancellationToken).ConfigureAwait(false) : null;
        return direct ?? (inverse is { } opposite ? 1m / opposite : throw ExpenseErrors.FxRateMissing(from, date));
    }

    private async Task<decimal?> LatestAsync(string source, string target, DateOnly date, CancellationToken cancellationToken)
    {
        var found = await rates.ListAsync(r => r.Source == source && r.Target == target && r.Rate > 0m && r.EffectiveDate <= date, cancellationToken).ConfigureAwait(false);
        return found.Where(r => r.IsReferenceRate).OrderByDescending(r => r.EffectiveDate).Select(r => (decimal?)r.Rate).FirstOrDefault();
    }
}
