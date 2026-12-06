// <copyright file="SbcGdoRebateAgreementListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.GdoRebates;

/// <summary>
/// Listing rules of the GDO rebate agreement records: the grid columns and the order.
/// </summary>
public sealed class SbcGdoRebateAgreementListing : ISbcListing<SbcGdoRebateAgreement>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcGdoRebateAgreement> Columns { get; } = new GridColumnMap<SbcGdoRebateAgreement>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("settlement_credit_note_id", e => e.SettlementCreditNoteId)
        .Add("agreement_code", e => e.AgreementCode)
        .Add("gdo_chain_name", e => e.GdoChainName)
        .Add("contract_year", e => e.ContractYear)
        .Add("currency", e => e.Currency)
        .Add("sell_in_volume_amount", e => e.SellInVolumeAmount)
        .Add("sell_out_promo_contribution", e => e.SellOutPromoContribution)
        .Add("resolved_tier_rate_pct", e => e.ResolvedTierRatePct)
        .Add("annual_pfa_rebate_amount", e => e.AnnualPfaRebateAmount)
        .Add("monthly_accrual_rateo", e => e.MonthlyAccrualRateo)
        .Add("accrued_months_count", e => e.AccruedMonthsCount)
        .Add("total_provisioned_accrual", e => e.TotalProvisionedAccrual)
        .Add("settlement_status", e => e.SettlementStatus)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcGdoRebateAgreement> Order(IQueryable<SbcGdoRebateAgreement> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
