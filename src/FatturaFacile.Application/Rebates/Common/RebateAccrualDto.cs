// <copyright file="RebateAccrualDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// One accrual of an agreement (Laravel "AccrualResource").
/// </summary>
/// <param name="Id">The accrual.</param>
/// <param name="AgreementId">The agreement.</param>
/// <param name="AsOf">The calculation date.</param>
/// <param name="BaseAmount">The volume up to the date.</param>
/// <param name="CumulativeRebate">The rebate earned up to the date.</param>
/// <param name="RebateAmount">The part of the rebate not accrued before.</param>
/// <param name="AppliedRatePercent">The rate of the highest tier reached.</param>
/// <param name="Status">The status.</param>
/// <param name="SettlementId">The settlement that settled the accrual.</param>
/// <param name="CreatedAt">When the accrual was created.</param>
public sealed record RebateAccrualDto(
    Guid Id,
    Guid AgreementId,
    DateOnly AsOf,
    decimal BaseAmount,
    decimal CumulativeRebate,
    decimal RebateAmount,
    decimal? AppliedRatePercent,
    string Status,
    Guid? SettlementId,
    DateTime? CreatedAt);
