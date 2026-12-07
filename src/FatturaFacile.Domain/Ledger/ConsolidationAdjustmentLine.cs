// <copyright file="ConsolidationAdjustmentLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A line of a consolidation adjustment (Laravel "ConsolidationAdjustmentLine", table "gl_consolidation_adjustment_lines"): a debit or
/// a credit on an account of the group chart, in the group currency.
/// </summary>
/// <param name="runId">The run.</param>
/// <param name="adjustmentId">The adjustment.</param>
/// <param name="lineNumber">The number of the line in the adjustment, from 1.</param>
/// <param name="entityTenantId">The member the line is about, if any.</param>
/// <param name="accountCode">The account code.</param>
/// <param name="accountName">The account name.</param>
/// <param name="accountType">The account type.</param>
/// <param name="debit">The debit, not negative.</param>
/// <param name="credit">The credit, not negative.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the Laravel table are the constructor arguments of the entity.")]
public sealed class ConsolidationAdjustmentLine(
    Guid runId,
    Guid adjustmentId,
    int lineNumber,
    Guid? entityTenantId,
    string accountCode,
    string accountName,
    string accountType,
    decimal debit,
    decimal credit) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the run.
    /// </summary>
    public Guid RunId { get; } = runId;

    /// <summary>
    /// Gets the adjustment.
    /// </summary>
    public Guid AdjustmentId { get; } = adjustmentId;

    /// <summary>
    /// Gets the number of the line.
    /// </summary>
    public int LineNumber { get; } = lineNumber;

    /// <summary>
    /// Gets the member the line is about, if any.
    /// </summary>
    public Guid? EntityTenantId { get; } = entityTenantId;

    /// <summary>
    /// Gets the account code.
    /// </summary>
    public string AccountCode { get; } = accountCode;

    /// <summary>
    /// Gets the account name.
    /// </summary>
    public string AccountName { get; } = accountName;

    /// <summary>
    /// Gets the account type.
    /// </summary>
    public string AccountType { get; } = accountType;

    /// <summary>
    /// Gets the debit.
    /// </summary>
    public decimal Debit { get; } = debit >= 0
        ? debit
        : throw new ArgumentOutOfRangeException(nameof(debit), debit, "The debit cannot be negative.");

    /// <summary>
    /// Gets the credit.
    /// </summary>
    public decimal Credit { get; } = credit >= 0
        ? credit
        : throw new ArgumentOutOfRangeException(nameof(credit), credit, "The credit cannot be negative.");

    /// <summary>
    /// Gets the debit less the credit.
    /// </summary>
    public decimal Net => Debit - Credit;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
