// <copyright file="CpqQuoteLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// A line of an interactive quote (table "cpq_quote_lines").
/// </summary>
/// <param name="quoteId">The owning quote revision.</param>
/// <param name="lineType">The line type (see <see cref="CpqLineTypes"/>).</param>
/// <param name="description">The description.</param>
public sealed class CpqQuoteLine(Guid quoteId, string lineType, string description) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the description.</summary>
    public const int DescriptionMaxLength = 500;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the owning quote revision.</summary>
    public Guid QuoteId { get; } = quoteId;

    /// <summary>Gets the section of the line.</summary>
    public Guid? SectionId { get; private set; }

    /// <summary>Gets the line of the first revision this one descends from, to match lines between revisions.</summary>
    public Guid? OriginId { get; private set; }

    /// <summary>Gets the line type.</summary>
    public string LineType { get; } = CpqLineTypes.IsValid(lineType)
        ? lineType
        : throw new ArgumentOutOfRangeException(nameof(lineType), lineType, "Unknown quote line type.");

    /// <summary>Gets the description.</summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>Gets the selection mode.</summary>
    public string SelectionMode { get; private set; } = CpqSelectionModes.Mandatory;

    /// <summary>Gets the alternative group.</summary>
    public string? AlternativeGroup { get; private set; }

    /// <summary>Gets a value indicating whether the line is selected by default.</summary>
    public bool IsDefaultSelected { get; private set; } = true;

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; private set; }

    /// <summary>Gets the SKU.</summary>
    public string? Sku { get; private set; }

    /// <summary>Gets the long description.</summary>
    public string? LongDescription { get; private set; }

    /// <summary>Gets the unit of measure.</summary>
    public string? Uom { get; private set; }

    /// <summary>Gets the resource role.</summary>
    public string? ResourceRole { get; private set; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; private set; } = 1m;

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; private set; }

    /// <summary>Gets the discount in percent.</summary>
    public decimal DiscountPercent { get; private set; }

    /// <summary>Gets the fixed discount.</summary>
    public decimal DiscountFixed { get; private set; }

    /// <summary>Gets the price tiers as a JSON array.</summary>
    public string? TierPrices { get; private set; }

    /// <summary>Gets the VAT rate in percent.</summary>
    public decimal TaxRate { get; private set; }

    /// <summary>Gets the position of the line.</summary>
    public int SortOrder { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Places the line in a section, at a position.
    /// </summary>
    /// <param name="sectionId">The section, or <see langword="null"/>.</param>
    /// <param name="sortOrder">The position.</param>
    public void Place(Guid? sectionId, int sortOrder)
    {
        SectionId = sectionId;
        SortOrder = sortOrder;
    }

    /// <summary>
    /// Sets the lineage of the line.
    /// </summary>
    /// <param name="originId">The line of the first revision, or <see langword="null"/> for the line itself.</param>
    public void SetOrigin(Guid? originId) => OriginId = originId;

    /// <summary>
    /// Sets the commercial values of the line.
    /// </summary>
    /// <param name="values">The values.</param>
    /// <exception cref="ArgumentOutOfRangeException">The selection mode is unknown.</exception>
    public void SetValues(CpqQuoteLineValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        SelectionMode = CpqSelectionModes.IsValid(values.SelectionMode)
            ? values.SelectionMode
            : throw new ArgumentOutOfRangeException(nameof(values), values.SelectionMode, "Unknown selection mode.");
        AlternativeGroup = CatalogText.Optional(values.AlternativeGroup, 64, nameof(values));
        IsDefaultSelected = values.IsDefaultSelected;
        ProductId = values.ProductId;
        Sku = CatalogText.Optional(values.Sku, 64, nameof(values));
        LongDescription = values.LongDescription;
        Uom = CatalogText.Optional(values.Uom, 16, nameof(values));
        ResourceRole = CatalogText.Optional(values.ResourceRole, 120, nameof(values));
        Quantity = values.Quantity;
        UnitPrice = values.UnitPrice;
        UnitCost = values.UnitCost;
        DiscountPercent = values.DiscountPercent;
        DiscountFixed = values.DiscountFixed;
        TierPrices = values.TierPrices;
        TaxRate = values.TaxRate;
    }

    /// <summary>
    /// Moves the line.
    /// </summary>
    /// <param name="sectionId">The section, or <see langword="null"/>.</param>
    /// <param name="sortOrder">The position.</param>
    public void MoveTo(Guid? sectionId, int sortOrder) => Place(sectionId, sortOrder);
}
