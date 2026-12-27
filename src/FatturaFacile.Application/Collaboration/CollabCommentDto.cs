// <copyright file="CollabCommentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>A comment with its author and what the member may do with it.</summary>
public sealed record CollabCommentDto
{
    /// <summary>Gets the comment.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the record type key.</summary>
    public string RecordType { get; init; } = string.Empty;

    /// <summary>Gets the record.</summary>
    public Guid RecordId { get; init; }

    /// <summary>Gets the text.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets the mentioned members.</summary>
    public IReadOnlyList<Guid> Mentions { get; init; } = [];

    /// <summary>Gets the author.</summary>
    public CollaborationPersonDto? Author { get; init; }

    /// <summary>Gets a value indicating whether the member may edit it.</summary>
    public bool CanEdit { get; init; }

    /// <summary>Gets a value indicating whether the member may delete it.</summary>
    public bool CanDelete { get; init; }

    /// <summary>Gets when the text was last changed.</summary>
    public DateTime? EditedAt { get; init; }

    /// <summary>Gets when it was written.</summary>
    public DateTime? CreatedAt { get; init; }
}
