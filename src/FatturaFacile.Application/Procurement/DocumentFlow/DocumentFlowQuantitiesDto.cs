// <copyright file="DocumentFlowQuantitiesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// The quantities of the orders of a flow, with four decimals.
/// </summary>
/// <param name="Ordered">The ordered quantity less the cancelled one.</param>
/// <param name="Received">The received quantity.</param>
/// <param name="Invoiced">The invoiced quantity.</param>
/// <param name="Returned">The returned quantity.</param>
/// <param name="Remaining">The quantity still to receive.</param>
public sealed record DocumentFlowQuantitiesDto(string Ordered, string Received, string Invoiced, string Returned, string Remaining);
