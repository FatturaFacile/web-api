// <copyright file="GovRisk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>
/// A risk of the register (table "gov_risks"), scored likelihood x impact on a 1-5 scale. The inherent score is the risk
/// before controls, the residual score the risk left after treatment.
/// </summary>
public sealed class GovRisk : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Maximum length of the title.</summary>
    public const int TitleMaxLength = 190;

    /// <summary>Maximum length of the long texts.</summary>
    public const int TextMaxLength = 4000;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the progressive code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the inherent likelihood.</summary>
    public int Likelihood { get; set; }

    /// <summary>Gets or sets the inherent impact.</summary>
    public int Impact { get; set; }

    /// <summary>Gets or sets likelihood times impact.</summary>
    public int InherentScore { get; set; }

    /// <summary>Gets or sets the likelihood after treatment.</summary>
    public int? ResidualLikelihood { get; set; }

    /// <summary>Gets or sets the impact after treatment.</summary>
    public int? ResidualImpact { get; set; }

    /// <summary>Gets or sets the score after treatment.</summary>
    public int? ResidualScore { get; set; }

    /// <summary>Gets or sets the treatment.</summary>
    public string? Treatment { get; set; }

    /// <summary>Gets or sets the notes of the treatment.</summary>
    public string? TreatmentNotes { get; set; }

    /// <summary>Gets or sets the member who owns the risk.</summary>
    public Guid? OwnerId { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = GovRiskStatuses.Identified;

    /// <summary>Gets or sets the date of the next review.</summary>
    public DateOnly? NextReviewDate { get; set; }

    /// <summary>Gets or sets when it was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
