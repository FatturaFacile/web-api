// <copyright file="SbcCorporateWelfareConvention.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A corporate welfare convention of the sales bounded context (table "sbc_corporate_welfare_conventions").
/// </summary>
public sealed class SbcCorporateWelfareConvention : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the partner dossier identifier.
    /// </summary>
    public Guid? PartnerDossierId { get; init; }

    /// <summary>
    /// Gets the convention code.
    /// </summary>
    public string ConventionCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the partner company name.
    /// </summary>
    public string PartnerCompanyName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the corporate email domain.
    /// </summary>
    public string CorporateEmailDomain { get; init; } = string.Empty;

    /// <summary>
    /// Gets the employee email.
    /// </summary>
    public string EmployeeEmail { get; init; } = string.Empty;

    /// <summary>
    /// Gets the CRAL badge number.
    /// </summary>
    public string CralBadgeNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets or initializes a value indicating whether the domain and CRAL verified applies.
    /// </summary>
    public bool DomainAndCralVerified { get; init; }

    /// <summary>
    /// Gets the welfare regime.
    /// </summary>
    public string WelfareRegime { get; init; } = string.Empty;

    /// <summary>
    /// Gets the voucher provider.
    /// </summary>
    public string VoucherProvider { get; init; } = string.Empty;

    /// <summary>
    /// Gets the gross basket amount.
    /// </summary>
    public decimal GrossBasketAmount { get; init; }

    /// <summary>
    /// Gets the convention discount percentage.
    /// </summary>
    public decimal ConventionDiscountPct { get; init; }

    /// <summary>
    /// Gets the discounted net amount.
    /// </summary>
    public decimal DiscountedNetAmount { get; init; }

    /// <summary>
    /// Gets the employer welfare quota amount.
    /// </summary>
    public decimal EmployerWelfareQuotaAmount { get; init; }

    /// <summary>
    /// Gets the employee copay quota amount.
    /// </summary>
    public decimal EmployeeCopayQuotaAmount { get; init; }

    /// <summary>
    /// Gets the regime annual limit.
    /// </summary>
    public decimal RegimeAnnualLimit { get; init; }

    /// <summary>
    /// Gets or initializes a value indicating whether the within statutory exemption applies.
    /// </summary>
    public bool WithinStatutoryExemption { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
