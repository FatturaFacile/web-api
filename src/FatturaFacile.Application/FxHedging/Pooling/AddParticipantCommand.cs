// <copyright file="AddParticipantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Adds a participant to a cash pool.</summary>
public sealed record AddParticipantCommand : ParticipantFields, ICommand<ParticipantDto>, ITransactionalRequest
{
    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }
}
