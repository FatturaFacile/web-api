// <copyright file="RecordInternalTransferCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.ResponsibilityCenters;
using FluentValidation;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Validates <see cref="RecordInternalTransferCommand"/>; the centers and the price are checked by the handler.</summary>
public sealed class RecordInternalTransferCommandValidator : AbstractValidator<RecordInternalTransferCommand>
{
    private const decimal Maximum = 999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="RecordInternalTransferCommandValidator"/> class.</summary>
    public RecordInternalTransferCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(RecordInternalTransferCommand command, ValidationContext<RecordInternalTransferCommand> context)
    {
        if (command.FromCenterId is null)
        {
            TransferPricingChecks.Missing(context, "from_center_id");
        }

        if (command.ToCenterId is null)
        {
            TransferPricingChecks.Missing(context, "to_center_id");
        }

        if (command.TransferDate is null)
        {
            TransferPricingChecks.Missing(context, "transfer_date");
        }

        if (string.IsNullOrWhiteSpace(command.Description))
        {
            TransferPricingChecks.Missing(context, "description");
        }

        if (command.UnitCost is null)
        {
            TransferPricingChecks.Missing(context, "unit_cost");
        }

        if (command.Quantity <= 0m)
        {
            context.AddFailure("quantity", "The quantity field must be greater than 0.");
        }

        TransferPricingChecks.MaxLength(context, "description", command.Description, 255);
        TransferPricingChecks.MaxLength(context, "reference", command.Reference, 120);
        TransferPricingChecks.OneOf(context, "pricing_rule", command.PricingRule, ResponsibilityCenterVocabulary.PricingRules);
        TransferPricingChecks.Range(context, "quantity", command.Quantity, 0m, Maximum);
        TransferPricingChecks.Range(context, "unit_cost", command.UnitCost, 0m, Maximum);
        TransferPricingChecks.Range(context, "markup_pct", command.MarkupPct, 0m, 1000m);
        TransferPricingChecks.Range(context, "transfer_price", command.TransferPrice, 0m, Maximum);
    }
}
