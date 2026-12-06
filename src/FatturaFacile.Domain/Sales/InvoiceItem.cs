// <copyright file="InvoiceItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A line of a sales invoice (table "invoice_items"). The unit price may be negative: the line that deducts a
/// down-payment invoice states what was already invoiced. Quantities have four decimals, money and rates two.
/// </summary>
/// <param name="invoiceId">The invoice the line belongs to.</param>
/// <param name="description">The description printed on the line.</param>
/// <param name="quantity">The quantity (greater than zero).</param>
/// <param name="unitPrice">The unit price.</param>
/// <param name="taxRate">The VAT rate in percent (0 to 100).</param>
public sealed class InvoiceItem(Guid invoiceId, string description, decimal quantity, decimal unitPrice, decimal taxRate) : BaseEnterpriseEntity, ITenantEntity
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
    /// The maximum length of the made-in label.
    /// </summary>
    public const int MadeInLabelMaxLength = 255;

    /// <summary>
    /// The unit of measure of a line that states none ("each").
    /// </summary>
    public const string DefaultUom = "EA";

    /// <summary>
    /// The preferential customs origin.
    /// </summary>
    public const string OriginPreferential = "preferential";

    /// <summary>
    /// The non-preferential customs origin.
    /// </summary>
    public const string OriginNonPreferential = "non_preferential";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the invoice the line belongs to.
    /// </summary>
    public Guid InvoiceId { get; } = invoiceId;

    /// <summary>
    /// Gets the position of the line (the order the lines were written in).
    /// </summary>
    public int Position { get; private set; }

    /// <summary>
    /// Gets the product, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the description printed on the line.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public decimal Quantity { get; } = quantity > 0
        ? quantity
        : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public decimal UnitPrice { get; } = unitPrice;

    /// <summary>
    /// Gets the VAT rate in percent.
    /// </summary>
    public decimal TaxRate { get; } = taxRate is >= 0 and <= 100
        ? taxRate
        : throw new ArgumentOutOfRangeException(nameof(taxRate), taxRate, "The tax rate must be between 0 and 100.");

    /// <summary>
    /// Gets the discount in percent.
    /// </summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>
    /// Gets the net amount of the line.
    /// </summary>
    public decimal LineTotal { get; private set; }

    /// <summary>
    /// Gets the sales order line the invoice line bills.
    /// </summary>
    public Guid? SalesOrderItemId { get; private set; }

    /// <summary>
    /// Gets the delivery note line the invoice line bills.
    /// </summary>
    public Guid? DeliveryNoteItemId { get; private set; }

    /// <summary>
    /// Gets the down-payment line this line deducts.
    /// </summary>
    public Guid? DeductedInvoiceItemId { get; private set; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string Uom { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the TARIC customs code.
    /// </summary>
    public string? TaricCode { get; private set; }

    /// <summary>
    /// Gets the country of origin (ISO 3166-1 alpha-2).
    /// </summary>
    public string? CountryOfOrigin { get; private set; }

    /// <summary>
    /// Gets the customs origin type ("preferential" or "non_preferential").
    /// </summary>
    public string? OriginType { get; private set; }

    /// <summary>
    /// Gets the made-in label.
    /// </summary>
    public string? MadeInLabel { get; private set; }

    /// <summary>
    /// Gets the first day of the period the line refers to.
    /// </summary>
    public DateOnly? CompetenceStartDate { get; private set; }

    /// <summary>
    /// Gets the last day of the period the line refers to.
    /// </summary>
    public DateOnly? CompetenceEndDate { get; private set; }

    /// <summary>
    /// Gets the CIG of the line (owned by the public administration slice, not ported yet).
    /// </summary>
    public string? PaCig { get; }

    /// <summary>
    /// Gets the CUP of the line (owned by the public administration slice, not ported yet).
    /// </summary>
    public string? PaCup { get; }

    /// <summary>
    /// Gets the NSO order line (owned by the public administration slice, not ported yet).
    /// </summary>
    public string? NsoOrderLineId { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the position of the line.
    /// </summary>
    /// <param name="position">The zero-based position.</param>
    public void SetPosition(int position)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(position);
        Position = position;
    }

    /// <summary>
    /// Sets the product of the line.
    /// </summary>
    /// <param name="productId">The product, or <see langword="null"/>.</param>
    public void SetProduct(Guid? productId) => ProductId = productId;

    /// <summary>
    /// Stores the discount and the net amount computed for the line.
    /// </summary>
    /// <param name="discountPercentage">The discount in percent (0 to 100).</param>
    /// <param name="lineTotal">The net amount.</param>
    /// <exception cref="ArgumentOutOfRangeException">The discount is not between 0 and 100.</exception>
    public void SetAmounts(decimal discountPercentage, decimal lineTotal)
    {
        if (discountPercentage is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(discountPercentage), discountPercentage, "The discount must be between 0 and 100.");
        }

        DiscountPercentage = discountPercentage;
        LineTotal = lineTotal;
    }

    /// <summary>
    /// Links the line to the order, delivery note and down-payment lines it bills or deducts.
    /// </summary>
    /// <param name="salesOrderItemId">The sales order line, or <see langword="null"/>.</param>
    /// <param name="deliveryNoteItemId">The delivery note line, or <see langword="null"/>.</param>
    /// <param name="deductedInvoiceItemId">The down-payment line, or <see langword="null"/>.</param>
    public void SetSources(Guid? salesOrderItemId, Guid? deliveryNoteItemId, Guid? deductedInvoiceItemId)
    {
        SalesOrderItemId = salesOrderItemId;
        DeliveryNoteItemId = deliveryNoteItemId;
        DeductedInvoiceItemId = deductedInvoiceItemId;
    }

    /// <summary>
    /// Sets the unit of measure.
    /// </summary>
    /// <param name="uom">The unit, or <see langword="null"/> for the default one.</param>
    public void SetUom(string? uom) => Uom = CatalogText.Optional(uom, UomMaxLength, nameof(uom)) ?? DefaultUom;

    /// <summary>
    /// Sets the customs data of the line.
    /// </summary>
    /// <param name="taricCode">The TARIC code (6, 8 or 10 digits), or <see langword="null"/>.</param>
    /// <param name="countryOfOrigin">The country of origin, or <see langword="null"/>.</param>
    /// <param name="originType">The origin type, or <see langword="null"/>.</param>
    /// <param name="madeInLabel">The made-in label, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The origin type is not valid.</exception>
    public void SetCustoms(string? taricCode, string? countryOfOrigin, string? originType, string? madeInLabel)
    {
        if (originType is not (null or OriginPreferential or OriginNonPreferential))
        {
            throw new ArgumentOutOfRangeException(nameof(originType), originType, "The origin type is not valid.");
        }

        TaricCode = CatalogText.Optional(taricCode, 10, nameof(taricCode));
        CountryOfOrigin = CatalogText.Optional(countryOfOrigin, 2, nameof(countryOfOrigin))?.ToUpperInvariant();
        OriginType = originType;
        MadeInLabel = CatalogText.Optional(madeInLabel, MadeInLabelMaxLength, nameof(madeInLabel));
    }

    /// <summary>
    /// Sets the period the line refers to.
    /// </summary>
    /// <param name="start">The first day, or <see langword="null"/>.</param>
    /// <param name="end">The last day, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Only one of the days is set, or the end is before the start.</exception>
    public void SetCompetencePeriod(DateOnly? start, DateOnly? end)
    {
        if (start.HasValue != end.HasValue || end < start)
        {
            throw new ArgumentException("The competence period needs both days, the end not before the start.", nameof(start));
        }

        CompetenceStartDate = start;
        CompetenceEndDate = end;
    }
}
