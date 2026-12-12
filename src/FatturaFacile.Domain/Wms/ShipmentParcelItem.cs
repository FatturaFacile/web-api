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
}
