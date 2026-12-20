// <copyright file="PreservationPackage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>A set of documents kept together: it is closed with a manifest and a hash, kept for a number of years and disposed of when the time is over.</summary>
public sealed class PreservationPackage : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the class of document, one of <see cref="PreservationDocumentClasses"/>.</summary>
    public string DocumentClass { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the state, one of <see cref="PreservationPackageStatuses"/>.</summary>
    public string Status { get; set; } = PreservationPackageStatuses.Open;

    /// <summary>Gets or sets the first day the documents cover.</summary>
    public DateOnly? PeriodFrom { get; set; }

    /// <summary>Gets or sets the last day the documents cover.</summary>
    public DateOnly? PeriodTo { get; set; }

    /// <summary>Gets or sets how many documents the package holds.</summary>
    public int ItemsCount { get; set; }

    /// <summary>Gets or sets the size of the documents, in bytes.</summary>
    public long TotalBytes { get; set; }

    /// <summary>Gets or sets how many years the package is kept.</summary>
    public int? RetentionYears { get; set; }

    /// <summary>Gets or sets where the retention comes from.</summary>
    public string? RetentionSource { get; set; }

    /// <summary>Gets or sets the day the retention ends.</summary>
    public DateOnly? RetentionUntil { get; set; }

    /// <summary>Gets or sets the manifest of the closed package, as JSON.</summary>
    public string? ManifestJson { get; set; }

    /// <summary>Gets or sets the hash of the closed package.</summary>
    public string? PackageHash { get; set; }

    /// <summary>Gets or sets when the package was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets who closed the package.</summary>
    public Guid? ClosedBy { get; set; }

    /// <summary>Gets or sets the provider of the time stamp.</summary>
    public string? TimestampProvider { get; set; }

    /// <summary>Gets or sets the time stamp token.</summary>
    public string? TimestampToken { get; set; }

    /// <summary>Gets or sets a value indicating whether the time stamp comes from a qualified provider.</summary>
    public bool TimestampQualified { get; set; }

    /// <summary>Gets or sets when the package was time stamped.</summary>
    public DateTime? TimestampedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
