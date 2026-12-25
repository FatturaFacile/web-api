// <copyright file="SaveResponsibilityCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.ResponsibilityCenters;
using FluentValidation;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Validates <see cref="SaveResponsibilityCenterCommand"/>; references and the hierarchy are checked by the handler.</summary>
public sealed class SaveResponsibilityCenterCommandValidator : AbstractValidator<SaveResponsibilityCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveResponsibilityCenterCommandValidator"/> class.</summary>
    public SaveResponsibilityCenterCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveResponsibilityCenterCommand command, ValidationContext<SaveResponsibilityCenterCommand> context)
    {
        var creating = command.Id is null;
        TransferPricingChecks.Required(context, "code", command.Code, 40, creating);
        TransferPricingChecks.Required(context, "name", command.Name, 160, creating);
        TransferPricingChecks.Required(context, "center_type", command.CenterType, 16, creating);
        TransferPricingChecks.MaxLength(context, "description", command.Description.Value, 5000);
        TransferPricingChecks.MaxLength(context, "manager_name", command.ManagerName.Value, 160);
        TransferPricingChecks.OneOf(context, "center_type", command.CenterType.Value, ResponsibilityCenterVocabulary.CenterTypes);
        TransferPricingChecks.OneOf(context, "currency", command.Currency.Value, ResponsibilityCenterVocabulary.Currencies);
        TransferPricingChecks.OneOf(context, "internal_transfer_pricing_rule", command.InternalTransferPricingRule.Value, ResponsibilityCenterVocabulary.PricingRules);
        TransferPricingChecks.Range(context, "invested_capital", command.InvestedCapital.Value, 0m, 999_999_999_999m);
        TransferPricingChecks.Range(context, "internal_markup_pct", command.InternalMarkupPct.Value, 0m, 1000m);
    }
}
