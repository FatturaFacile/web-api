// <copyright file="SimulateCompensationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.WithholdingRecipients;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="SimulateCompensationQuery"/>.</summary>
public sealed class SimulateCompensationQueryValidator : AbstractValidator<SimulateCompensationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateCompensationQueryValidator"/> class.</summary>
    public SimulateCompensationQueryValidator()
    {
        _ = RuleFor(q => q).Custom(Validate);
    }

    private static void Validate(SimulateCompensationQuery query, ValidationContext<SimulateCompensationQuery> context)
    {
        var facts = query.Facts;
        RecipientChecks.Required(context, "regime", query.RecipientProfileId is null && string.IsNullOrEmpty(facts.Regime));
        TaxPaymentChecks.OneOf(context, "regime", facts.Regime, RecipientRegimes.All);
        RecipientChecks.Required(context, "gross_amount", facts.GrossAmount is null);
        RecipientChecks.Amount(context, "gross_amount", facts.GrossAmount, positive: true);
        RecipientChecks.Required(context, "payment_date", facts.PaymentDate is null);
        if (facts.ServiceDate > facts.PaymentDate)
        {
            context.AddFailure("service_date", "The service date field must be a date before or equal to payment date.");
        }

        if (facts.PerformanceDays is < 1 or > 366)
        {
            context.AddFailure("performance_days", "The performance days field must be between 1 and 366.");
        }

        RecipientChecks.Amount(context, "acquisition_expenses", facts.AcquisitionExpenses);
        TaxPaymentChecks.Text(context, "tax_code", facts.TaxCode, 20);
        TaxPaymentChecks.OneOf(context, "enasarco_mandate", facts.EnasarcoMandate, EnasarcoMandates.All);
        TaxPaymentChecks.OneOf(context, "activity_type", facts.ActivityType, RecipientActivityTypes.All);
        RecipientChecks.Amount(context, "prior_company_income", facts.PriorCompanyIncome);
        RecipientChecks.Amount(context, "third_party_income", facts.ThirdPartyIncome);
        RecipientChecks.Amount(context, "prior_avs_base", facts.PriorAvsBase);
        if (!string.IsNullOrEmpty(facts.Canton) && facts.Canton.Length != 2)
        {
            context.AddFailure("canton", "The canton field must be 2 characters.");
        }
    }
}
