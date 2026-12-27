// <copyright file="CollaborationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The refusals of the collaboration endpoints.</summary>
public static class CollaborationErrors
{
    /// <summary>The record type is not registered.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownType() => new("collaboration_unknown_type", "Unknown record type.", parameters: null);

    /// <summary>The company has no such record.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException RecordNotFound() => new("collaboration_record_not_found", "Record not found in the active company.", parameters: null);

    /// <summary>The company has no such comment.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CommentNotFound() => new("collaboration_comment_not_found", "Comment not found.", parameters: null);

    /// <summary>The company has no such tag.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TagNotFound() => new("collaboration_tag_not_found", "Tag not found.", parameters: null);

    /// <summary>Another tag of the company has the name.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException DuplicateTagName() => new("collaboration_duplicate_tag", "name", "A tag with this name already exists.");

    /// <summary>The tag to attach is not one of the company.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownTag() => new("collaboration_unknown_tag", "tag_id", "The tag does not exist.");

    /// <summary>The role may not read the module of the record.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException RecordForbidden() => new("collaboration_record_forbidden", "Your role does not allow reading this kind of record.");

    /// <summary>Only the author edits a comment.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException CommentNotEditable() => new("collaboration_comment_not_editable", "Only the author may edit a comment.");

    /// <summary>Only the author, an owner or an administrator deletes a comment.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException CommentNotDeletable() => new("collaboration_comment_not_deletable", "You may not delete this comment.");

    /// <summary>A mention names someone who is not a member.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownMention() => new("collaboration_unknown_mention", "mentions", "A mentioned user is not a member of the company.");
}
