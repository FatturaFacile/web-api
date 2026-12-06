// <copyright file="SbcCommissionStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A agent commission statement of the sales bounded context (table "sbc_commission_statements").
/// </summary>
public sealed class SbcCommissionStatement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the statement number.
    /// </summary>
    public string StatementNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the agent name.
    /// </summary>
    public string AgentName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the agent jurisdiction.
    /// </summary>
    public string AgentJurisdiction { get; init; } = string.Empty;

    /// <summary>
    /// Gets the accrual basis.
    /// </summary>
    public string AccrualBasis { get; init; } = string.Empty;

    /// <summary>
    /// Gets the period label.
    /// </summary>
    public string PeriodLabel { get; init; } = string.Empty;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the commissionable base.
    /// </summary>
    public decimal CommissionableBase { get; init; }

    /// <summary>
    /// Gets the tier rules.
    /// </summary>
    public string? TierRules { get; init; }

    /// <summary>
    /// Gets the split override percentage.
    /// </summary>
    public decimal SplitOverridePct { get; init; }

    /// <summary>
    /// Gets the gross commission amount.
    /// </summary>
    public decimal GrossCommissionAmount { get; init; }

    /// <summary>
    /// Gets the enasarco company amount.
    /// </summary>
    public decimal EnasarcoCompanyAmount { get; init; }

    /// <summary>
    /// Gets the enasarco agent withholding.
    /// </summary>
    public decimal EnasarcoAgentWithholding { get; init; }

    /// <summary>
    /// Gets the FIRR accrual amount.
    /// </summary>
    public decimal FirrAccrualAmount { get; init; }

    /// <summary>
    /// Gets the net payable amount.
    /// </summary>
    public decimal NetPayableAmount { get; init; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
