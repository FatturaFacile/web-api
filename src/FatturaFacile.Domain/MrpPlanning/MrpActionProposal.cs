// <copyright file="MrpActionProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>A planned order or a reschedule advice of a run.</summary>
public sealed class MrpActionProposal : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public int LockVersion { get; set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the catalog product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the bill of materials.</summary>
    public Guid? BomId { get; set; }

    /// <summary>Gets or sets the work center of the first operation.</summary>
    public Guid? WorkCenterId { get; set; }

    /// <summary>Gets or sets the low-level code.</summary>
    public int LowLevelCode { get; set; }

    /// <summary>Gets or sets the proposal type.</summary>
    public string ProposalType { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = MrpVocabulary.Proposed;

    /// <summary>Gets or sets the gross requirement.</summary>
    public decimal GrossRequirementQty { get; set; }

    /// <summary>Gets or sets the projected stock before the order.</summary>
    public decimal ProjectedOnHandQty { get; set; }

    /// <summary>Gets or sets the net requirement.</summary>
    public decimal NetRequirementQty { get; set; }

    /// <summary>Gets or sets the required quantity.</summary>
    public decimal RequiredQty { get; set; }

    /// <summary>Gets or sets the lot-sized quantity.</summary>
    public decimal SuggestedOrderQty { get; set; }

    /// <summary>Gets or sets the need date.</summary>
    public DateOnly NeedByDate { get; set; }

    /// <summary>Gets or sets the latest release date.</summary>
    public DateOnly ReleaseOrderByDate { get; set; }

    /// <summary>Gets or sets the planned start.</summary>
    public DateTime? PlannedStartAt { get; set; }

    /// <summary>Gets or sets the planned end.</summary>
    public DateTime? PlannedEndAt { get; set; }

    /// <summary>Gets or sets the demand covered.</summary>
    public IList<MrpPeg> Pegging { get; set; } = [];

    /// <summary>Gets or sets the exception codes, stored between pipes.</summary>
    public string ExceptionFlags { get; set; } = string.Empty;

    /// <summary>Gets or sets the open supply an advice is about.</summary>
    public string? SupplyReference { get; set; }

    /// <summary>Gets or sets the type of the released document.</summary>
    public string? FirmReferenceType { get; set; }

    /// <summary>Gets or sets the released document.</summary>
    public Guid? FirmReferenceId { get; set; }

    /// <summary>Gets or sets the firming time.</summary>
    public DateTime? FirmedAt { get; set; }

    /// <summary>Gets or sets the release time.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>Gets the exception codes.</summary>
    /// <returns>The codes in the order they were raised.</returns>
    public IReadOnlyList<string> ExceptionCodes() => ExceptionFlags.Split('|', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>Replaces the exception codes.</summary>
    /// <param name="codes">The codes; duplicates are dropped.</param>
    public void SetExceptionCodes(IEnumerable<string> codes)
    {
        var distinct = codes.Distinct(StringComparer.Ordinal).ToList();
        ExceptionFlags = distinct.Count == 0 ? string.Empty : "|" + string.Join('|', distinct) + "|";
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
