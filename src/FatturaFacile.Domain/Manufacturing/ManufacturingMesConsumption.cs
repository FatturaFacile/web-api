// <copyright file="ManufacturingMesConsumption.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A component lot the operator consumed on a MES phase.</summary>
public sealed class ManufacturingMesConsumption : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the phase.</summary>
    public Guid PhaseId { get; set; }

    /// <summary>Gets or sets the component line of the order.</summary>
    public Guid ProductionOrderLineId { get; set; }

    /// <summary>Gets or sets the component.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the stock lot.</summary>
    public Guid? LotId { get; set; }

    /// <summary>Gets or sets the lot number as entered.</summary>
    public string? LotCode { get; set; }

    /// <summary>Gets or sets the quantity consumed.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the material issue posted.</summary>
    public Guid MaterialMovementId { get; set; }

    /// <summary>Gets or sets the operator.</summary>
    public Guid? OperatorId { get; set; }

    /// <summary>Gets or sets the instant of the consumption.</summary>
    public DateTime ConsumedAt { get; set; }

    /// <summary>Gets or sets the quantity already offset against a backflush.</summary>
    public decimal SettledQuantity { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
