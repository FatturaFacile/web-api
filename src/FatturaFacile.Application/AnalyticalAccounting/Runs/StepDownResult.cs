// <copyright file="StepDownResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The outcome of a step-down computation; nothing of it is persisted by the engine.</summary>
/// <param name="Steps">The trace of every step.</param>
/// <param name="Allocations">Every share of every sender.</param>
/// <param name="Warnings">The warnings, in the order they were raised.</param>
/// <param name="TotalPoolCents">The cost the senders had to apportion, in cents.</param>
/// <param name="TotalAllocatedCents">The cost that was apportioned, in cents.</param>
/// <param name="UnallocatedCents">The cost that stayed on senders with nobody to receive it, in cents.</param>
/// <param name="FinalBalances">The balance of every center after the cascade, in cents.</param>
public sealed record StepDownResult(
    IReadOnlyList<StepDownStepResult> Steps,
    IReadOnlyList<StepDownAllocation> Allocations,
    IReadOnlyList<RunWarning> Warnings,
    long TotalPoolCents,
    long TotalAllocatedCents,
    long UnallocatedCents,
    IReadOnlyDictionary<Guid, long> FinalBalances);
