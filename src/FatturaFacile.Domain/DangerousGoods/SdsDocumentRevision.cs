// <copyright file="SdsDocumentRevision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>A revision of the safety data sheet of a product in one language (draft, active or superseded).</summary>
public sealed class SdsDocumentRevision : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The draft status.</summary>
    public const string Draft = "draft";

    /// <summary>The active status.</summary>
    public const string Active = "active";

    /// <summary>The superseded status.</summary>
    public const string Superseded = "superseded";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the version number.</summary>
    public string VersionNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the revision date.</summary>
    public DateOnly RevisionDate { get; set; }

    /// <summary>Gets or sets the effective date.</summary>
    public DateOnly? EffectiveDate { get; set; }

    /// <summary>Gets or sets the language.</summary>
    public string Language { get; set; } = string.Empty;

    /// <summary>Gets or sets the storage path of the PDF.</summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the original file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the file, lower case hexadecimal.</summary>
    public string FileHashSha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the sheet complies with REACH.</summary>
    public bool ReachCompliant { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the sheet complies with the Swiss OPChim.</summary>
    public bool OpchimCompliant { get; set; }

    /// <summary>Gets or sets a value indicating whether the sheet is an extended one.</summary>
    public bool IsExtendedSds { get; set; }

    /// <summary>Gets or sets the change summary.</summary>
    public string? ChangeSummary { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Draft;

    /// <summary>Gets or sets the publisher.</summary>
    public Guid? PublishedByUserId { get; set; }

    /// <summary>Gets or sets the publication instant.</summary>
    public DateTime? PublishedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
