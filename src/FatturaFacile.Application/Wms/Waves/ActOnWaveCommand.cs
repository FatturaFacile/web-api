// <copyright file="ActOnWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Moves a WMS wave along its life ("POST /api/v1/wms/waves/{id}/release|complete|cancel").
/// </summary>
/// <param name="WaveId">The wave.</param>
/// <param name="Action">The step.</param>
public sealed record ActOnWaveCommand(Guid WaveId, WaveAction Action) : ICommand<WaveDto>, ITransactionalRequest;
