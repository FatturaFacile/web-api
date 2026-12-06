// <copyright file="QuoteItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A line of a <see cref="Quote"/> (table "quote_items"). The tenant is copied from the quote.
/// </summary>
/// <param name="quoteId">The owning quote.</param>
/// <param name="description">The line description.</param>
/// <param name="quantity">The quantity (greater than zero).</param>
/// <param name="unitPrice">The unit price before tax and discount (not negative).</param>
/// <param name="taxRate">The VAT rate percentage (0 to 100).</param>
public sealed class QuoteItem(Guid quoteId, string description, decimal quantity, decimal unitPrice, decimal taxRate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>
    /// The maximum length of the unit of measure.
    /// </summary>
    public const int UomMaxLength = 20;

    /// <summary>
    /// The unit of measure of a line created without one.
    /// </summary>
    public const string DefaultUom = "EA";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning quote.
    /// </summary>
    public Guid QuoteId { get; } = quoteId;

    /// <summary>
    /// Gets the position of the line inside the quote (the order the lines were sent in; a column of this API only).
    /// </summary>
    public int Position { get; private set; }

    /// <summary>
    /// Gets the linked product, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the line description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public decimal Quantity { get; } = quantity > 0
        ? quantity
        : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>
    /// Gets the unit price before tax and discount.
    /// </summary>
    public decimal UnitPrice { get; } = unitPrice >= 0
        ? unitPrice
        : throw new ArgumentOutOfRangeException(nameof(unitPrice), unitPrice, "The unit price cannot be negative.");

    /// <summary>
    /// Gets the VAT rate percentage.
    /// </summary>
    public decimal TaxRate { get; } = taxRate is >= 0 and <= 100
        ? taxRate
        : throw new ArgumentOutOfRangeException(nameof(taxRate), taxRate, "The tax rate must be between 0 and 100.");

    /// <summary>
    /// Gets the discount percentage (0 to 100).
    /// </summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>
    /// Gets the taxable line total after discount.
    /// </summary>
    public decimal LineTotal { get; private set; }

    /// <summary>
    /// Gets the tax code of the line (owned by the tax slice, not ported yet).
    /// </summary>
    public Guid? TaxCodeId { get; }

    /// <summary>
    /// Gets the industrial cost price of the unit.
    /// </summary>
    public decimal CostPrice { get; private set; }

    /// <summary>
    /// Gets the margin percentage (computed by the margin analysis, not ported yet).
    /// </summary>
    public decimal MarginPercentage { get; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string Uom { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the line notes.
    /// </summary>
    public string? Notes { get; }

    /// <summary>
    /// Gets the configuration snapshot of a configured product, as JSON text.
    /// </summary>
    public string? ConfigurationSnapshot { get; private set; }

    /// <summary>
    /// Gets the labor cost of the line.
    /// </summary>
    public decimal LaborCost { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the line is optional for the customer.
    /// </summary>
    public bool IsOptional { get; private set; }

    /// <summary>
    /// Gets a value indicating whether an optional line is selected (a mandatory line always is).
    /// </summary>
    public bool IsSelected { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the line is part of the document totals.
    /// </summary>
    public bool IsBillable => !IsOptional || IsSelected;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the position of the line inside the quote.
    /// </summary>
    /// <param name="position">The zero-based position.</param>
    public void SetPosition(int position)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(position);
        Position = position;
    }

    /// <summary>
    /// Links the line to a product.
    /// </summary>
    /// <param name="productId">The product, or <see langword="null"/>.</param>
    public void SetProduct(Guid? productId) => ProductId = productId;

    /// <summary>
    /// Stores the computed amounts of the line.
    /// </summary>
    /// <param name="discountPercentage">The discount percentage (0 to 100).</param>
    /// <param name="lineTotal">The taxable total of the line after discount.</param>
    /// <exception cref="ArgumentOutOfRangeException">The discount is not between 0 and 100.</exception>
    public void SetAmounts(decimal discountPercentage, decimal lineTotal)
    {
        DiscountPercentage = discountPercentage is >= 0 and <= 100
            ? discountPercentage
            : throw new ArgumentOutOfRangeException(nameof(discountPercentage), discountPercentage, "The discount must be between 0 and 100.");
        LineTotal = lineTotal;
    }

    /// <summary>
    /// Sets the internal costs of the line.
    /// </summary>
    /// <param name="costPrice">The industrial cost price (not negative).</param>
    /// <param name="laborCost">The labor cost (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">A cost is negative.</exception>
    public void SetCosts(decimal costPrice, decimal laborCost)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(costPrice);
        ArgumentOutOfRangeException.ThrowIfNegative(laborCost);
        CostPrice = costPrice;
        LaborCost = laborCost;
    }

    /// <summary>
    /// Sets the configuration snapshot.
    /// </summary>
    /// <param name="snapshot">The JSON text, or <see langword="null"/>.</param>
    public void SetConfigurationSnapshot(string? snapshot) => ConfigurationSnapshot = snapshot;

    /// <summary>
    /// Sets the optional flags.
    /// </summary>
    /// <param name="isOptional">Whether the customer may leave the line out.</param>
    /// <param name="isSelected">Whether the optional line is selected.</param>
    public void SetOptional(bool isOptional, bool isSelected)
    {
        IsOptional = isOptional;
        IsSelected = isSelected;
    }

    /// <summary>
    /// Sets the unit of measure.
    /// </summary>
    /// <param name="uom">The unit, or <see langword="null"/> to restore the default.</param>
    public void SetUom(string? uom) => Uom = CatalogText.Optional(uom, UomMaxLength, nameof(uom)) ?? DefaultUom;
}
