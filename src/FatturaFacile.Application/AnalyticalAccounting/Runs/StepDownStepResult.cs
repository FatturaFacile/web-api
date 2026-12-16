// <copyright file="StepDownStepResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>What one step did.</summary>
/// <param name="StepOrder">The position of the step.</param>
/// <param name="SourceCenterId">The sending center.</param>
/// <param name="DriverType">The driver type.</param>
/// <param name="Status">EXECUTED or SKIPPED.</param>
/// <param name="PoolCents">The cost the sender had to apportion, in cents.</param>
/// <param name="AllocatedCents">The cost that was apportioned, in cents.</param>
/// <param name="DriverTotal">The sum of the weights of the receivers.</param>
/// <param name="Warnings">The warnings of the step.</param>
public sealed record StepDownStepResult(
    int StepOrder,
    Guid SourceCenterId,
    string DriverType,
    string Status,
    long PoolCents,
    long AllocatedCents,
    decimal DriverTotal,
    IReadOnlyList<RunWarning> Warnings);
