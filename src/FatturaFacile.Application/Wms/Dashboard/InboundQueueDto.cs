// <copyright file="InboundQueueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The inbound queue of the dashboard: what is about to arrive or waits to be put away.
/// </summary>
/// <param name="Totals">The totals.</param>
/// <param name="Asns">The open advance shipping notices.</param>
/// <param name="Receipts">The goods receipts still to be posted.</param>
/// <param name="InTransit">The transfer orders on their way.</param>
public sealed record InboundQueueDto(InboundTotalsDto Totals, IReadOnlyList<InboundAsnDto> Asns, IReadOnlyList<InboundReceiptDto> Receipts, IReadOnlyList<InboundTransferDto> InTransit);
