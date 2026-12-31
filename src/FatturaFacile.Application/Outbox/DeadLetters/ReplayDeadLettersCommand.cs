// <copyright file="ReplayDeadLettersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Outbox.DeadLetters;

/// <summary>
/// Makes dead letters of the active tenant due again. The selectors narrow each other; <paramref name="All"/> selects the
/// whole queue.
/// </summary>
/// <param name="MessageIds">The selected messages.</param>
/// <param name="EventType">Only this event type.</param>
/// <param name="AggregateId">Only this aggregate.</param>
/// <param name="All">Replay without any selector.</param>
public sealed record ReplayDeadLettersCommand(IReadOnlyList<Guid>? MessageIds = null, string? EventType = null, Guid? AggregateId = null, bool All = false)
    : IRequest<ReplayResultDto>, ITransactionalRequest
{
    /// <summary>The most messages one call replays.</summary>
    public const int MaxMessages = 500;
}
