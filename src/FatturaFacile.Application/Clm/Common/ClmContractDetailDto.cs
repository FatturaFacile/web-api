// <copyright file="ClmContractDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// The 360 degree view of a contract: the contract with its related rows, the days left to the notice deadline, the radar
/// bucket and the financial summary.
/// </summary>
/// <param name="Contract">The contract.</param>
/// <param name="DaysUntilCancellationDeadline">The days left to the deadline.</param>
/// <param name="RadarBucket">The radar bucket.</param>
/// <param name="FinancialSummary">The financial summary.</param>
public sealed record ClmContractDetailDto(
    ClmContractDto Contract,
    int? DaysUntilCancellationDeadline,
    string? RadarBucket,
    ClmFinancialSummaryDto FinancialSummary);
