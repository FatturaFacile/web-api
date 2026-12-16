// <copyright file="CenterVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>The variances of a production center; positive is unfavorable.</summary>
public sealed record CenterVarianceDto
{
    /// <summary>Gets the center.</summary>
    public Guid CostCenterId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the actual hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the standard hours allowed.</summary>
    public decimal StandardHoursAllowed { get; init; }

    /// <summary>Gets the normal capacity.</summary>
    public decimal CapacityNormalHours { get; init; }

    /// <summary>Gets the actual rate.</summary>
    public decimal ActualHourlyRate { get; init; }

    /// <summary>Gets the standard rate.</summary>
    public decimal StandardHourlyRate { get; init; }

    /// <summary>Gets the spending variance.</summary>
    public decimal PriceVariance { get; init; }

    /// <summary>Gets the efficiency variance.</summary>
    public decimal EfficiencyVariance { get; init; }

    /// <summary>Gets the idle capacity variance.</summary>
    public decimal VolumeAbsorptionVariance { get; init; }

    /// <summary>Gets the sum of the variances.</summary>
    public decimal TotalVariance { get; init; }

    /// <summary>Gets a value indicating whether the total is not unfavorable.</summary>
    public bool Favorable { get; init; }
}
