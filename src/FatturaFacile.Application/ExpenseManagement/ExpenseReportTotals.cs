// <copyright file="ExpenseReportTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Works out the totals of an expense report from its lines and allowances.</summary>
/// <param name="lines">The expense lines.</param>
/// <param name="perDiems">The per-diem allowances.</param>
public sealed class ExpenseReportTotals(IRepository<ExpenseLine> lines, IRepository<ExpensePerDiem> perDiems)
{
    /// <summary>Recalculates the totals of a report from the saved lines and allowances; the caller saves the report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecalculateAsync(ExpenseReport report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        return RecalculateCoreAsync(report, cancellationToken);
    }

    private async Task RecalculateCoreAsync(ExpenseReport report, CancellationToken cancellationToken)
    {
        var reportId = report.Id;
        var rows = await lines.ListAsync(l => l.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false);
        var allowances = await perDiems.ListAsync(p => p.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false);
        var total = 0m;
        var reimbursable = 0m;
        var taxable = 0m;
        foreach (var line in rows)
        {
            total += line.AmountInBaseCurrency;
            if (string.Equals(line.PaymentMethod, ExpensePaymentMethods.EmployeeOutOfPocket, StringComparison.Ordinal) && line.IsReimbursable)
            {
                reimbursable += line.AmountInBaseCurrency;
                if (line.IsTaxableBenefit)
                {
                    taxable += line.AmountInBaseCurrency;
                }
            }
        }

        foreach (var allowance in allowances)
        {
            total += allowance.GrossAllowanceAmount;
            reimbursable += allowance.GrossAllowanceAmount;
            taxable += allowance.TaxableExcessAmount;
        }

        report.TotalAmount = total;
        report.ReimbursableAmount = reimbursable;
        report.NonReimbursableAmount = total - reimbursable;
        report.TaxableAmount = taxable;
    }
}
