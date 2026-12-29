// <copyright file="ChildcareNote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>An observation about a child on a day (table "cc_notes"). The text is stored encrypted.</summary>
public sealed class ChildcareNote : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the child.</summary>
    public Guid ChildId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly Date { get; set; }

    /// <summary>Gets or sets the category (see <see cref="ChildcareVocabulary.NoteCategories"/>).</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted text.</summary>
    public string BodyProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the family sees the note.</summary>
    public bool VisibleToFamily { get; set; }

    /// <summary>Gets or sets the author.</summary>
    public Guid? AuthorId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
