// <copyright file="SupplierOnboarding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierMaster;

/// <summary>A qualification onboarding of a supplier with its questionnaire ("supplier_onboardings").</summary>
public sealed class SupplierOnboarding : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the questionnaire of the built-in catalogue.</summary>
    public Guid QuestionnaireId { get; set; }

    /// <summary>Gets or sets the status (draft, in_progress, submitted, approved, rejected).</summary>
    public string Status { get; set; } = "draft";

    /// <summary>Gets or sets the checklist as JSON.</summary>
    public string? Checklist { get; set; }

    /// <summary>Gets or sets the pillar scores as JSON.</summary>
    public string? PillarScores { get; set; }

    /// <summary>Gets or sets the overall score.</summary>
    public decimal? OverallScore { get; set; }

    /// <summary>Gets or sets when it was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets who submitted it.</summary>
    public Guid? SubmittedBy { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets who decided it.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets the notes of the decision.</summary>
    public string? DecisionNotes { get; set; }

    /// <summary>Gets or sets the sign-off record as JSON.</summary>
    public string? Signoff { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
