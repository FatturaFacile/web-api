// <copyright file="SalesRegisterRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// A document of the sales register.
/// </summary>
/// <param name="InvoiceId">The document.</param>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="DocumentType">The fiscal document type.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="CustomerVatNumber">The VAT number of the customer.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ExchangeRate">The exchange rate.</param>
/// <param name="TotalNet">The net total, negative for a credit note.</param>
/// <param name="TotalTax">The tax total, negative for a credit note.</param>
/// <param name="TotalGross">The gross total, negative for a credit note.</param>
/// <param name="JournalEntryId">The journal entry of the general ledger.</param>
/// <param name="Vat">The VAT by rate.</param>
public sealed record SalesRegisterRowDto(
    Guid InvoiceId,
    string InvoiceNumber,
    DateOnly Date,
    string DocumentType,
    Guid CustomerId,
    string? CustomerName,
    string? CustomerVatNumber,
    string Currency,
    [property: FixedScaleDecimal(6)] decimal ExchangeRate,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    Guid? JournalEntryId,
    IReadOnlyList<SalesRegisterVatDto> Vat);
