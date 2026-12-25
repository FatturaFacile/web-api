// <copyright file="SaveAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="SaveAgreementCommand"/>; the rules that depend on the saved record are checked by the handler.</summary>
public sealed class SaveAgreementCommandValidator : AbstractValidator<SaveAgreementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveAgreementCommandValidator"/> class.</summary>
    public SaveAgreementCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveAgreementCommand command, ValidationContext<SaveAgreementCommand> context)
    {
        var creating = command.Id is null;
        TransferPricingChecks.Required(context, "contract_code", command.ContractCode, 40, creating);
        TransferPricingChecks.Required(context, "title", command.Title, 200, creating);
        TransferPricingChecks.Required(context, "service_category", command.ServiceCategory, 24, creating);
        TransferPricingChecks.Required(context, "tp_method", command.TpMethod, 20, creating);
        TransferPricingChecks.Required(context, "allocation_driver", command.AllocationDriver, 20, creating);
        if ((creating || command.RecipientTenantId.HasValue) && command.RecipientTenantId.Value is null)
        {
            TransferPricingChecks.Missing(context, "recipient_tenant_id");
        }

        if ((creating || command.MarkupPercentage.HasValue) && command.MarkupPercentage.Value is null)
        {
            TransferPricingChecks.Missing(context, "markup_percentage");
        }

        if ((creating || command.EffectiveFrom.HasValue) && command.EffectiveFrom.Value is null)
        {
            TransferPricingChecks.Missing(context, "effective_from");
        }

        TransferPricingChecks.OneOf(context, "service_category", command.ServiceCategory.Value, TransferPricingVocabulary.ServiceCategories);
        TransferPricingChecks.OneOf(context, "tp_method", command.TpMethod.Value, TransferPricingVocabulary.Methods);
        TransferPricingChecks.OneOf(context, "allocation_driver", command.AllocationDriver.Value, TransferPricingVocabulary.AllocationDrivers);
        TransferPricingChecks.OneOf(context, "currency", command.Currency.Value, TransferPricingVocabulary.Currencies);
        TransferPricingChecks.OneOf(context, "jurisdiction_axis", command.JurisdictionAxis.Value, TransferPricingVocabulary.JurisdictionAxes);
        TransferPricingChecks.Range(context, "markup_percentage", command.MarkupPercentage.Value, 0m, 100m);
        TransferPricingChecks.Range(context, "vat_rate", command.VatRate.Value, 0m, 100m);
        TransferPricingChecks.MaxLength(context, "benefit_test_description", command.BenefitTestDescription.Value, 5000);
        TransferPricingChecks.MaxLength(context, "notes", command.Notes.Value, 5000);
        CheckDriver(context, command.DriverCertifiedValues.Value);
        CheckCostCenters(context, command.SharedCostCenterIds.Value);
        CheckRules(context, command.ClassificationRules.Value);
    }

    private static void CheckDriver(ValidationContext<SaveAgreementCommand> context, DriverCertificationDto? driver)
    {
        if (driver is null)
        {
            return;
        }

        if (driver.Value < 0m)
        {
            context.AddFailure("driver_certified_values.value", "The driver certified values value field must be at least 0.");
        }

        TransferPricingChecks.MaxLength(context, "driver_certified_values.certified_by", driver.CertifiedBy, 160);
        TransferPricingChecks.MaxLength(context, "driver_certified_values.period", driver.Period, 60);
        TransferPricingChecks.MaxLength(context, "driver_certified_values.source", driver.Source, 255);
    }

    private static void CheckCostCenters(ValidationContext<SaveAgreementCommand> context, IReadOnlyList<Guid?>? ids)
    {
        for (var index = 0; index < (ids?.Count ?? 0); index++)
        {
            if (ids![index] is null)
            {
                TransferPricingChecks.Missing(context, string.Create(CultureInfo.InvariantCulture, $"shared_cost_center_ids.{index}"));
            }
        }
    }

    private static void CheckRules(ValidationContext<SaveAgreementCommand> context, IReadOnlyList<ClassificationRuleDto>? rules)
    {
        if (rules is null)
        {
            return;
        }

        if (rules.Count > 50)
        {
            context.AddFailure("classification_rules", "The classification rules field must not have more than 50 items.");
        }

        for (var index = 0; index < rules.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"classification_rules.{index}.");
            var rule = rules[index];
            TransferPricingChecks.OneOf(context, prefix + "classification", rule.Classification, TransferPricingVocabulary.CostClassifications);
            if (rule.Match.Count == 0)
            {
                TransferPricingChecks.Missing(context, prefix + "match");
            }

            foreach (var (key, value) in rule.Match)
            {
                TransferPricingChecks.MaxLength(context, prefix + "match." + key, value, string.Equals(key, "keyword", StringComparison.Ordinal) ? 120 : 40);
                if (string.Equals(key, "cost_center_id", StringComparison.Ordinal) && !Guid.TryParseExact(value, "D", out _))
                {
                    context.AddFailure(prefix + "match.cost_center_id", "The cost center id field must be a valid UUID.");
                }
            }
        }
    }
}
