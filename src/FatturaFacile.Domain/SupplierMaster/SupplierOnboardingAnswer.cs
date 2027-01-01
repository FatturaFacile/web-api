// <copyright file="SupplierOnboardingAnswer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierMaster;

/// <summary>An answer of an onboarding questionnaire ("supplier_onboarding_answers").</summary>
public sealed class SupplierOnboardingAnswer : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the onboarding.</summary>
    public Guid OnboardingId { get; set; }

    /// <summary>Gets or sets the question of the built-in catalogue.</summary>
    public Guid QuestionId { get; set; }

    /// <summary>Gets or sets the answer as a JSON array.</summary>
    public string? Value { get; set; }

    /// <summary>Gets or sets the evidence file.</summary>
    public Guid? EvidenceAttachmentId { get; set; }

    /// <summary>Gets or sets the score from 0 to 100.</summary>
    public decimal? Score { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
