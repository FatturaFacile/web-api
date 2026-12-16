// <copyright file="RemoveParticipantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Removes a participant that has no history from a cash pool.</summary>
/// <param name="PoolId">The pool.</param>
/// <param name="ParticipantId">The participant.</param>
public sealed record RemoveParticipantCommand(Guid PoolId, Guid ParticipantId) : ICommand<bool>, ITransactionalRequest;
