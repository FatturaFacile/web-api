// <copyright file="DmsDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A document of the document manager.</summary>
public sealed record DmsDocumentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the folder.</summary>
    public Guid? FolderId { get; init; }

    /// <summary>Gets the name of the folder.</summary>
    public string? FolderName { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the type of the document.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the number of the current version.</summary>
    public int CurrentVersion { get; init; }

    /// <summary>Gets a value indicating whether the document is confidential.</summary>
    public bool IsConfidential { get; init; }

    /// <summary>Gets where the document came from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the signature data; empty until the signatures arrive.</summary>
    public JsonNode? Signature { get; init; }

    /// <summary>Gets the search snippet; empty outside a search.</summary>
    public string? Snippet { get; init; }

    /// <summary>Gets the labels of the linked records; empty until links exist.</summary>
    public IReadOnlyList<string>? LinkLabels { get; init; }

    /// <summary>Gets the roles allowed to see the document.</summary>
    public IReadOnlyList<string> AccessRoles { get; init; } = [];

    /// <summary>Gets the free metadata.</summary>
    public JsonNode Metadata { get; init; } = new JsonObject();

    /// <summary>Gets the retention policy.</summary>
    public Guid? RetentionPolicyId { get; init; }

    /// <summary>Gets the day until which the document must be kept.</summary>
    public DateOnly? RetentionUntil { get; init; }

    /// <summary>Gets a value indicating whether a legal hold freezes the document.</summary>
    public bool LegalHold { get; init; }

    /// <summary>Gets why the legal hold was placed.</summary>
    public string? LegalHoldReason { get; init; }

    /// <summary>Gets a value indicating whether somebody holds the lock of the document.</summary>
    public bool IsCheckedOut { get; init; }

    /// <summary>Gets who checked the document out.</summary>
    public Guid? CheckedOutBy { get; init; }

    /// <summary>Gets when the document was checked out.</summary>
    public DateTime? CheckedOutAt { get; init; }

    /// <summary>Gets when the lock expires.</summary>
    public DateTime? LockExpiresAt { get; init; }

    /// <summary>Gets the note of the check-out.</summary>
    public string? CheckoutNote { get; init; }

    /// <summary>Gets the tags.</summary>
    public IReadOnlyList<DmsTagDto> Tags { get; init; } = [];

    /// <summary>Gets the links to other records.</summary>
    public IReadOnlyList<DmsLinkDto> Links { get; init; } = [];

    /// <summary>Gets the current version; empty in lists.</summary>
    public DmsDocumentVersionDto? LatestVersion { get; init; }

    /// <summary>Gets every version, newest first; empty in lists.</summary>
    public IReadOnlyList<DmsDocumentVersionDto>? Versions { get; init; }

    /// <summary>Gets when the document was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the document was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
