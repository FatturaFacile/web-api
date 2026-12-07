// <copyright file="CreateBezugsteuerEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Creates a reverse-charge entry by hand ("POST /api/v1/swiss-vat/bezugsteuer"). The fields mirror the Laravel
/// "StoreBezugsteuerRequest"; the entry is confirmed at once.
/// </summary>
public sealed record CreateBezugsteuerEntryCommand : ICommand<SwissVatBezugsteuerDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the supplier contact.
    /// </summary>
    public Guid? SupplierId { get; init; }

    /// <summary>
    /// Gets the supplier name.
    /// </summary>
    public string? SupplierName { get; init; }

    /// <summary>
    /// Gets the ISO 3166 alpha-2 code of the supplier country.
    /// </summary>
    public string? SupplierCountry { get; init; }

    /// <summary>
    /// Gets the VAT number of the supplier.
    /// </summary>
    public string? SupplierVatNumber { get; init; }

    /// <summary>
    /// Gets the number of the invoice.
    /// </summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>
    /// Gets the date of the invoice.
    /// </summary>
    public DateOnly? InvoiceDate { get; init; }

    /// <summary>
    /// Gets the service category; "other_cross_border_service" when empty.
    /// </summary>
    public string? ServiceCategory { get; init; }

    /// <summary>
    /// Gets the description of the service.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the currency of the invoice; the default currency of the configuration when empty.
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets the net amount in the invoice currency.
    /// </summary>
    public decimal? OriginalNetAmount { get; init; }

    /// <summary>
    /// Gets the exchange rate to Swiss francs; 1 when empty.
    /// </summary>
    public decimal? ExchangeRate { get; init; }

    /// <summary>
    /// Gets the reverse-charge rate; the standard rate of the invoice date when empty.
    /// </summary>
    public decimal? VatRatePercent { get; init; }
}
