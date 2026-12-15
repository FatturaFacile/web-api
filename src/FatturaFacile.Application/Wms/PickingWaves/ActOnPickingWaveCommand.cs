// <copyright file="ActOnPickingWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Releases, re-routes or cancels a wave.</summary>
/// <param name="WaveId">The wave.</param>
/// <param name="Action">The step.</param>
public sealed record ActOnPickingWaveCommand(Guid WaveId, PickingWaveAction Action) : ICommand<PickingWaveDto>, ITransactionalRequest;
