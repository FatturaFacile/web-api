// <copyright file="CorridorIndicatorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>One profit level indicator of an agreement.</summary>
public sealed record CorridorIndicatorDto
{
    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the indicator.</summary>
    public string Indicator { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is the indicator of the method of the agreement.</summary>
    public bool Primary { get; init; }

    /// <summary>Gets the matching study.</summary>
    public CorridorStudyDto? Corridor { get; init; }

    /// <summary>Gets the position year to date.</summary>
    public CorridorPositionDto Ytd { get; init; } = null!;

    /// <summary>Gets the position projected to the full year.</summary>
    public CorridorPositionDto Projected { get; init; } = null!;

    /// <summary>Gets the adjustment to the median.</summary>
    public CorridorAdjustmentDto? Adjustment { get; init; }
}
