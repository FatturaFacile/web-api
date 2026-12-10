// <copyright file="CpqComment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// A comment on a proposal, by the customer or the company (table "cpq_comments").
/// </summary>
/// <param name="quoteId">The quote revision.</param>
/// <param name="authorType">The author type ("customer" or "user").</param>
/// <param name="body">The text.</param>
public sealed class CpqComment(Guid quoteId, string authorType, string body) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the quote revision.</summary>
    public Guid QuoteId { get; } = quoteId;

    /// <summary>Gets the line the comment is about.</summary>
    public Guid? LineId { get; private set; }

    /// <summary>Gets the author type.</summary>
    public string AuthorType { get; } = authorType;

    /// <summary>Gets the author name.</summary>
    public string? AuthorName { get; private set; }

    /// <summary>Gets the text.</summary>
    public string Body { get; } = body;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets who wrote the comment and what it is about.
    /// </summary>
    /// <param name="authorName">The author name.</param>
    /// <param name="lineId">The line, or <see langword="null"/>.</param>
    public void SetContext(string? authorName, Guid? lineId)
    {
        AuthorName = authorName;
        LineId = lineId;
    }
}
