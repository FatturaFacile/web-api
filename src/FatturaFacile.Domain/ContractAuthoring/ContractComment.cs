// <copyright file="ContractComment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// A review comment on a contract document version, optionally anchored to a line (table "contract_comments").
/// </summary>
public sealed class ContractComment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The state of a comment that waits for an answer.</summary>
    public const string OpenStatus = "open";

    /// <summary>The state of a comment that was dealt with.</summary>
    public const string ResolvedStatus = "resolved";

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractComment"/> class.
    /// </summary>
    /// <param name="documentVersionId">The document version.</param>
    /// <param name="authorId">The author, or null.</param>
    /// <param name="lineNumber">The line the comment is anchored to, or null.</param>
    /// <param name="body">The text.</param>
    public ContractComment(Guid documentVersionId, Guid? authorId, int? lineNumber, string body)
    {
        DocumentVersionId = documentVersionId;
        AuthorId = authorId;
        LineNumber = lineNumber;
        Body = CatalogText.Required(body, int.MaxValue, nameof(body));
        Status = OpenStatus;
    }

    /// <summary>Initializes a new instance of the <see cref="ContractComment"/> class for the persistence layer.</summary>
    private ContractComment()
    {
        Body = string.Empty;
        Status = OpenStatus;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the document version.</summary>
    public Guid DocumentVersionId { get; }

    /// <summary>Gets the author.</summary>
    public Guid? AuthorId { get; private set; }

    /// <summary>Gets the line the comment is anchored to.</summary>
    public int? LineNumber { get; private set; }

    /// <summary>Gets the text.</summary>
    public string Body { get; }

    /// <summary>Gets the state: "open" or "resolved".</summary>
    public string Status { get; private set; }

    /// <summary>Gets the user who resolved the comment.</summary>
    public Guid? ResolvedBy { get; private set; }

    /// <summary>Gets when the comment was resolved.</summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <summary>Gets a value indicating whether the comment was resolved.</summary>
    public bool IsResolved => string.Equals(Status, ResolvedStatus, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Marks the comment as resolved.</summary>
    /// <param name="by">The user who resolves it, or null.</param>
    /// <param name="at">When it is resolved.</param>
    public void Resolve(Guid? by, DateTime at)
    {
        Status = ResolvedStatus;
        ResolvedBy = by;
        ResolvedAt = at;
    }
}
