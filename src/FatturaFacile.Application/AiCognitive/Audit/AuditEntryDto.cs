// <copyright file="AuditEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// An entry of the hash chained audit trail.
/// </summary>
/// <param name="Sequence">The position in the chain of the tenant.</param>
/// <param name="EventType">The kind of event.</param>
/// <param name="ActorUserId">The person who caused the event.</param>
/// <param name="SubjectType">The type of the record the event is about.</param>
/// <param name="SubjectId">The record the event is about.</param>
/// <param name="Provider">The provider involved.</param>
/// <param name="Model">The model involved.</param>
/// <param name="Confidence">The confidence of the proposal involved.</param>
/// <param name="Payload">The data of the event.</param>
/// <param name="Hash">The hash of the entry.</param>
/// <param name="CreatedAt">When the entry was written.</param>
public sealed record AuditEntryDto(
    long Sequence,
    string EventType,
    Guid? ActorUserId,
    string? SubjectType,
    string? SubjectId,
    string? Provider,
    string? Model,
    decimal? Confidence,
    JsonElement? Payload,
    string Hash,
    DateTime CreatedAt);
