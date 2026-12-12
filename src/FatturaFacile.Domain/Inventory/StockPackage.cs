// <copyright file="StockPackage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A package of a packing list (table "stock_packages"): a box, a carton or a pallet, which can hold cartons.
/// </summary>
/// <param name="stockPackingListId">The packing list.</param>
/// <param name="parentPackageId">The pallet that carries this package, if any.</param>
/// <param name="packageNumber">The package number.</param>
/// <param name="packageType">The type: box, carton or pallet.</param>
/// <param name="tareWeightKg">The empty weight in kilograms.</param>
public sealed class StockPackage(Guid stockPackingListId, Guid? parentPackageId, string packageNumber, string packageType, decimal tareWeightKg) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The type of a loose box.</summary>
    public const string Box = "box";

    /// <summary>The type of a carton.</summary>
    public const string Carton = "carton";

    /// <summary>The type of a pallet.</summary>
    public const string Pallet = "pallet";

    /// <summary>Gets the package types.</summary>
    public static IReadOnlyList<string> Types { get; } = [Box, Carton, Pallet];

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the packing list.</summary>
    public Guid StockPackingListId { get; } = stockPackingListId;

    /// <summary>Gets the pallet that carries the package, if any.</summary>
    public Guid? ParentPackageId { get; } = parentPackageId;

    /// <summary>Gets the package number.</summary>
    public string PackageNumber { get; } = packageNumber;

    /// <summary>Gets the type.</summary>
    public string PackageType { get; } = packageType;

    /// <summary>Gets the empty weight in kilograms.</summary>
    public decimal TareWeightKg { get; } = tareWeightKg;

    /// <summary>Gets the weight of the contents in kilograms.</summary>
    public decimal NetWeightKg { get; private set; }

    /// <summary>Gets the weight with the package in kilograms.</summary>
    public decimal GrossWeightKg { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the weight of the contents; the gross weight adds the tare.
    /// </summary>
    /// <param name="netWeightKg">The net weight.</param>
    public void SetNetWeight(decimal netWeightKg)
    {
        NetWeightKg = netWeightKg;
        GrossWeightKg = netWeightKg + TareWeightKg;
    }
}
