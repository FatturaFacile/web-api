// <copyright file="PickingWavePlanInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>What a wave is planned from.</summary>
/// <param name="Rule">The saved rule, if any.</param>
/// <param name="Strategy">The picking strategy.</param>
/// <param name="Criteria">The filters and caps.</param>
public sealed record PickingWavePlanInput(PickingWaveRule? Rule, string Strategy, PickingWaveCriteria Criteria);
