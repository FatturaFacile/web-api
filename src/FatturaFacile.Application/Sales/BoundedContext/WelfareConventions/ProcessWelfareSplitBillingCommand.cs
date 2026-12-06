// <copyright file="ProcessWelfareSplitBillingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;

/// <summary>
/// Processes a corporate welfare split billing ("POST /api/v1/sales-bounded-context/welfare-conventions").
/// </summary>
public sealed record ProcessWelfareSplitBillingCommand : ICommand<SbcCorporateWelfareConventionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the partner dossier identifier.
    /// </summary>
    public Optional<Guid?> PartnerDossierId { get; init; }

    /// <summary>
    /// Gets the convention code.
    /// </summary>
    public Optional<string?> ConventionCode { get; init; }

    /// <summary>
    /// Gets the partner company name (required).
    /// </summary>
    public Optional<string?> PartnerCompanyName { get; init; }

    /// <summary>
    /// Gets the corporate email domain (required).
    /// </summary>
    public Optional<string?> CorporateEmailDomain { get; init; }

    /// <summary>
    /// Gets the employee email (required).
    /// </summary>
    public Optional<string?> EmployeeEmail { get; init; }

    /// <summary>
    /// Gets the CRAL badge number (required).
    /// </summary>
    public Optional<string?> CralBadgeNumber { get; init; }

    /// <summary>
    /// Gets the welfare regime (required).
    /// </summary>
    public Optional<string?> WelfareRegime { get; init; }

    /// <summary>
    /// Gets the voucher provider.
    /// </summary>
    public Optional<string?> VoucherProvider { get; init; }

    /// <summary>
    /// Gets the gross basket amount (required).
    /// </summary>
    public Optional<decimal?> GrossBasketAmount { get; init; }

    /// <summary>
    /// Gets the convention discount percentage.
    /// </summary>
    public Optional<decimal?> ConventionDiscountPct { get; init; }

    /// <summary>
    /// Gets the employer welfare split percentage.
    /// </summary>
    public Optional<decimal?> EmployerWelfareSplitPct { get; init; }

    /// <summary>
    /// Gets the regime annual limit.
    /// </summary>
    public Optional<decimal?> RegimeAnnualLimit { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }
}
