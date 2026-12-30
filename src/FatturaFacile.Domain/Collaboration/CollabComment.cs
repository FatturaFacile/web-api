// <copyright file="CollabComment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Collaboration;

/// <summary>A comment on a record, with the members it mentions (table "collab_comments").</summary>
public sealed class CollabComment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest record type key.</summary>
    public const int TypeMaxLength = 40;

    /// <summary>The longest text of a comment.</summary>
    public const int BodyMaxLength = 5000;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the key of the record type.</summary>
    public string CommentableType { get; set; } = string.Empty;

    /// <summary>Gets or sets the commented record.</summary>
    public Guid CommentableId { get; set; }

    /// <summary>Gets or sets the author.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the text.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Gets or sets the mentioned members.</summary>
    public IList<Guid> MentionedUserIds { get; set; } = [];

    /// <summary>Gets or sets when the text was last changed.</summary>
    public DateTime? EditedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
