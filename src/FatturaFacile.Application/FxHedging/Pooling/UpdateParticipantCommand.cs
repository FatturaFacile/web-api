// <copyright file="UpdateParticipantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Changes a participant of a cash pool: the band, the intercompany account, the jurisdiction and the active flag.</summary>
public sealed record UpdateParticipantCommand : ParticipantFields, ICommand<ParticipantDto>, ITransactionalRequest
{
    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the participant.</summary>
    public Guid ParticipantId { get; init; }
}
