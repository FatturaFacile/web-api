// <copyright file="OaiInvoiceSendResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>An invoice handed over for transmission.</summary>
/// <param name="Invoice">The invoice.</param>
/// <param name="Queued">Whether the worker transmits it later.</param>
public sealed record OaiInvoiceSendResultDto(OaiInvoiceDto Invoice, bool Queued);
