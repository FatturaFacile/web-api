// <copyright file="RtiCustodyBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>What a counterparty holds of one container type.</summary>
public sealed class RtiCustodyBalance : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the counterparty type.</summary>
    public string CounterpartyType { get; set; } = RtiVocabulary.Customer;

    /// <summary>Gets or sets the counterparty id.</summary>
    public Guid CounterpartyId { get; set; }

    /// <summary>Gets or sets the container type id.</summary>
    public Guid ContainerTypeId { get; set; }

    /// <summary>Gets or sets the quantity in custody.</summary>
    public decimal QuantityInCustody { get; set; }

    /// <summary>Gets or sets the serialized units count.</summary>
    public int SerializedUnitsCount { get; set; }

    /// <summary>Gets or sets the overdue quantity.</summary>
    public decimal OverdueQuantity { get; set; }

    /// <summary>Gets or sets the accrued unbilled demurrage.</summary>
    public decimal AccruedUnbilledDemurrage { get; set; }

    /// <summary>Gets or sets the last movement on.</summary>
    public DateOnly? LastMovementOn { get; set; }

    /// <summary>Gets or sets the last statement sent at.</summary>
    public DateTime? LastStatementSentAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
