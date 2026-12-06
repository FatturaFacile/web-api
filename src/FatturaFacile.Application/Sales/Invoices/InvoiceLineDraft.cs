// <copyright file="InvoiceLineDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// A resolved invoice line, ready to be written: the lines of a request, of a quote, an order, a delivery note or a
/// proforma, and the deduction lines of the down payments all become drafts.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity (greater than zero).</param>
/// <param name="UnitPrice">The unit price (negative on a deduction line).</param>
/// <param name="TaxRate">The VAT rate in percent.</param>
/// <param name="DiscountPercentage">The discount in percent.</param>
public sealed record InvoiceLineDraft(string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate, decimal DiscountPercentage = 0m)
{
    /// <summary>
    /// Gets the product, when any.
    /// </summary>
    public Guid? ProductId { get; init; }

    /// <summary>
    /// Gets the unit of measure, or <see langword="null"/> for the default one.
    /// </summary>
    public string? Uom { get; init; }

    /// <summary>
    /// Gets the order line the line bills.
    /// </summary>
    public Guid? SalesOrderItemId { get; init; }

    /// <summary>
    /// Gets the delivery note line the line bills.
    /// </summary>
    public Guid? DeliveryNoteItemId { get; init; }

    /// <summary>
    /// Gets the down-payment line the line deducts.
    /// </summary>
    public Guid? DeductedInvoiceItemId { get; init; }

    /// <summary>
    /// Gets the TARIC code.
    /// </summary>
    public string? TaricCode { get; init; }

    /// <summary>
    /// Gets the country of origin.
    /// </summary>
    public string? CountryOfOrigin { get; init; }

    /// <summary>
    /// Gets the customs origin type.
    /// </summary>
    public string? OriginType { get; init; }

    /// <summary>
    /// Gets the made-in label.
    /// </summary>
    public string? MadeInLabel { get; init; }

    /// <summary>
    /// Gets the first day of the period of the line.
    /// </summary>
    public DateOnly? CompetenceStartDate { get; init; }

    /// <summary>
    /// Gets the last day of the period of the line.
    /// </summary>
    public DateOnly? CompetenceEndDate { get; init; }

    /// <summary>
    /// Creates the draft of a request line (the validator guarantees the required values).
    /// </summary>
    /// <param name="input">The validated request line.</param>
    /// <returns>The draft.</returns>
    public static InvoiceLineDraft From(InvoiceLineInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return new InvoiceLineDraft(input.Description!, input.Quantity!.Value, input.UnitPrice!.Value, input.TaxRate!.Value, input.DiscountPercentage ?? 0m)
        {
            ProductId = input.ProductId,
            TaricCode = input.TaricCode,
            CountryOfOrigin = input.CountryOfOrigin,
            OriginType = input.OriginType,
            MadeInLabel = input.MadeInLabel,
            CompetenceStartDate = input.CompetenceStartDate,
            CompetenceEndDate = input.CompetenceEndDate,
        };
    }

    /// <summary>
    /// Gets the pricing of the line for the totals.
    /// </summary>
    /// <returns>The priced line.</returns>
    public PricedLine ToPricedLine() => new(Quantity, UnitPrice, TaxRate, DiscountPercentage);
}
