// <copyright file="SbcCorporateWelfareConventionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;

/// <summary>
/// A corporate welfare convention, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="PartnerDossierId">The partner dossier identifier.</param>
/// <param name="ConventionCode">The convention code.</param>
/// <param name="PartnerCompanyName">The partner company name.</param>
/// <param name="CorporateEmailDomain">The corporate email domain.</param>
/// <param name="EmployeeEmail">The employee email.</param>
/// <param name="CralBadgeNumber">The CRAL badge number.</param>
/// <param name="DomainAndCralVerified">The domain and CRAL verified.</param>
/// <param name="WelfareRegime">The welfare regime.</param>
/// <param name="VoucherProvider">The voucher provider.</param>
/// <param name="GrossBasketAmount">The gross basket amount.</param>
/// <param name="ConventionDiscountPct">The convention discount percentage.</param>
/// <param name="DiscountedNetAmount">The discounted net amount.</param>
/// <param name="EmployerWelfareQuotaAmount">The employer welfare quota amount.</param>
/// <param name="EmployeeCopayQuotaAmount">The employee copay quota amount.</param>
/// <param name="RegimeAnnualLimit">The regime annual limit.</param>
/// <param name="WithinStatutoryExemption">The within statutory exemption.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcCorporateWelfareConventionDto(
    Guid Id,
    Guid? TenantId,
    Guid? PartnerDossierId,
    string ConventionCode,
    string PartnerCompanyName,
    string CorporateEmailDomain,
    string EmployeeEmail,
    string CralBadgeNumber,
    bool DomainAndCralVerified,
    string WelfareRegime,
    string VoucherProvider,
    [property: FixedScaleDecimal(2)] decimal GrossBasketAmount,
    [property: FixedScaleDecimal(2)] decimal ConventionDiscountPct,
    [property: FixedScaleDecimal(2)] decimal DiscountedNetAmount,
    [property: FixedScaleDecimal(2)] decimal EmployerWelfareQuotaAmount,
    [property: FixedScaleDecimal(2)] decimal EmployeeCopayQuotaAmount,
    [property: FixedScaleDecimal(2)] decimal RegimeAnnualLimit,
    bool WithinStatutoryExemption,
    string Currency,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
