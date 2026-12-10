// <copyright file="CpqInvoiceConversionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// The invoice an accepted quote was converted into.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The invoice number.</param>
/// <param name="IsDeposit">Whether the invoice is a down payment.</param>
public sealed record CpqInvoiceConversionDto(Guid InvoiceId, string InvoiceNumber, bool IsDeposit);
