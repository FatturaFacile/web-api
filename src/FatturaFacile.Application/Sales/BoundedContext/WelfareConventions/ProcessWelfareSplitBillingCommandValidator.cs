// <copyright file="ProcessWelfareSplitBillingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;

/// <summary>
/// Validates <see cref="ProcessWelfareSplitBillingCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class ProcessWelfareSplitBillingCommandValidator : AbstractValidator<ProcessWelfareSplitBillingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProcessWelfareSplitBillingCommandValidator"/> class.
    /// </summary>
    public ProcessWelfareSplitBillingCommandValidator()
    {
        this.OptionalText(c => c.ConventionCode.Value, "convention_code", 40);
        this.RequiredText(c => c.PartnerCompanyName.Value, "partner_company_name", 160);
        this.RequiredText(c => c.CorporateEmailDomain.Value, "corporate_email_domain", 120);
        this.RequiredEmail(c => c.EmployeeEmail.Value, "employee_email", 180);
        this.RequiredText(c => c.CralBadgeNumber.Value, "cral_badge_number", 64);
        this.RequiredChoice(c => c.WelfareRegime.Value, "welfare_regime", WelfareFiscalRegimes.Values);
        this.OptionalText(c => c.VoucherProvider.Value, "voucher_provider", 64);
        this.RequiredNumber(c => c.GrossBasketAmount.Value, "gross_basket_amount", min: 0m, max: null);
        this.OptionalNumber(c => c.ConventionDiscountPct.Value, "convention_discount_pct", min: 0m, max: 60m);
        this.OptionalNumber(c => c.EmployerWelfareSplitPct.Value, "employer_welfare_split_pct", min: 0m, max: 100m);
        this.OptionalNumber(c => c.RegimeAnnualLimit.Value, "regime_annual_limit", min: 0m, max: null);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
    }
}
