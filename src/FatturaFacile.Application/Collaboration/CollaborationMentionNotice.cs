// <copyright file="CollaborationMentionNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>What a mentioned member is told.</summary>
/// <param name="CommentId">The comment.</param>
/// <param name="RecipientIds">The mentioned members; never the author.</param>
/// <param name="RecordType">The record type key.</param>
/// <param name="RecordId">The record.</param>
/// <param name="RecordTitle">The title of the record.</param>
/// <param name="Path">The frontend route of the record.</param>
/// <param name="AuthorId">The author of the comment.</param>
/// <param name="Body">The text of the comment.</param>
public sealed record CollaborationMentionNotice(
    Guid CommentId,
    IReadOnlyList<Guid> RecipientIds,
    string RecordType,
    Guid RecordId,
    string RecordTitle,
    string Path,
    Guid AuthorId,
    string Body);
