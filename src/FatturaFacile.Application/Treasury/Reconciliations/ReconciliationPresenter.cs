// <copyright file="ReconciliationPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Turns the reconciliation records into what the API shows.
/// </summary>
public static class ReconciliationPresenter
{
    /// <summary>
    /// Presents a reconciliation.
    /// </summary>
    /// <param name="reconciliation">The reconciliation.</param>
    /// <returns>The reconciliation as the API shows it.</returns>
    public static BankReconciliationDto Present(BankReconciliation reconciliation)
    {
        ArgumentNullException.ThrowIfNull(reconciliation);
        return new BankReconciliationDto(
            reconciliation.Id,
            reconciliation.BankAccountId,
            reconciliation.ReconciliationNumber,
            reconciliation.PeriodStartDate,
            reconciliation.PeriodEndDate,
            reconciliation.BankStatementBalance,
            reconciliation.GlBookBalance,
            reconciliation.DifferenceAmount,
            reconciliation.Status,
            reconciliation.ApprovedBy,
            reconciliation.ApprovedAt,
            reconciliation.CreatedAt);
    }
}
