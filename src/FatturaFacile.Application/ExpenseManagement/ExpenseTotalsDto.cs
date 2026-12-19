// <copyright file="ExpenseTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The totals of a report after a line or an allowance changed.</summary>
/// <param name="TotalAmount">The total of the lines and the allowances.</param>
/// <param name="ReimbursableAmount">The part that is reimbursable.</param>
/// <param name="NonReimbursableAmount">The part that is not reimbursable.</param>
/// <param name="TaxableAmount">The taxable part.</param>
public sealed record ExpenseTotalsDto(decimal TotalAmount, decimal ReimbursableAmount, decimal NonReimbursableAmount, decimal TaxableAmount)
{
    /// <summary>Reads the totals of a report.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The totals.</returns>
    public static ExpenseTotalsDto Of(ExpenseReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return new(report.TotalAmount, report.ReimbursableAmount, report.NonReimbursableAmount, report.TaxableAmount);
    }
}
