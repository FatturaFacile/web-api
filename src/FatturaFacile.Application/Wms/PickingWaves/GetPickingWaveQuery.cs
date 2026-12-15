// <copyright file="GetPickingWaveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Reads a picking wave in full.</summary>
/// <param name="WaveId">The wave.</param>
public sealed record GetPickingWaveQuery(Guid WaveId) : IQuery<PickingWaveDto>;
