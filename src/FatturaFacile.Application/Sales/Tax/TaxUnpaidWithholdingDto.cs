// <copyright file="TaxUnpaidWithholdingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// A withholding of an invoice not paid yet.
/// </summary>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Name">The supplier name.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Withheld">The tax to withhold.</param>
public sealed record TaxUnpaidWithholdingDto(
    Guid PassiveInvoiceId,
    string InvoiceNumber,
    DateOnly Date,
    Guid SupplierId,
    string Name,
    string? Reason,
    [property: FixedScaleDecimal(2)] decimal Taxable,
    [property: FixedScaleDecimal(2)] decimal Withheld);
