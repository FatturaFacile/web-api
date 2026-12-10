// <copyright file="ClmFinancialSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// The financial summary of a contract. The amounts are decimal strings with four decimals.
/// </summary>
/// <param name="TotalContractValue">The total value.</param>
/// <param name="ConsumedContractValue">The consumed value.</param>
/// <param name="RemainingValue">The value left.</param>
/// <param name="BurnDownPercentage">The share of the value consumed, in percent.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ByModule">The linked records per module.</param>
public sealed record ClmFinancialSummaryDto(
    string TotalContractValue,
    string ConsumedContractValue,
    string RemainingValue,
    decimal BurnDownPercentage,
    string Currency,
    IReadOnlyDictionary<string, ClmModuleTotalsDto> ByModule);
