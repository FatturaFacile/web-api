// <copyright file="DomainEventNotification{TEvent}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;
using MediatR;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// The MediatR notification of a delivered event. A handler with side effects must be idempotent: wrap its work in
/// <see cref="IdempotentEventExecutor"/>, because the event can be delivered more than once.
/// </summary>
/// <typeparam name="TEvent">The contract.</typeparam>
/// <param name="Event">The event.</param>
public sealed record DomainEventNotification<TEvent>(TEvent Event) : INotification
    where TEvent : IDomainEvent;
