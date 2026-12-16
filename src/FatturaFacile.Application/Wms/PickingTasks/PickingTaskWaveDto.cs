// <copyright file="PickingTaskWaveDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The wave a pick task belongs to.</summary>
/// <param name="Id">The wave.</param>
/// <param name="WaveNumber">The document number.</param>
/// <param name="Strategy">The picking strategy.</param>
/// <param name="Status">The status of the wave.</param>
public sealed record PickingTaskWaveDto(Guid Id, string WaveNumber, string Strategy, string Status);
