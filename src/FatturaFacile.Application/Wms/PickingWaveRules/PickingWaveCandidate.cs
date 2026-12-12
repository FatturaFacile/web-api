// <copyright file="PickingWaveCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// A sales order that fits the criteria of a wave, with the lines that still have something to ship.
/// </summary>
/// <param name="Order">The sales order.</param>
/// <param name="Open">The stocked lines with a quantity left to ship.</param>
public sealed record PickingWaveCandidate(SalesOrder Order, IReadOnlyList<SalesOrderItem> Open);
