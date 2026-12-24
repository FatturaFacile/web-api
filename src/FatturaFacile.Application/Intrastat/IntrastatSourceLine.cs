// <copyright file="IntrastatSourceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>A row of an invoice that is declared to INTRASTAT.</summary>
/// <param name="DocumentNumber">The number of the invoice.</param>
/// <param name="DocumentDate">The date of the invoice.</param>
/// <param name="PartnerCountry">The country of the partner.</param>
/// <param name="PartnerVat">The VAT number of the partner without the country prefix.</param>
/// <param name="Description">The description of the row.</param>
/// <param name="AmountEur">The amount in euro, rounded and without sign.</param>
/// <param name="AmountCurrency">The amount in the currency of the invoice, rounded and without sign.</param>
/// <param name="IsCredit">Whether the row is a credit note, which corrects an earlier period.</param>
/// <param name="CorrectedDate">The date of the invoice the credit note corrects, or the credit note itself.</param>
/// <param name="Cn8">The CN8 code of the goods, when the row carries one.</param>
/// <param name="OriginCountry">The country of origin, when known.</param>
/// <param name="DeliveryTerm">The delivery term of the invoice, when it has one.</param>
/// <param name="ProductId">The product the row sells, when the row has one.</param>
/// <param name="Quantity">The quantity of the row, in the units of the product.</param>
public sealed record IntrastatSourceLine(
    string DocumentNumber,
    DateOnly DocumentDate,
    string PartnerCountry,
    string? PartnerVat,
    string Description,
    long AmountEur,
    long AmountCurrency,
    bool IsCredit,
    DateOnly CorrectedDate,
    string? Cn8,
    string? OriginCountry,
    string? DeliveryTerm,
    Guid? ProductId = null,
    decimal Quantity = 0m);
