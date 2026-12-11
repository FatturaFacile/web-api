// <copyright file="EffectiveTolerance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The delivery tolerance that applies to an order line.
/// </summary>
/// <param name="Over">The over-delivery tolerance in percent (2 decimals).</param>
/// <param name="Under">The under-delivery tolerance in percent (2 decimals).</param>
/// <param name="Mode">The enforcement mode (see "EnforcementModes").</param>
/// <param name="Source">Where it comes from: "purchase_order_line", "item", "supplier", "tenant" or "procurement_settings".</param>
public sealed record EffectiveTolerance(decimal Over, decimal Under, string Mode, string Source);
