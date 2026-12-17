// <copyright file="ChangeOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Plm;

/// <summary>An engineering change request, order and notice.</summary>
public sealed class ChangeOrder : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique per company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the reason of the request.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the change type.</summary>
    public string ChangeType { get; set; } = "design";

    /// <summary>Gets or sets the priority.</summary>
    public string Priority { get; set; } = "normal";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ChangeOrderVocabulary.Draft;

    /// <summary>Gets or sets the workflow stage.</summary>
    public string WorkflowStage { get; set; } = ChangeOrderVocabulary.StageDraft;

    /// <summary>Gets or sets the change reason category.</summary>
    public string ChangeReason { get; set; } = ChangeOrderVocabulary.CostReduction;

    /// <summary>Gets or sets a value indicating whether the cutover is immediate for safety.</summary>
    public bool IsSafetyImmediateCutover { get; set; }

    /// <summary>Gets or sets what happens to the existing stock.</summary>
    public string ExistingStockDispositionRule { get; set; } = ChangeOrderVocabulary.UseUpStock;

    /// <summary>Gets or sets the free text describing when the change applies.</summary>
    public string? EffectiveDateOrLotCutover { get; set; }

    /// <summary>Gets or sets the first lot or serial with the change.</summary>
    public string? LotSerialCutoverCode { get; set; }

    /// <summary>Gets or sets the number of the change notice.</summary>
    public string? EcnNumber { get; set; }

    /// <summary>Gets or sets the time of the notice.</summary>
    public DateTime? EcnReleasedAt { get; set; }

    /// <summary>Gets or sets the result of the cutover as JSON.</summary>
    public string? CutoverSummaryJson { get; set; }

    /// <summary>Gets or sets the requester.</summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>Gets or sets the effective date.</summary>
    public DateOnly? EffectiveDate { get; set; }

    /// <summary>Gets or sets the time of the submission.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the time of the approval or rejection.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the time of the implementation.</summary>
    public DateTime? ImplementedAt { get; set; }

    /// <summary>Gets or sets the reason of a rejection.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets a value indicating whether the old revision must be blocked at once.</summary>
    public bool RequiresImmediateCutover =>
        IsSafetyImmediateCutover || string.Equals(ChangeReason, ChangeOrderVocabulary.SafetyFix, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
