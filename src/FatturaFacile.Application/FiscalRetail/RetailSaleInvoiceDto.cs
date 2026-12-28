// <copyright file="RetailSaleInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The invoice of a till sale.</summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">Its number.</param>
/// <param name="PosSaleId">The sale.</param>
public sealed record RetailSaleInvoiceDto(Guid InvoiceId, string InvoiceNumber, Guid PosSaleId);
