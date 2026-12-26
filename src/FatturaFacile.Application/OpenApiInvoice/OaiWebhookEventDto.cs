// <copyright file="OaiWebhookEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A received callback.</summary>
public sealed record OaiWebhookEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the event name.</summary>
    public string Event { get; init; } = string.Empty;

    /// <summary>Gets the kind of record.</summary>
    public string Resource { get; init; } = string.Empty;

    /// <summary>Gets the identifier of the record at the service.</summary>
    public string? RemoteId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the number of processing attempts.</summary>
    public int Attempts { get; init; }

    /// <summary>Gets the body without credentials.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets the error of the last attempt.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets when it arrived.</summary>
    public DateTime ReceivedAt { get; init; }

    /// <summary>Gets when it was applied.</summary>
    public DateTime? ProcessedAt { get; init; }
}
