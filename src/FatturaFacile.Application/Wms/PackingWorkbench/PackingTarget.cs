// <copyright file="PackingTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The order a workbench scan stands for.
/// </summary>
/// <param name="Via">What was scanned: "slot", "tote", "wave" or "order".</param>
/// <param name="WaveOrder">The order in its wave; null for an order outside any wave.</param>
/// <param name="Order">The sales order.</param>
/// <param name="Wave">The wave; null for an order outside any wave.</param>
public sealed record PackingTarget(string Via, PickingWaveOrder? WaveOrder, SalesOrder Order, PickingWave? Wave);
