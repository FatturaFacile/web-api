// <copyright file="SddMandateEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>An entry of the consent log.</summary>
/// <param name="Id">The entry.</param>
/// <param name="Event">The type.</param>
/// <param name="Payload">The details.</param>
/// <param name="ActorId">Who caused it.</param>
/// <param name="OccurredAt">When it happened.</param>
public sealed record SddMandateEventDto(Guid Id, string Event, JsonElement? Payload, Guid? ActorId, DateTime OccurredAt);
