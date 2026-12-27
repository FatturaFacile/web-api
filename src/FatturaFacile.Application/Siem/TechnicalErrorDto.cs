// <copyright file="TechnicalErrorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>A sanitized technical error.</summary>
public sealed record TechnicalErrorDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the trace.</summary>
    public string? TraceId { get; init; }

    /// <summary>Gets the span.</summary>
    public string? SpanId { get; init; }

    /// <summary>Gets the component.</summary>
    public string ServiceComponent { get; init; } = string.Empty;

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the exception type.</summary>
    public string? ExceptionClass { get; init; }

    /// <summary>Gets the message.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>Gets the stack trace.</summary>
    public string? StackTraceSanitized { get; init; }

    /// <summary>Gets the route.</summary>
    public string? RequestRoute { get; init; }

    /// <summary>Gets the status.</summary>
    public int? HttpStatusCode { get; init; }

    /// <summary>Gets the context.</summary>
    public System.Text.Json.JsonElement ContextSanitized { get; init; }

    /// <summary>Gets the instant.</summary>
    public DateTime OccurredAt { get; init; }
}
