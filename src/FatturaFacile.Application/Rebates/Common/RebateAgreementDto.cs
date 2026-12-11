// <copyright file="RebateAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A rebate agreement with its tiers and, on the detail, its contributions (Laravel "AgreementResource").
/// </summary>
/// <param name="Id">The agreement.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Direction">Who owes the rebate.</param>
/// <param name="ContactId">The customer or supplier.</param>
/// <param name="ContactName">The name of the customer or supplier.</param>
/// <param name="TierMode">How the scale of tiers is applied.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="Notes">The notes.</param>
/// <param name="RebateType">The kind of programme.</param>
/// <param name="SupplierContractId">The supplier blanket contract.</param>
/// <param name="FixedBonusTarget">The spend that unlocks the fixed bonus.</param>
/// <param name="FixedBonusAmount">The fixed bonus.</param>
/// <param name="AccrualFrequency">How often the rebate is accrued.</param>
/// <param name="AccrualAccountId">The ledger account of the accrual.</param>
/// <param name="IncomeAccountId">The ledger account of the income.</param>
/// <param name="Version">The version, to detect concurrent edits.</param>
/// <param name="Contributions">The contributions; null in the list.</param>
/// <param name="Tiers">The tiers, from the lowest threshold.</param>
/// <param name="OpenRebate">The rebate accrued and not settled yet.</param>
/// <param name="CreatedAt">When the agreement was created.</param>
/// <param name="UpdatedAt">When the agreement last changed.</param>
public sealed record RebateAgreementDto(
    Guid Id,
    string Code,
    string Name,
    string Direction,
    Guid ContactId,
    string? ContactName,
    string TierMode,
    DateOnly StartsOn,
    DateOnly EndsOn,
    string Currency,
    string Status,
    string? Notes,
    string RebateType,
    Guid? SupplierContractId,
    decimal? FixedBonusTarget,
    decimal? FixedBonusAmount,
    string AccrualFrequency,
    Guid? AccrualAccountId,
    Guid? IncomeAccountId,
    int Version,
    IReadOnlyList<RebateContributionDto>? Contributions,
    IReadOnlyList<RebateTierDto> Tiers,
    decimal OpenRebate,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
