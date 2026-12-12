// <copyright file="PickingWaveSupply.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// What the stock can supply of a sales order.
/// </summary>
/// <param name="Units">The units that can be supplied.</param>
/// <param name="Lines">The lines that get something.</param>
/// <param name="Shortages">The lines that are not fully supplied.</param>
public sealed record PickingWaveSupply(decimal Units, int Lines, IReadOnlyList<PickingWaveShortageDto> Shortages);
