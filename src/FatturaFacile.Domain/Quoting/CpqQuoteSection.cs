// <copyright file="CpqQuoteSection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// A titled section of an interactive quote, with its own discount (table "cpq_quote_sections").
/// </summary>
/// <param name="quoteId">The owning quote revision.</param>
/// <param name="title">The title.</param>
public sealed class CpqQuoteSection(Guid quoteId, string title) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the title.</summary>
    public const int TitleMaxLength = 190;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the owning quote revision.</summary>
    public Guid QuoteId { get; } = quoteId;

    /// <summary>Gets the section of the first revision this one descends from, to match sections between revisions.</summary>
    public Guid? OriginId { get; private set; }

    /// <summary>Gets the title.</summary>
    public string Title { get; } = CatalogText.Required(title, TitleMaxLength, nameof(title));

    /// <summary>Gets the description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets a value indicating whether the section starts a new page.</summary>
    public bool PageBreakBefore { get; private set; }

    /// <summary>Gets the discount of the section in percent.</summary>
    public decimal DiscountPercent { get; private set; }

    /// <summary>Gets the position of the section.</summary>
    public int SortOrder { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the lineage of the section.
    /// </summary>
    /// <param name="originId">The section of the first revision, or <see langword="null"/> for the section itself.</param>
    public void SetOrigin(Guid? originId) => OriginId = originId;

    /// <summary>
    /// Sets the content of the section.
    /// </summary>
    /// <param name="description">The description.</param>
    /// <param name="pageBreakBefore">Whether the section starts a new page.</param>
    /// <param name="discountPercent">The discount in percent.</param>
    public void SetContent(string? description, bool pageBreakBefore, decimal discountPercent)
    {
        Description = description;
        PageBreakBefore = pageBreakBefore;
        DiscountPercent = discountPercent;
    }

    /// <summary>
    /// Moves the section.
    /// </summary>
    /// <param name="sortOrder">The position.</param>
    public void MoveTo(int sortOrder) => SortOrder = sortOrder;
}
