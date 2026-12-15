// <copyright file="AssignPickingWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Assigns the operator and/or the cart of a wave.</summary>
/// <param name="WaveId">The wave.</param>
public sealed record AssignPickingWaveCommand(Guid WaveId) : ICommand<PickingWaveDto>, ITransactionalRequest
{
    /// <summary>Gets the operator.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the cart.</summary>
    public Guid? CartId { get; init; }
}
