// <copyright file="RecurringContractLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// One billed line of a recurring contract (table "recurring_contract_lines").
/// </summary>
/// <param name="recurringContractId">The contract.</param>
/// <param name="description">The description.</param>
/// <param name="quantity">The quantity.</param>
/// <param name="unitPrice">The unit price.</param>
public sealed class RecurringContractLine(Guid recurringContractId, string description, decimal quantity, decimal unitPrice) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest description.</summary>
    public const int DescriptionMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contract.</summary>
    public Guid RecurringContractId { get; } = recurringContractId;

    /// <summary>Gets the product the line sells.</summary>
    public Guid? ProductId { get; private set; }

    /// <summary>Gets the position of the line.</summary>
    public int SortOrder { get; private set; }

    /// <summary>Gets the description.</summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; private set; } = unitPrice;

    /// <summary>Gets the discount in percent.</summary>
    public decimal DiscountPercent { get; private set; }

    /// <summary>Gets the VAT code.</summary>
    public Guid? VatRateId { get; private set; }

    /// <summary>Gets the VAT rate in percent.</summary>
    public decimal TaxRate { get; private set; }

    /// <summary>Gets how a partial period is prorated, see <see cref="ProrationModes"/>.</summary>
    public string ProrationMode { get; private set; } = ProrationModes.None;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the unit price (an indexation changes it).</summary>
    /// <param name="newUnitPrice">The new unit price.</param>
    public void Reprice(decimal newUnitPrice) => UnitPrice = newUnitPrice;

    /// <summary>Sets the optional parts of the line.</summary>
    /// <param name="productId">The product, or null.</param>
    /// <param name="sortOrder">The position.</param>
    /// <param name="discountPercent">The discount in percent.</param>
    /// <param name="vatRateId">The VAT code, or null.</param>
    /// <param name="taxRate">The VAT rate in percent.</param>
    /// <param name="prorationMode">The proration mode.</param>
    public void Configure(Guid? productId, int sortOrder, decimal discountPercent, Guid? vatRateId, decimal taxRate, string prorationMode)
    {
        ProductId = productId;
        SortOrder = sortOrder;
        DiscountPercent = discountPercent;
        VatRateId = vatRateId;
        TaxRate = taxRate;
        ProrationMode = CatalogText.Required(prorationMode, 32, nameof(prorationMode));
    }
}
