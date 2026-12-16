// <copyright file="RunAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The share of a sender that goes to one receiver (Laravel "RunResource" "allocations").</summary>
public sealed record RunAllocationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position of the step.</summary>
    public int StepOrder { get; init; }

    /// <summary>Gets the sending center.</summary>
    public Guid SourceCenterId { get; init; }

    /// <summary>Gets the receiving center.</summary>
    public Guid TargetCenterId { get; init; }

    /// <summary>Gets the driver type.</summary>
    public string DriverType { get; init; } = string.Empty;

    /// <summary>Gets the driver value of the receiver.</summary>
    public decimal DriverValue { get; init; }

    /// <summary>Gets the sum of the driver values of the receivers.</summary>
    public decimal DriverTotal { get; init; }

    /// <summary>Gets the share of the receiver, with 8 decimals.</summary>
    public decimal ShareRatio { get; init; }

    /// <summary>Gets the amount that goes to the receiver.</summary>
    public decimal AllocatedAmount { get; init; }

    /// <summary>Gets what the Largest Remainder split added to or took from the exact share.</summary>
    public decimal RoundingAdjustment { get; init; }

    /// <summary>Gets the entry that posted the allocation, once the run is consolidated.</summary>
    public Guid? AnalyticalEntryId { get; init; }
}
