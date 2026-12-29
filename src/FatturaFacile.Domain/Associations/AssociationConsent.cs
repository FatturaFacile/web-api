// <copyright file="AssociationConsent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A consent given for a purpose of a processing activity ("assoc_consents"), with the protected proof of how it was
/// collected and the version of the text shown. Only the withdrawal is ever written afterwards.
/// </summary>
public sealed class AssociationConsent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The ways a consent can be collected.</summary>
    public static readonly IReadOnlyList<string> Methods = ["online_form", "paper_form", "email", "member_area", "other"];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid? MemberId { get; set; }

    /// <summary>Gets or sets the contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the processing activity.</summary>
    public Guid ActivityId { get; set; }

    /// <summary>Gets or sets the purpose.</summary>
    public string Purpose { get; set; } = string.Empty;

    /// <summary>Gets or sets how it was collected.</summary>
    public string Method { get; set; } = string.Empty;

    /// <summary>Gets or sets the version of the text shown.</summary>
    public string TextVersion { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected proof.</summary>
    public string ProofProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the plain proof.</summary>
    public string ProofHash { get; set; } = string.Empty;

    /// <summary>Gets or sets when it was given.</summary>
    public DateTime GivenAt { get; set; }

    /// <summary>Gets or sets when it was withdrawn.</summary>
    public DateTime? WithdrawnAt { get; set; }

    /// <summary>Gets or sets the user who recorded it.</summary>
    public Guid? RecordedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
