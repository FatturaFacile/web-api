// <copyright file="SbcCorporateWelfareConventionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;

/// <summary>
/// Listing rules of the corporate welfare convention records: the grid columns and the order.
/// </summary>
public sealed class SbcCorporateWelfareConventionListing : ISbcListing<SbcCorporateWelfareConvention>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcCorporateWelfareConvention> Columns { get; } = new GridColumnMap<SbcCorporateWelfareConvention>()
        .Add("id", e => e.Id)
        .Add("partner_dossier_id", e => e.PartnerDossierId)
        .Add("convention_code", e => e.ConventionCode)
        .Add("partner_company_name", e => e.PartnerCompanyName)
        .Add("corporate_email_domain", e => e.CorporateEmailDomain)
        .Add("employee_email", e => e.EmployeeEmail)
        .Add("cral_badge_number", e => e.CralBadgeNumber)
        .Add("domain_and_cral_verified", e => e.DomainAndCralVerified)
        .Add("welfare_regime", e => e.WelfareRegime)
        .Add("voucher_provider", e => e.VoucherProvider)
        .Add("gross_basket_amount", e => e.GrossBasketAmount)
        .Add("convention_discount_pct", e => e.ConventionDiscountPct)
        .Add("discounted_net_amount", e => e.DiscountedNetAmount)
        .Add("employer_welfare_quota_amount", e => e.EmployerWelfareQuotaAmount)
        .Add("employee_copay_quota_amount", e => e.EmployeeCopayQuotaAmount)
        .Add("regime_annual_limit", e => e.RegimeAnnualLimit)
        .Add("within_statutory_exemption", e => e.WithinStatutoryExemption)
        .Add("currency", e => e.Currency)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcCorporateWelfareConvention> Order(IQueryable<SbcCorporateWelfareConvention> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
