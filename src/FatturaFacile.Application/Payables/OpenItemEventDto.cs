// <copyright file="OpenItemEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// One entry of the audit history of an open item (Laravel "OpenItemEventResource").
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="Event">The event ("created", "proposed", "disputed", "released", ...).</param>
/// <param name="FromStatus">The status before.</param>
/// <param name="ToStatus">The status after.</param>
/// <param name="Reason">The audited reason.</param>
/// <param name="ActorId">Who caused the event.</param>
/// <param name="Context">The context of the event, when it has one.</param>
/// <param name="OccurredAt">When it happened (ISO 8601).</param>
public sealed record OpenItemEventDto(
    Guid Id,
    string Event,
    string? FromStatus,
    string? ToStatus,
    string? Reason,
    Guid? ActorId,
    JsonElement? Context,
    string OccurredAt);
