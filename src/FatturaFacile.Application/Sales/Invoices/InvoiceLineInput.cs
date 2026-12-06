// <copyright file="InvoiceLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// A line of an invoice request, as the client sent it (validated by <see cref="InvoiceLineChecks"/>).
/// </summary>
/// <param name="ProductId">The product, or <see langword="null"/>.</param>
/// <param name="Description">The description (required).</param>
/// <param name="Quantity">The quantity (required, greater than zero).</param>
/// <param name="UnitPrice">The unit price (required, not negative).</param>
/// <param name="TaxRate">The VAT rate in percent (required, 0 to 100).</param>
/// <param name="DiscountPercentage">The discount in percent (0 to 100), or <see langword="null"/>.</param>
/// <param name="TaricCode">The TARIC code (6, 8 or 10 digits), or <see langword="null"/>.</param>
/// <param name="CountryOfOrigin">The country of origin (two letters), or <see langword="null"/>.</param>
/// <param name="OriginType">The customs origin type, or <see langword="null"/>.</param>
/// <param name="MadeInLabel">The made-in label, or <see langword="null"/>.</param>
/// <param name="CompetenceStartDate">The first day of the period of the line, or <see langword="null"/>.</param>
/// <param name="CompetenceEndDate">The last day of the period of the line, or <see langword="null"/>.</param>
public sealed record InvoiceLineInput(
    Guid? ProductId,
    string? Description,
    decimal? Quantity,
    decimal? UnitPrice,
    decimal? TaxRate,
    decimal? DiscountPercentage,
    string? TaricCode = null,
    string? CountryOfOrigin = null,
    string? OriginType = null,
    string? MadeInLabel = null,
    DateOnly? CompetenceStartDate = null,
    DateOnly? CompetenceEndDate = null);
