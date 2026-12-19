// <copyright file="DmsExtractionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The fields proposed for one version of a document.</summary>
public sealed record DmsExtractionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid DocumentId { get; init; }

    /// <summary>Gets the version the fields come from.</summary>
    public Guid DocumentVersionId { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the driver that proposed the fields.</summary>
    public string Driver { get; init; } = string.Empty;

    /// <summary>Gets the proposed fields.</summary>
    public JsonNode ProposedFields { get; init; } = new JsonObject();

    /// <summary>Gets the fields a person confirmed.</summary>
    public JsonNode? ConfirmedFields { get; init; }

    /// <summary>Gets why the driver failed.</summary>
    public string? FailureReason { get; init; }

    /// <summary>Gets when a person decided.</summary>
    public DateTime? DecidedAt { get; init; }
}
