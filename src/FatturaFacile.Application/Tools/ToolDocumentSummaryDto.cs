// <copyright file="ToolDocumentSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools;

/// <summary>A draft in the list, without its content.</summary>
public class ToolDocumentSummaryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tool.</summary>
    public string Tool { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the version of the payload shape.</summary>
    public int SchemaVersion { get; init; }

    /// <summary>Gets the version of the draft, sent back to update it.</summary>
    public int LockVersion { get; init; }

    /// <summary>Gets when the draft was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the draft was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
