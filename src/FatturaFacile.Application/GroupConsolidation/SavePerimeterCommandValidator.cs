// <copyright file="SavePerimeterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.GroupConsolidation;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="SavePerimeterCommand"/>.</summary>
public sealed class SavePerimeterCommandValidator : AbstractValidator<SavePerimeterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePerimeterCommandValidator"/> class.</summary>
    public SavePerimeterCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SavePerimeterCommand command, ValidationContext<SavePerimeterCommand> context)
    {
        var creating = command.Id is null;
        TransferPricingChecks.Required(context, "code", command.Code, 40, creating);
        TransferPricingChecks.Required(context, "name", command.Name, 160, creating);
        TransferPricingChecks.Required(context, "presentation_currency", command.PresentationCurrency, 3, creating);
        TransferPricingChecks.Required(context, "accounting_standard", command.AccountingStandard, 20, creating);
        if ((creating || command.FiscalYear.HasValue) && command.FiscalYear.Or(fallback: null) is null)
        {
            TransferPricingChecks.Missing(context, "fiscal_year");
        }

        if ((creating || command.PeriodStart.HasValue) && command.PeriodStart.Or(fallback: null) is null)
        {
            TransferPricingChecks.Missing(context, "period_start");
        }

        if ((creating || command.PeriodEnd.HasValue) && command.PeriodEnd.Or(fallback: null) is null)
        {
            TransferPricingChecks.Missing(context, "period_end");
        }

        TransferPricingChecks.OneOf(context, "presentation_currency", command.PresentationCurrency.Or(fallback: null), GroupConsolidationVocabulary.PresentationCurrencies);
        TransferPricingChecks.OneOf(context, "accounting_standard", command.AccountingStandard.Or(fallback: null), GroupConsolidationVocabulary.Standards);
        TransferPricingChecks.Range(context, "fiscal_year", command.FiscalYear.Or(fallback: null), 2000m, 2100m);
        TransferPricingChecks.Range(context, "fx_tolerance", command.FxTolerance.Or(fallback: null), 0m, 1_000_000m);
        TransferPricingChecks.Range(context, "in_transit_tolerance", command.InTransitTolerance.Or(fallback: null), 0m, 1_000_000m);
    }
}
