// <copyright file="InvoiceSdiLogsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Channels;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The exchanges with SDI about an invoice, newest first.
/// </summary>
/// <param name="Outbound">The transmissions.</param>
/// <param name="Inbound">The receipts.</param>
public sealed record InvoiceSdiLogsDto(IReadOnlyList<SdiOutboundLogDto> Outbound, IReadOnlyList<SdiInboundLogDto> Inbound);
