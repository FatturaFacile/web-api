// <copyright file="EffectiveToleranceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// The company default tolerance as it applies when nothing more specific is set.
/// </summary>
/// <param name="OverDeliveryTolerancePct">The over-delivery tolerance in percent.</param>
/// <param name="UnderDeliveryTolerancePct">The under-delivery tolerance in percent.</param>
/// <param name="EnforcementMode">The enforcement mode.</param>
/// <param name="Source">Where it comes from: "tenant" or "procurement_settings".</param>
public sealed record EffectiveToleranceDto(decimal OverDeliveryTolerancePct, decimal UnderDeliveryTolerancePct, string EnforcementMode, string Source);
