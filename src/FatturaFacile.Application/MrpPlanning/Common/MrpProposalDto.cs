// <copyright file="MrpProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>A proposal.</summary>
public sealed record MrpProposalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the run.</summary>
    public Guid MrpRunId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the bill of materials.</summary>
    public Guid? BomVersionId { get; init; }

    /// <summary>Gets the work center.</summary>
    public Guid? WorkCenterId { get; init; }

    /// <summary>Gets the low-level code.</summary>
    public int LowLevelCode { get; init; }

    /// <summary>Gets the type.</summary>
    public string ProposalType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the gross requirement.</summary>
    public decimal GrossRequirementQty { get; init; }

    /// <summary>Gets the projected stock.</summary>
    public decimal ProjectedOnHandQty { get; init; }

    /// <summary>Gets the net requirement.</summary>
    public decimal NetRequirementQty { get; init; }

    /// <summary>Gets the required quantity.</summary>
    public decimal RequiredQty { get; init; }

    /// <summary>Gets the suggested quantity.</summary>
    public decimal SuggestedOrderQty { get; init; }

    /// <summary>Gets the need date.</summary>
    public DateOnly NeedByDate { get; init; }

    /// <summary>Gets the release date.</summary>
    public DateOnly ReleaseOrderByDate { get; init; }

    /// <summary>Gets the planned start.</summary>
    public DateTime? PlannedStartAt { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateTime? PlannedEndAt { get; init; }

    /// <summary>Gets the covered demand.</summary>
    public IReadOnlyList<MrpPeg> PeggedDemandSourceIds { get; init; } = [];

    /// <summary>Gets the exceptions.</summary>
    public IReadOnlyList<string> ExceptionMessages { get; init; } = [];

    /// <summary>Gets the open supply.</summary>
    public string? SupplyReference { get; init; }

    /// <summary>Gets the released document type.</summary>
    public string? FirmReferenceType { get; init; }

    /// <summary>Gets the released document.</summary>
    public Guid? FirmReferenceId { get; init; }

    /// <summary>Gets the firming time.</summary>
    public DateTime? FirmedAt { get; init; }

    /// <summary>Gets the release time.</summary>
    public DateTime? ReleasedAt { get; init; }
}
