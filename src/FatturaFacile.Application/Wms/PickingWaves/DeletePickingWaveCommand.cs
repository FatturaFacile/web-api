// <copyright file="DeletePickingWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Deletes a draft or cancelled wave.</summary>
/// <param name="WaveId">The wave.</param>
public sealed record DeletePickingWaveCommand(Guid WaveId) : ICommand<Unit>, ITransactionalRequest;
