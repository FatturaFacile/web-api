// <copyright file="EbillHubEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>An event of the trail of a transmission.</summary>
/// <param name="EventType">The type.</param>
/// <param name="OccurredAt">When it happened.</param>
/// <param name="Payload">The data of the event.</param>
public sealed record EbillHubEventDto(string EventType, DateTime OccurredAt, IReadOnlyDictionary<string, JsonElement>? Payload);
