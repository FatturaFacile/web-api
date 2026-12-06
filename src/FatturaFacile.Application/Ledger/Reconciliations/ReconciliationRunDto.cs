// <copyright file="ReconciliationRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// A reconciliation run as the API returns it (Laravel "ReconciliationRunResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="ReconciliationType">The kind of reconciliation.</param>
/// <param name="PeriodId">The fiscal period the run was asked for.</param>
/// <param name="AccountId">The control account.</param>
/// <param name="Status">The status: balanced or discrepancy.</param>
/// <param name="GlBalance">The balance of the ledger.</param>
/// <param name="SubledgerBalance">The balance of the subledger.</param>
/// <param name="VarianceAmount">The variance.</param>
/// <param name="ReconciledAt">The instant of the run.</param>
/// <param name="Notes">The notes.</param>
public sealed record ReconciliationRunDto(
    Guid Id,
    Guid? TenantId,
    string ReconciliationType,
    Guid? PeriodId,
    Guid AccountId,
    string Status,
    decimal GlBalance,
    decimal SubledgerBalance,
    decimal VarianceAmount,
    string? ReconciledAt,
    string? Notes)
{
    /// <summary>
    /// Builds the DTO of a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <returns>The DTO.</returns>
    public static ReconciliationRunDto From(ReconciliationRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new ReconciliationRunDto(
            run.Id,
            run.TenantId,
            run.ReconciliationType,
            run.PeriodId,
            run.AccountId,
            run.Status,
            run.GlBalance,
            run.SubledgerBalance,
            run.VarianceAmount,
            LedgerDateFormat.Instant(run.ReconciledAt),
            run.Notes);
    }
}
