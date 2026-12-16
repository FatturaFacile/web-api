// <copyright file="ParcelItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The units of one order line in a parcel.
/// </summary>
public sealed record ParcelItemDto
{
    /// <summary>Gets the content line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the order line.</summary>
    public Guid? SalesOrderLineId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the units.</summary>
    public decimal Quantity { get; init; }
}
