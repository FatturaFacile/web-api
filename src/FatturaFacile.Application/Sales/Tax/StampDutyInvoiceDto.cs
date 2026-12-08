// <copyright file="StampDutyInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// One invoice with stamp duty.
/// </summary>
/// <param name="Id">The invoice.</param>
/// <param name="Number">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="Customer">The customer name.</param>
/// <param name="Amount">The stamp duty.</param>
public sealed record StampDutyInvoiceDto(Guid Id, string Number, DateOnly Date, string Customer, [property: FixedScaleDecimal(2)] decimal Amount);
