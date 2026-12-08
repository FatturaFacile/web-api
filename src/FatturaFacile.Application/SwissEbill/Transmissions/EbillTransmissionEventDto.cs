// <copyright file="EbillTransmissionEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// One line of the timeline of a transmission.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="EventType">The type.</param>
/// <param name="FromStatus">The status before.</param>
/// <param name="ToStatus">The status after.</param>
/// <param name="Source">Who caused it.</param>
/// <param name="GatewayEventId">The identifier of the gateway notification.</param>
/// <param name="OccurredAt">When it happened.</param>
/// <param name="Details">The data of the event.</param>
public sealed record EbillTransmissionEventDto(
    Guid Id,
    string EventType,
    string? FromStatus,
    string? ToStatus,
    string Source,
    string? GatewayEventId,
    DateTime OccurredAt,
    IReadOnlyDictionary<string, JsonElement>? Details);
