// <copyright file="ContractIndexationLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// One applied price indexation of a recurring contract (table "contract_indexation_logs"). The endpoint that applies an
/// indexation writes these rows; the contract views read them.
/// </summary>
/// <param name="recurringContractId">The contract.</param>
/// <param name="clauseId">The clause that was applied.</param>
public sealed class ContractIndexationLog(Guid recurringContractId, Guid clauseId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contract.</summary>
    public Guid RecurringContractId { get; } = recurringContractId;

    /// <summary>Gets the clause.</summary>
    public Guid ClauseId { get; } = clauseId;

    /// <summary>Gets the month the old index value belongs to.</summary>
    public string PeriodFrom { get; init; } = string.Empty;

    /// <summary>Gets the month the new index value belongs to.</summary>
    public string PeriodTo { get; init; } = string.Empty;

    /// <summary>Gets the old index value.</summary>
    public decimal OldIndexValue { get; init; }

    /// <summary>Gets the new index value.</summary>
    public decimal NewIndexValue { get; init; }

    /// <summary>Gets the change of the index in percent.</summary>
    public decimal RawDeltaPercent { get; init; }

    /// <summary>Gets the change applied to the prices in percent.</summary>
    public decimal AppliedDeltaPercent { get; init; }

    /// <summary>Gets the recurring total before the change.</summary>
    public decimal OldRecurringTotal { get; init; }

    /// <summary>Gets the recurring total after the change.</summary>
    public decimal NewRecurringTotal { get; init; }

    /// <summary>Gets when the indexation was applied.</summary>
    public DateTime AppliedAt { get; init; }

    /// <summary>Gets the user who applied it.</summary>
    public Guid? AppliedByUserId { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
