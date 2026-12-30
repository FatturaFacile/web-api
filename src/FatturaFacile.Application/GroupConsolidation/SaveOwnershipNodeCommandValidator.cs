// <copyright file="SaveOwnershipNodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.GroupConsolidation;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="SaveOwnershipNodeCommand"/>.</summary>
public sealed class SaveOwnershipNodeCommandValidator : AbstractValidator<SaveOwnershipNodeCommand>
{
    private const decimal MaxAmount = 99_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="SaveOwnershipNodeCommandValidator"/> class.</summary>
    public SaveOwnershipNodeCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveOwnershipNodeCommand command, ValidationContext<SaveOwnershipNodeCommand> context)
    {
        var creating = command.NodeId is null;
        TransferPricingChecks.Required(context, "code", command.Code, 40, creating);
        TransferPricingChecks.Required(context, "name", command.Name, 160, creating);
        TransferPricingChecks.Required(context, "country", command.Country, 2, creating);
        TransferPricingChecks.Required(context, "functional_currency", command.FunctionalCurrency, 3, creating);
        if (command.Country.Or(fallback: null) is { Length: 1 })
        {
            context.AddFailure("country", "The country field must be 2 characters.");
        }

        TransferPricingChecks.OneOf(context, "functional_currency", command.FunctionalCurrency.Or(fallback: null), GroupConsolidationVocabulary.NodeCurrencies);
        TransferPricingChecks.OneOf(context, "consolidation_method", command.ConsolidationMethod.Or(fallback: null), GroupConsolidationVocabulary.Methods);
        TransferPricingChecks.OneOf(context, "goodwill_policy", command.GoodwillPolicy.Or(fallback: null), GroupConsolidationVocabulary.GoodwillPolicies);
        if (command.DirectOwnershipPct.Or(fallback: null) is { } direct && (direct <= 0m || direct > 100m))
        {
            context.AddFailure("direct_ownership_pct", "The direct ownership pct field must be greater than 0 and not greater than 100.");
        }

        TransferPricingChecks.Range(context, "acquisition_cost", command.AcquisitionCost.Or(fallback: null), 0m, MaxAmount);
        TransferPricingChecks.Range(context, "net_equity_at_acquisition", command.NetEquityAtAcquisition.Or(fallback: null), -MaxAmount, MaxAmount);
        TransferPricingChecks.Range(context, "fair_value_stepup", command.FairValueStepup.Or(fallback: null), 0m, MaxAmount);
        TransferPricingChecks.Range(context, "goodwill_amortization_years", command.GoodwillAmortizationYears.Or(fallback: null), 5m, 10m);
        TransferPricingChecks.Range(context, "tax_rate_pct", command.TaxRatePct.Or(fallback: null), 0m, 100m);
    }
}
