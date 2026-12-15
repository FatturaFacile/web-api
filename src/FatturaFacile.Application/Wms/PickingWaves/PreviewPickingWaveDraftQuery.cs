// <copyright file="PreviewPickingWaveDraftQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.PickingWaveRules;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Simulates a wave from filters and/or a saved rule; nothing is saved and no stock is held.</summary>
/// <param name="Filters">The filters; an empty rule identifier means no rule.</param>
public sealed record PreviewPickingWaveDraftQuery(PreviewPickingWaveQuery Filters) : IQuery<PickingWavePreviewDto>;
