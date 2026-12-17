// <copyright file="NonconformityEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>One entry of the activity timeline.</summary>
public sealed record NonconformityEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the event.</summary>
    public string Event { get; init; } = string.Empty;

    /// <summary>Gets the status before.</summary>
    public string? FromStatus { get; init; }

    /// <summary>Gets the status after.</summary>
    public string? ToStatus { get; init; }

    /// <summary>Gets the actor.</summary>
    public Guid? ActorId { get; init; }

    /// <summary>Gets the details.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets the instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
