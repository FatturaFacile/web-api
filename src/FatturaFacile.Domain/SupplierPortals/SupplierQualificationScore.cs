// <copyright file="SupplierQualificationScore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The score of one criterion in an assessment.</summary>
public sealed class SupplierQualificationScore : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the assessment.</summary>
    public Guid AssessmentId { get; set; }

    /// <summary>Gets or sets the criterion.</summary>
    public Guid CriterionId { get; set; }

    /// <summary>Gets or sets the score.</summary>
    public decimal Score { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
