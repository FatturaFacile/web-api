// <copyright file="CrmCaptureEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>The answer to a behaviour delivery.</summary>
/// <param name="LeadId">The lead.</param>
/// <param name="EventId">The event.</param>
/// <param name="Score">The score.</param>
/// <param name="Rating">The rating.</param>
/// <param name="Created">Whether the event is new.</param>
public sealed record CrmCaptureEventDto(Guid LeadId, Guid EventId, int Score, string Rating, [property: JsonIgnore] bool Created);
