// <copyright file="GetEventSchemaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Outbox.Catalog;

/// <summary>One version of the event catalog.</summary>
/// <param name="EventType">The event type.</param>
/// <param name="Version">The version.</param>
public sealed record GetEventSchemaQuery(string EventType, int Version) : IRequest<EventSchemaDto>;
