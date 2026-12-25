// <copyright file="SectionalDocumentSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>A numbering sequence of a branch for one document type and fiscal year (table "sectional_document_sequences").</summary>
public sealed class SectionalDocumentSequence : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the branch.</summary>
    public Guid BranchId { get; set; }

    /// <summary>Gets or sets the separate VAT activity of art. 36 DPR 633/72.</summary>
    public Guid? SeparateVatActivityArt36Id { get; set; }

    /// <summary>Gets or sets the document type, one of <see cref="SequenceDocumentTypes"/>.</summary>
    public string DocumentType { get; set; } = SequenceDocumentTypes.SalesInvoice;

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the pattern of the number, with the placeholders in double braces.</summary>
    public string PrefixPattern { get; set; } = string.Empty;

    /// <summary>Gets or sets the digits of the progressive number.</summary>
    public int PaddingLength { get; set; } = 4;

    /// <summary>Gets or sets the last progressive number issued; it guards against concurrent allocations.</summary>
    public int CurrentLastNumber { get; set; }

    /// <summary>Gets or sets the date of the newest document issued.</summary>
    public DateOnly? LastIssuedDocumentDate { get; set; }

    /// <summary>Gets or sets a value indicating whether a document cannot be dated before the newest one.</summary>
    public bool StrictChronologicalLock { get; set; } = true;

    /// <summary>Gets or sets the SDI series of an Italian sequence.</summary>
    public string? SdiSeriesCode { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
