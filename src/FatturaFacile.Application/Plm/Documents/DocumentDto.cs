// <copyright file="DocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Plm.Revisions;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>A technical document with its versions.</summary>
public sealed record DocumentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item summary.</summary>
    public RevisionItemDto? Item { get; init; }

    /// <summary>Gets the revision.</summary>
    public Guid? RevisionId { get; init; }

    /// <summary>Gets the revision summary.</summary>
    public DocumentRevisionDto? Revision { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the current version number.</summary>
    public int CurrentVersion { get; init; }

    /// <summary>Gets the approver of the last decision.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets the time of the last decision.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the comment of the last decision.</summary>
    public string? DecisionComment { get; init; }

    /// <summary>Gets the audit trail.</summary>
    public JsonElement AuditTrail { get; init; }

    /// <summary>Gets the versions, the latest first. Empty in lists.</summary>
    public IReadOnlyList<DocumentVersionDto> Versions { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
