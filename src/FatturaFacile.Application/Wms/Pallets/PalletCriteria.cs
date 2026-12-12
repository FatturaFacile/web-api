// <copyright file="PalletCriteria.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Which parcels to consolidate and how.
/// </summary>
public sealed record PalletCriteria
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the sales orders to limit to.</summary>
    public Optional<IReadOnlyList<string>?> SalesOrderIds { get; init; }

    /// <summary>Gets the destinations to limit to.</summary>
    public Optional<IReadOnlyList<string>?> DestinationKeys { get; init; }

    /// <summary>Gets the carrier to limit to.</summary>
    public Optional<string?> Carrier { get; init; }

    /// <summary>Gets the grouping, "postal_code" (default) or "address".</summary>
    public Optional<string?> GroupBy { get; init; }

    /// <summary>Gets the pallet type.</summary>
    public Optional<string?> ContainerType { get; init; }

    /// <summary>Gets the heaviest loaded pallet.</summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>Gets the highest stack.</summary>
    public Optional<decimal?> MaxHeightCm { get; init; }
}
