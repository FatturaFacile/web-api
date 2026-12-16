// <copyright file="RunStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The trace of one step of a run (Laravel "RunResource" "steps").</summary>
public sealed record RunStepDto
{
    /// <summary>Gets the position of the step.</summary>
    public int StepOrder { get; init; }

    /// <summary>Gets the sending center.</summary>
    public Guid SourceCenterId { get; init; }

    /// <summary>Gets the driver type.</summary>
    public string DriverType { get; init; } = string.Empty;

    /// <summary>Gets the status: EXECUTED or SKIPPED.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the cost the sender had to apportion.</summary>
    public decimal PoolAmount { get; init; }

    /// <summary>Gets the cost that was apportioned.</summary>
    public decimal AllocatedAmount { get; init; }

    /// <summary>Gets the sum of the driver values of the receivers.</summary>
    public decimal DriverTotal { get; init; }

    /// <summary>Gets the warnings of the step.</summary>
    public IReadOnlyList<RunWarning>? Warnings { get; init; }
}
