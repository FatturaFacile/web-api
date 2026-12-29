// <copyright file="AssociationMedicalCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Medical certificate for a member ("assoc_medical_certificates").
/// </summary>
public sealed class AssociationMedicalCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Non-competitive certificate kind.</summary>
    public const string NonCompetitiveKind = "non_competitive";

    /// <summary>Competitive certificate kind (also covers non-competitive requirements).</summary>
    public const string CompetitiveKind = "competitive";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the optional discipline identifier (null applies to all disciplines).</summary>
    public Guid? DisciplineId { get; set; }

    /// <summary>Gets or sets the certificate kind ("non_competitive" or "competitive").</summary>
    public string Kind { get; set; } = NonCompetitiveKind;

    /// <summary>Gets or sets the optional issue date.</summary>
    public DateOnly? IssuedOn { get; set; }

    /// <summary>Gets or sets the expiration date.</summary>
    public DateOnly ExpiresOn { get; set; }

    /// <summary>Gets or sets the protected physician.</summary>
    public string? PhysicianProtected { get; set; }

    /// <summary>Gets or sets the protected notes.</summary>
    public string? NotesProtected { get; set; }

    /// <summary>Gets or sets the storage disk name.</summary>
    public string? Disk { get; set; }

    /// <summary>Gets or sets the relative storage path.</summary>
    public string? Path { get; set; }

    /// <summary>Gets or sets the original uploaded filename.</summary>
    public string? OriginalName { get; set; }

    /// <summary>Gets or sets the MIME content type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets when the certificate was revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
