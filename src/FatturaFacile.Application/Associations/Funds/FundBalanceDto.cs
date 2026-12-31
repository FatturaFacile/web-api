// <copyright file="FundBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>The balance of one fund.</summary>
/// <param name="Id">The fund; null for the unrestricted fund.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="FundType">The kind.</param>
/// <param name="IsActive">Whether it is in use.</param>
/// <param name="TargetAmount">The target.</param>
/// <param name="Income">Donations and allocations.</param>
/// <param name="Released">Releases.</param>
/// <param name="Balance">What is left.</param>
/// <param name="ProgressPercent">The balance against the target, in percent.</param>
public sealed record FundBalanceDto(
    Guid? Id,
    string Code,
    string? Name,
    string FundType,
    bool IsActive,
    decimal? TargetAmount,
    decimal Income,
    decimal Released,
    decimal Balance,
    decimal? ProgressPercent);
