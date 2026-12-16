// <copyright file="ShipmentParcelItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A product packed in a parcel.
/// </summary>
public sealed class ShipmentParcelItem : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShipmentParcelItem"/> class.
    /// </summary>
    /// <param name="shipmentParcelId">The parcel.</param>
    /// <param name="productId">The product.</param>
    /// <param name="quantity">The quantity.</param>
    public ShipmentParcelItem(Guid shipmentParcelId, Guid? productId, decimal quantity)
    {
        ShipmentParcelId = shipmentParcelId;
        ProductId = productId;
        Quantity = quantity;
    }

    private ShipmentParcelItem()
    {
    }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the parcel.</summary>
    public Guid ShipmentParcelId { get; }

    /// <summary>Gets the sales order line the units serve.</summary>
    public Guid? SalesOrderItemId { get; private set; }

    /// <summary>Gets the lot of the units.</summary>
    public Guid? LotId { get; private set; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records the lot the units come from.</summary>
    /// <param name="lotId">The lot.</param>
    public void FromLot(Guid? lotId) => LotId = lotId;

    /// <summary>Links the units to the sales order line they serve.</summary>
    /// <param name="salesOrderItemId">The sales order line.</param>
    public void Serve(Guid? salesOrderItemId) => SalesOrderItemId = salesOrderItemId;
}
