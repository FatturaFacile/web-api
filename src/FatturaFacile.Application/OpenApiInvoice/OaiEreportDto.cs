// <copyright file="OaiEreportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A French e-report or payment notification.</summary>
public sealed record OaiEreportDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the identifier at the service.</summary>
    public string? RemoteId { get; init; }

    /// <summary>Gets the fiscal identifier.</summary>
    public string? FiscalId { get; init; }

    /// <summary>Gets the type code.</summary>
    public string? TypeCode { get; init; }

    /// <summary>Gets the reported document.</summary>
    public string? DocumentId { get; init; }

    /// <summary>Gets the state.</summary>
    public string? State { get; init; }

    /// <summary>Gets the last answer of the service.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets the error code.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the error message.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets when the service last answered.</summary>
    public DateTime? LastSyncedAt { get; init; }

    /// <summary>Gets when the row was created.</summary>
    public DateTime CreatedAt { get; init; }
}
