// <copyright file="UpdatePickingWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Changes the notes, the planned start or the operator of a wave that is not finished.</summary>
/// <param name="WaveId">The wave.</param>
public sealed record UpdatePickingWaveCommand(Guid WaveId) : ICommand<PickingWaveDto>, ITransactionalRequest
{
    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the planned start.</summary>
    public Optional<DateTime?> PlannedStartAt { get; init; }

    /// <summary>Gets the operator.</summary>
    public Optional<Guid?> AssignedUserId { get; init; }
}
