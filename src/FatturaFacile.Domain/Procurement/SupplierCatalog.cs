// <copyright file="SupplierCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// An item of the catalogue of a supplier (table "supplier_catalogs"): the supplier part number, the internal SKU that links it
/// to the stock item, the lead time and the minimum order quantity. The prices live in <see cref="SupplierPriceList"/>.
/// </summary>
public sealed class SupplierCatalog : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the supplier part number and of the internal SKU.
    /// </summary>
    public const int CodeMaxLength = 100;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>
    /// The maximum length of the unit of measure.
    /// </summary>
    public const int UomMaxLength = 20;

    /// <summary>
    /// The longest lead time in days.
    /// </summary>
    public const int MaxLeadTimeDays = 3650;

    /// <summary>
    /// The unit of measure of an entry registered without one.
    /// </summary>
    public const string DefaultUom = "PCE";

    /// <summary>
    /// The lead time in days of an entry registered without one.
    /// </summary>
    public const int DefaultLeadTimeDays = 7;

    /// <summary>
    /// The number of decimals of a quantity.
    /// </summary>
    public const int QuantityScale = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierCatalog"/> class.
    /// </summary>
    /// <param name="supplierId">The supplier the entry belongs to.</param>
    /// <param name="supplierPartNumber">The part number of the supplier, unique per supplier.</param>
    /// <param name="name">The name of the item.</param>
    public SupplierCatalog(Guid supplierId, string supplierPartNumber, string name)
    {
        if (supplierId == Guid.Empty)
        {
            throw new ArgumentException("The supplier is required.", nameof(supplierId));
        }

        SupplierId = supplierId;
        SupplierPartNumber = CatalogText.Required(supplierPartNumber, CodeMaxLength, nameof(supplierPartNumber));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the supplier the entry belongs to (it never changes).
    /// </summary>
    public Guid SupplierId { get; }

    /// <summary>
    /// Gets the part number of the supplier.
    /// </summary>
    public string SupplierPartNumber { get; private set; }

    /// <summary>
    /// Gets the internal SKU that links the entry to the stock item.
    /// </summary>
    public string? InternalSku { get; private set; }

    /// <summary>
    /// Gets the name of the item.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string Uom { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the lead time in days.
    /// </summary>
    public int LeadTimeDays { get; private set; } = DefaultLeadTimeDays;

    /// <summary>
    /// Gets the minimum order quantity.
    /// </summary>
    public decimal MinimumOrderQuantity { get; private set; } = 1m;

    /// <summary>
    /// Gets a value indicating whether the entry can be ordered.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the item category (reserved: the column exists in Laravel but no endpoint writes it).
    /// </summary>
    public string? ItemCategory { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the part number of the supplier.
    /// </summary>
    /// <param name="supplierPartNumber">The part number.</param>
    public void SetPartNumber(string supplierPartNumber) =>
        SupplierPartNumber = CatalogText.Required(supplierPartNumber, CodeMaxLength, nameof(supplierPartNumber));

    /// <summary>
    /// Sets the name of the item.
    /// </summary>
    /// <param name="name">The name.</param>
    public void SetName(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Sets the internal SKU.
    /// </summary>
    /// <param name="internalSku">The SKU, or <see langword="null"/> to unlink the stock item.</param>
    public void SetInternalSku(string? internalSku) =>
        InternalSku = CatalogText.Optional(internalSku, CodeMaxLength, nameof(internalSku));

    /// <summary>
    /// Sets the description.
    /// </summary>
    /// <param name="description">The description, or <see langword="null"/>.</param>
    public void SetDescription(string? description) =>
        Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Sets the unit of measure.
    /// </summary>
    /// <param name="uom">The unit of measure.</param>
    public void SetUom(string uom) => Uom = CatalogText.Required(uom, UomMaxLength, nameof(uom));

    /// <summary>
    /// Sets the lead time.
    /// </summary>
    /// <param name="days">The lead time in days (0 to 3650).</param>
    /// <exception cref="ArgumentOutOfRangeException">The lead time is out of range.</exception>
    public void SetLeadTimeDays(int days)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(days);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(days, MaxLeadTimeDays);
        LeadTimeDays = days;
    }

    /// <summary>
    /// Sets the minimum order quantity.
    /// </summary>
    /// <param name="quantity">The quantity (greater than zero).</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is not positive.</exception>
    public void SetMinimumOrderQuantity(decimal quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(quantity, 0m);
        MinimumOrderQuantity = decimal.Round(quantity, QuantityScale, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Activates or deactivates the entry.
    /// </summary>
    /// <param name="active">Whether the entry can be ordered.</param>
    public void SetActive(bool active) => IsActive = active;
}
