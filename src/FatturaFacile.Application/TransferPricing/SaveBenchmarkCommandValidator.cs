// <copyright file="SaveBenchmarkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="SaveBenchmarkCommand"/>; the order of the quartiles is checked by the handler.</summary>
public sealed class SaveBenchmarkCommandValidator : AbstractValidator<SaveBenchmarkCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveBenchmarkCommandValidator"/> class.</summary>
    public SaveBenchmarkCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveBenchmarkCommand command, ValidationContext<SaveBenchmarkCommand> context)
    {
        var creating = command.Id is null;
        TransferPricingChecks.Required(context, "service_category", command.ServiceCategory, 24, creating);
        TransferPricingChecks.Required(context, "tp_method", command.TpMethod, 20, creating);
        TransferPricingChecks.Required(context, "profit_level_indicator", command.ProfitLevelIndicator, 16, creating);
        TransferPricingChecks.Required(context, "jurisdiction_axis", command.JurisdictionAxis, 12, creating);
        TransferPricingChecks.Required(context, "study_reference", command.StudyReference, 255, creating);
        TransferPricingChecks.OneOf(context, "service_category", command.ServiceCategory.Value, TransferPricingVocabulary.ServiceCategories);
        TransferPricingChecks.OneOf(context, "tp_method", command.TpMethod.Value, TransferPricingVocabulary.Methods);
        TransferPricingChecks.OneOf(context, "profit_level_indicator", command.ProfitLevelIndicator.Value, TransferPricingVocabulary.ProfitLevelIndicators);
        TransferPricingChecks.OneOf(context, "jurisdiction_axis", command.JurisdictionAxis.Value, TransferPricingVocabulary.JurisdictionAxes);
        if ((creating || command.FiscalYear.HasValue) && command.FiscalYear.Value is null)
        {
            TransferPricingChecks.Missing(context, "fiscal_year");
        }

        TransferPricingChecks.Range(context, "fiscal_year", command.FiscalYear.Value, 2000m, 2100m);
        TransferPricingChecks.Range(context, "sample_size", command.SampleSize.Value, 0m, 100_000m);
        TransferPricingChecks.MaxLength(context, "notes", command.Notes.Value, 5000);
        Quartile(context, "min_value", command.MinValue, creating);
        Quartile(context, "q1_value", command.Q1Value, creating);
        Quartile(context, "median_value", command.MedianValue, creating);
        Quartile(context, "q3_value", command.Q3Value, creating);
        Quartile(context, "max_value", command.MaxValue, creating);
    }

    private static void Quartile(ValidationContext<SaveBenchmarkCommand> context, string field, Optional<decimal?> value, bool creating)
    {
        if ((creating || value.HasValue) && value.Value is null)
        {
            TransferPricingChecks.Missing(context, field);
        }

        TransferPricingChecks.Range(context, field, value.Value, -1_000m, 100_000m);
    }
}
