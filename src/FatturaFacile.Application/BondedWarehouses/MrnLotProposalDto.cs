// <copyright file="MrnLotProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// An MRN lot proposal.
/// </summary>
public sealed class MrnLotProposalDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the customs declaration.</summary>
    public Guid CustomsDeclarationId { get; set; }

    /// <summary>Gets or sets the declaration item.</summary>
    public Guid CustomsDeclarationItemId { get; set; }

    /// <summary>Gets or sets the trigger.</summary>
    public string Trigger { get; set; } = string.Empty;

    /// <summary>Gets or sets the MRN.</summary>
    public string MrnNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the item number.</summary>
    public int MrnItemNumber { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the TARIC code.</summary>
    public string TaricHsCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of origin.</summary>
    public string? CountryOfOrigin { get; set; }

    /// <summary>Gets or sets the suggested quantity.</summary>
    [FixedScaleDecimal(4)]
    public decimal? SuggestedQuantity { get; set; }

    /// <summary>Gets or sets the net weight.</summary>
    [FixedScaleDecimal(3)]
    public decimal NetWeightKg { get; set; }

    /// <summary>Gets or sets the gross weight.</summary>
    [FixedScaleDecimal(3)]
    public decimal GrossWeightKg { get; set; }

    /// <summary>Gets or sets the customs value.</summary>
    [FixedScaleDecimal(2)]
    public decimal CustomsStatisticalValue { get; set; }

    /// <summary>Gets or sets the duty rate.</summary>
    [FixedScaleDecimal(4)]
    public decimal? DutyRatePercent { get; set; }

    /// <summary>Gets or sets the entry date.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the suggested authorization.</summary>
    public Guid? SuggestedAuthorizationId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the registered lot.</summary>
    public Guid? BondedMrnLotId { get; set; }

    /// <summary>Gets or sets the failure or rejection reason.</summary>
    public string? FailureReason { get; set; }

    /// <summary>Gets or sets the creation time.</summary>
    public DateTime? CreatedAt { get; set; }
}
