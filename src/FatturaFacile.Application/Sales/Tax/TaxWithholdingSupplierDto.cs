// <copyright file="TaxWithholdingSupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The withholdings of one supplier and reason.
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Name">The name.</param>
/// <param name="FiscalCode">The tax code.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Invoices">The number of invoices.</param>
/// <param name="GrossPaid">The compensation.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Withheld">The tax withheld.</param>
public sealed record TaxWithholdingSupplierDto(
    Guid SupplierId,
    string Name,
    string? FiscalCode,
    string? VatNumber,
    string? Reason,
    int Invoices,
    [property: FixedScaleDecimal(2)] decimal GrossPaid,
    [property: FixedScaleDecimal(2)] decimal Taxable,
    [property: FixedScaleDecimal(2)] decimal Withheld);
