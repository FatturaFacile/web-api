// <copyright file="SupplierPortalOnboarding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The portal onboarding of a supplier (distinct from the ESG questionnaire of the supplier master).</summary>
public sealed class SupplierPortalOnboarding : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the IT or CH.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the invitation address.</summary>
    public string? InvitationEmail { get; set; }

    /// <summary>Gets or sets the invitation time.</summary>
    public DateTime? InvitedAt { get; set; }

    /// <summary>Gets or sets the inviting user.</summary>
    public Guid? InvitedBy { get; set; }

    /// <summary>Gets or sets the review start.</summary>
    public DateTime? ReviewStartedAt { get; set; }

    /// <summary>Gets or sets the decision time.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the deciding user.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets the decision notes.</summary>
    public string? DecisionNotes { get; set; }

    /// <summary>Gets or sets the reason of the current status.</summary>
    public string? StatusReason { get; set; }

    /// <summary>Gets or sets the company data the supplier registered, as JSON.</summary>
    public string? Registration { get; set; }

    /// <summary>Gets or sets when the supplier registered its data.</summary>
    public DateTime? RegistrationSubmittedAt { get; set; }

    /// <summary>Gets or sets when the supplier sent its documents for review.</summary>
    public DateTime? DocumentsSubmittedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
