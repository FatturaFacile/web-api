// <copyright file="ProcessWelfareSplitBillingBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;

/// <summary>
/// Builds a corporate welfare split billing (Laravel "ProcessCorporateWelfareSplitBillingHandler"): the employee e-mail address
/// must belong to the corporate domain of the convention, the basket is discounted and split between the employer quota and the
/// employee co-payment, and the employer quota is checked against the annual limit of the fiscal regime.
/// </summary>
public sealed class ProcessWelfareSplitBillingBuilder : ISbcRecordBuilder<ProcessWelfareSplitBillingCommand, SbcCorporateWelfareConvention>
{
    /// <summary>
    /// The code of the refusal of an employee that does not belong to the convention.
    /// </summary>
    public const string DomainMismatchCode = "welfare_convention_mismatch";

    private const decimal DefaultBasket = 500m;
    private const decimal MaxDiscount = 60m;
    private const decimal DefaultDiscount = 10m;
    private const decimal DefaultSplit = 60m;

    /// <summary>
    /// Gets the default annual limit of the employer quota of a fiscal regime.
    /// </summary>
    /// <param name="regime">The fiscal regime.</param>
    /// <returns>The limit.</returns>
    public static decimal AnnualLimitOf(string regime) => regime switch
    {
        WelfareFiscalRegimes.ItArt51Tuir => 1000m,
        WelfareFiscalRegimes.ChRekaRailLunch => 600m,
        _ => 2500m,
    };

    /// <inheritdoc/>
    public Task<SbcCorporateWelfareConvention> BuildAsync(ProcessWelfareSplitBillingCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var domain = command.CorporateEmailDomain.Value!.Trim().ToLowerInvariant();
        var email = command.EmployeeEmail.Value!.Trim().ToLowerInvariant();
        var badge = command.CralBadgeNumber.Value!.Trim();
        if (domain.Length == 0 || !email.EndsWith('@' + domain, StringComparison.Ordinal) || badge.Length == 0)
        {
            throw new BusinessRuleViolationException(DomainMismatchCode, "Employee email domain and CRAL badge number must match the active corporate convention.");
        }

        var regime = command.WelfareRegime.Value!;
        var swiss = string.Equals(regime, WelfareFiscalRegimes.ChRekaRailLunch, StringComparison.Ordinal);
        var basket = SbcMoney.ToCents(SbcMoney.Normalize(command.GrossBasketAmount.Value ?? DefaultBasket));
        var discount = Math.Clamp(command.ConventionDiscountPct.Value ?? DefaultDiscount, 0m, MaxDiscount);
        var discounted = SbcMoney.ToCents(SbcMoney.ApplyCascadingDiscounts(basket, [discount]));
        var employer = SbcMoney.ToCents(SbcMoney.Percentage(discounted, Math.Clamp(command.EmployerWelfareSplitPct.Value ?? DefaultSplit, 0m, 100m)));
        var limit = SbcMoney.ToCents(SbcMoney.Normalize(command.RegimeAnnualLimit.Value ?? AnnualLimitOf(regime)));
        var convention = new SbcCorporateWelfareConvention
        {
            PartnerDossierId = command.PartnerDossierId.Value,
            ConventionCode = command.ConventionCode.Value ?? SbcCodes.Next("WLF-", 5),
            PartnerCompanyName = command.PartnerCompanyName.Value!,
            CorporateEmailDomain = domain,
            EmployeeEmail = email,
            CralBadgeNumber = badge,
            DomainAndCralVerified = true,
            WelfareRegime = regime,
            VoucherProvider = command.VoucherProvider.Value ?? (swiss ? "Reka-Card" : "Edenred Art.51"),
            GrossBasketAmount = basket,
            ConventionDiscountPct = SbcMoney.Round(discount, 2),
            DiscountedNetAmount = discounted,
            EmployerWelfareQuotaAmount = employer,
            EmployeeCopayQuotaAmount = SbcMoney.ToCents(discounted - employer),
            RegimeAnnualLimit = limit,
            WithinStatutoryExemption = employer <= limit,
            Currency = (command.Currency.Value ?? (swiss ? "CHF" : "EUR")).ToUpperInvariant(),
            Status = "split_billed",
        };
        return Task.FromResult(convention);
    }
}
