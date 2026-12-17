// <copyright file="QualityCapaAction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A corrective or preventive action (table "qms_capa_actions"). The closure rules of the non-conformities read it.</summary>
public sealed class QualityCapaAction : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the non-conformity, if any.</summary>
    public Guid? NonconformityId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the type (corrective or preventive).</summary>
    public string Type { get; set; } = QualityVocabulary.Corrective;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the owner.</summary>
    public Guid OwnerId { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityVocabulary.Open;

    /// <summary>Gets or sets when it was implemented.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets who implemented it.</summary>
    public Guid? CompletedBy { get; set; }

    /// <summary>Gets or sets when its effectiveness is to be checked.</summary>
    public DateOnly? EffectivenessCheckDueDate { get; set; }

    /// <summary>Gets or sets when its effectiveness was checked.</summary>
    public DateTime? EffectivenessCheckedAt { get; set; }

    /// <summary>Gets or sets who checked it.</summary>
    public Guid? EffectivenessCheckedBy { get; set; }

    /// <summary>Gets or sets the outcome of the check.</summary>
    public string? EffectivenessResult { get; set; }

    /// <summary>Gets or sets the notes of the check.</summary>
    public string? EffectivenessNotes { get; set; }

    /// <summary>Gets or sets the root cause analysis.</summary>
    public Guid? RootCauseAnalysisId { get; set; }

    /// <summary>Gets or sets the ineffective action this one follows.</summary>
    public Guid? FollowUpOfId { get; set; }

    /// <summary>Gets or sets the implementation notes.</summary>
    public string? ImplementationNotes { get; set; }

    /// <summary>Gets or sets the verification criteria.</summary>
    public string? VerificationCriteria { get; set; }

    /// <summary>Gets or sets the days between implementation and check.</summary>
    public int? VerificationDelayDays { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
