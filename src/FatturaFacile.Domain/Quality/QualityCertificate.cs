// <copyright file="QualityCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>An EN 10204 certificate generated for a released inspection.</summary>
public sealed class QualityCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the inspection.</summary>
    public Guid InspectionId { get; set; }

    /// <summary>Gets or sets the EN 10204 type, 2.1 or 3.1.</summary>
    public string CertificateType { get; set; } = string.Empty;

    /// <summary>Gets or sets the language of the document.</summary>
    public string Locale { get; set; } = string.Empty;

    /// <summary>Gets or sets the path of the file in the store.</summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the size of the file.</summary>
    public long FileSize { get; set; }

    /// <summary>Gets or sets the delivery note it goes with.</summary>
    public Guid? DeliveryNoteId { get; set; }

    /// <summary>Gets or sets the user who generated it.</summary>
    public Guid? GeneratedBy { get; set; }

    /// <summary>Gets or sets the time of generation.</summary>
    public DateTime GeneratedAt { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
