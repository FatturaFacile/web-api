// <copyright file="PosOrderInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The invoice of an order.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="InvoiceNumber">Its number.</param>
/// <param name="QrBillUrl">Where the Swiss QR-bill is served, when asked for.</param>
public sealed record PosOrderInvoiceDto(Guid Id, string InvoiceNumber, string? QrBillUrl);
