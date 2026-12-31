// <copyright file="EventSerialization.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// The wire format of the events: snake_case JSON. Readers ignore members they do not know, so a publisher may run a
/// newer build than a consumer; a missing required member is an error.
/// </summary>
public static class EventSerialization
{
    /// <summary>Gets the serializer options.</summary>
    public static JsonSerializerOptions Options { get; } = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Serializes an event with all the members of its contract.</summary>
    /// <param name="domainEvent">The event.</param>
    /// <returns>The JSON.</returns>
    public static string Serialize(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        return JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), Options);
    }
}
