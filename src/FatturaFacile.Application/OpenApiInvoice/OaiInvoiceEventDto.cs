// <copyright file="OaiInvoiceEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>One entry of the status timeline of an invoice.</summary>
public sealed record OaiInvoiceEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the state.</summary>
    public string? State { get; init; }

    /// <summary>Gets the status of the exchange.</summary>
    public string? ExternalStatus { get; init; }

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the redacted answer.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime OccurredAt { get; init; }
}
