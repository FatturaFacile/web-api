// <copyright file="SupplierQualificationAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>An assessment of a supplier against the checklist.</summary>
public sealed class SupplierQualificationAssessment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the onboarding it belongs to.</summary>
    public Guid? OnboardingId { get; set; }

    /// <summary>Gets or sets the status: draft or completed.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the weighted score from 0 to 100.</summary>
    public decimal? TotalScore { get; set; }

    /// <summary>Gets or sets the band: A, B or C.</summary>
    public string? Band { get; set; }

    /// <summary>Gets or sets the outcome: qualified, conditional or not_qualified.</summary>
    public string? Outcome { get; set; }

    /// <summary>Gets or sets the assessor.</summary>
    public Guid? AssessedBy { get; set; }

    /// <summary>Gets or sets the completion time.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
