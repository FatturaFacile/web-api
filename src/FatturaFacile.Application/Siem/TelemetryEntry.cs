// <copyright file="TelemetryEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Siem;

/// <summary>One error span reported by a client or a service (OpenTelemetry compatible).</summary>
public sealed record TelemetryEntry
{
    /// <summary>Gets the W3C trace identifier (32 hexadecimal digits).</summary>
    public string? TraceId { get; init; }

    /// <summary>Gets the W3C span identifier (16 hexadecimal digits).</summary>
    public string? SpanId { get; init; }

    /// <summary>Gets the component.</summary>
    public string? ServiceComponent { get; init; }

    /// <summary>Gets the severity; "Error" when absent.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the exception type.</summary>
    public string? ExceptionClass { get; init; }

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the stack trace.</summary>
    public string? StackTrace { get; init; }

    /// <summary>Gets the request route.</summary>
    public string? RequestRoute { get; init; }

    /// <summary>Gets the HTTP status.</summary>
    public int? HttpStatusCode { get; init; }

    /// <summary>Gets the free context object.</summary>
    public JsonElement? Context { get; init; }

    /// <summary>Gets the instant the error happened (ISO 8601).</summary>
    public string? OccurredAt { get; init; }
}
