// <copyright file="ListDeadLettersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Outbox.DeadLetters;

/// <summary>The dead-letter queue of the active tenant, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EventType">Only this event type.</param>
/// <param name="AggregateId">Only this aggregate.</param>
public sealed record ListDeadLettersQuery(GridRequest Grid, string? EventType = null, Guid? AggregateId = null)
    : IRequest<GridResult<DeadLetterDto>>;
