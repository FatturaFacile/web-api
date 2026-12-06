// <copyright file="SbcGdoRebateAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.GdoRebates;

/// <summary>
/// A GDO rebate agreement, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="SettlementCreditNoteId">The settlement credit note identifier.</param>
/// <param name="AgreementCode">The agreement code.</param>
/// <param name="GdoChainName">The GDO chain name.</param>
/// <param name="ContractYear">The contract year.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TierBrackets">The tier brackets.</param>
/// <param name="SellInVolumeAmount">The sell in volume amount.</param>
/// <param name="SellOutPromoContribution">The sell out promo contribution.</param>
/// <param name="ResolvedTierRatePct">The resolved tier rate percentage.</param>
/// <param name="AnnualPfaRebateAmount">The annual PFA rebate amount.</param>
/// <param name="MonthlyAccrualRateo">The monthly accrual rateo.</param>
/// <param name="AccruedMonthsCount">The accrued months count.</param>
/// <param name="TotalProvisionedAccrual">The total provisioned accrual.</param>
/// <param name="SettlementStatus">The settlement status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcGdoRebateAgreementDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    Guid? SettlementCreditNoteId,
    string AgreementCode,
    string GdoChainName,
    int ContractYear,
    string Currency,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? TierBrackets,
    [property: FixedScaleDecimal(2)] decimal SellInVolumeAmount,
    [property: FixedScaleDecimal(2)] decimal SellOutPromoContribution,
    [property: FixedScaleDecimal(2)] decimal ResolvedTierRatePct,
    [property: FixedScaleDecimal(2)] decimal AnnualPfaRebateAmount,
    [property: FixedScaleDecimal(2)] decimal MonthlyAccrualRateo,
    int AccruedMonthsCount,
    [property: FixedScaleDecimal(2)] decimal TotalProvisionedAccrual,
    string SettlementStatus,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
