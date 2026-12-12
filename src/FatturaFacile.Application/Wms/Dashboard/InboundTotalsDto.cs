// <copyright file="InboundTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The totals of the inbound queue of the dashboard.
/// </summary>
/// <param name="Asns">The open advance shipping notices.</param>
/// <param name="AsnsOverdue">The notices expected before today.</param>
/// <param name="Receipts">The goods receipts still to be posted.</param>
/// <param name="InTransit">The transfer orders on their way.</param>
/// <param name="UnitsInTransit">The load units on their way.</param>
public sealed record InboundTotalsDto(int Asns, int AsnsOverdue, int Receipts, int InTransit, int UnitsInTransit);
