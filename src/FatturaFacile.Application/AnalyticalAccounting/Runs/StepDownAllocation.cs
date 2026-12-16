// <copyright file="StepDownAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The share of a sender that goes to one receiver.</summary>
/// <param name="StepOrder">The position of the step.</param>
/// <param name="SourceCenterId">The sending center.</param>
/// <param name="TargetCenterId">The receiving center.</param>
/// <param name="DriverType">The driver type.</param>
/// <param name="DriverValue">The weight of the receiver.</param>
/// <param name="DriverTotal">The sum of the weights of the receivers.</param>
/// <param name="ShareRatio">The share of the receiver, cut to 8 decimals.</param>
/// <param name="AllocatedCents">The cents that go to the receiver.</param>
/// <param name="RoundingAdjustmentCents">The cents the Largest Remainder split added to or took from the exact share.</param>
public sealed record StepDownAllocation(
    int StepOrder,
    Guid SourceCenterId,
    Guid TargetCenterId,
    string DriverType,
    decimal DriverValue,
    decimal DriverTotal,
    decimal ShareRatio,
    long AllocatedCents,
    long RoundingAdjustmentCents);
