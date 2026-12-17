// <copyright file="SubcontractLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>A component of a subcontract order.</summary>
public sealed record SubcontractLineDto
{
    /// <summary>Gets the line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the production order line.</summary>
    public Guid ProductionOrderLineId { get; init; }

    /// <summary>Gets the component item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the quantity sent.</summary>
    public decimal QuantitySent { get; init; }

    /// <summary>Gets the quantity consumed.</summary>
    public decimal QuantityConsumed { get; init; }

    /// <summary>Gets the quantity returned.</summary>
    public decimal QuantityReturned { get; init; }
}
