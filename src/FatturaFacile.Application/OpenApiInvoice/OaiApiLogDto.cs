// <copyright file="OaiApiLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>One recorded call.</summary>
public sealed record OaiApiLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the method.</summary>
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets the path.</summary>
    public string Path { get; init; } = string.Empty;

    /// <summary>Gets the environment.</summary>
    public string Environment { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public int? StatusCode { get; init; }

    /// <summary>Gets a value indicating whether the call succeeded.</summary>
    public bool Success { get; init; }

    /// <summary>Gets the attempts.</summary>
    public int Attempts { get; init; }

    /// <summary>Gets the duration.</summary>
    public int DurationMs { get; init; }

    /// <summary>Gets the request summary.</summary>
    public JsonElement? RequestSummary { get; init; }

    /// <summary>Gets the response summary.</summary>
    public JsonElement? ResponseSummary { get; init; }

    /// <summary>Gets the error.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime? CreatedAt { get; init; }
}
