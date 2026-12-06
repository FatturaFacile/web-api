// <copyright file="DocumentFlowOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// The quantities of one order of a flow, with four decimals.
/// </summary>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="PoNumber">The number of the order.</param>
/// <param name="Ordered">The ordered quantity less the cancelled one.</param>
/// <param name="Received">The received quantity.</param>
/// <param name="Invoiced">The invoiced quantity.</param>
/// <param name="Returned">The returned quantity.</param>
/// <param name="Remaining">The quantity still to receive.</param>
public sealed record DocumentFlowOrderDto(Guid PurchaseOrderId, string? PoNumber, string Ordered, string Received, string Invoiced, string Returned, string Remaining);
