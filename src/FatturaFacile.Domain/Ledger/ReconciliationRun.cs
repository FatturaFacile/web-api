// <copyright file="ReconciliationRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A run of the reconciliation of a control account with what should explain it (Laravel "ReconciliationRun", table
/// "reconciliation_runs"): the balance of the ledger against the balance of the subledger, and the variance between them.
/// </summary>
/// <param name="reconciliationType">The kind of reconciliation (see <see cref="ReconciliationTypes"/>).</param>
/// <param name="periodId">The fiscal period the run was asked for.</param>
/// <param name="accountId">The control account.</param>
/// <param name="status">The status: balanced or discrepancy.</param>
/// <param name="glBalance">The balance of the ledger.</param>
/// <param name="subledgerBalance">The balance of the subledger.</param>
/// <param name="varianceAmount">The variance.</param>
/// <param name="reconciledAt">The instant of the run.</param>
/// <param name="notes">The notes.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of a reconciliation run, bound by name by the persistence mapping.")]
public sealed class ReconciliationRun(
    string reconciliationType,
    Guid? periodId,
    Guid accountId,
    string status,
    decimal glBalance,
    decimal subledgerBalance,
    decimal varianceAmount,
    DateTime reconciledAt,
    string? notes) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The number of decimals of the balances.
    /// </summary>
    public const int AmountDecimals = 4;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the kind of reconciliation.
    /// </summary>
    public string ReconciliationType { get; } = reconciliationType;

    /// <summary>
    /// Gets the fiscal period the run was asked for.
    /// </summary>
    public Guid? PeriodId { get; } = periodId;

    /// <summary>
    /// Gets the control account.
    /// </summary>
    public Guid AccountId { get; } = accountId;

    /// <summary>
    /// Gets the status: balanced or discrepancy.
    /// </summary>
    public string Status { get; } = status;

    /// <summary>
    /// Gets the balance of the ledger.
    /// </summary>
    public decimal GlBalance { get; } = glBalance;

    /// <summary>
    /// Gets the balance of the subledger.
    /// </summary>
    public decimal SubledgerBalance { get; } = subledgerBalance;

    /// <summary>
    /// Gets the variance between the two balances.
    /// </summary>
    public decimal VarianceAmount { get; } = varianceAmount;

    /// <summary>
    /// Gets the user who ran the reconciliation.
    /// </summary>
    public Guid? ReconciledBy { get; private set; }

    /// <summary>
    /// Gets the instant of the run.
    /// </summary>
    public DateTime ReconciledAt { get; } = reconciledAt;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; } = notes;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Records the user who ran the reconciliation.
    /// </summary>
    /// <param name="userId">The user.</param>
    public void RecordUser(Guid? userId) => ReconciledBy = userId;
}
