// <copyright file="SaveLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.GroupConsolidation;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="SaveLotCommand"/>.</summary>
public sealed class SaveLotCommandValidator : AbstractValidator<SaveLotCommand>
{
    private const decimal MaxAmount = 99_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="SaveLotCommandValidator"/> class.</summary>
    public SaveLotCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveLotCommand command, ValidationContext<SaveLotCommand> context)
    {
        var creating = command.LotId is null;
        TransferPricingChecks.Required(context, "kind", command.Kind, 12, creating);
        TransferPricingChecks.OneOf(context, "kind", command.Kind.Or(fallback: null), GroupConsolidationVocabulary.LotKinds);
        TransferPricingChecks.Required(context, "item_reference", command.ItemReference, 160, creating);
        TransferPricingChecks.MaxLength(context, "lot_reference", command.LotReference.Or(fallback: null), 160);
        RequireId(context, "seller_node_id", command.SellerNodeId, creating);
        RequireId(context, "buyer_node_id", command.BuyerNodeId, creating);
        TransferPricingChecks.Range(context, "original_quantity", command.OriginalQuantity.Or(fallback: null), 0m, MaxAmount);
        TransferPricingChecks.Range(context, "remaining_quantity", command.RemainingQuantity.Or(fallback: null), 0m, MaxAmount);
        TransferPricingChecks.Range(context, "unit_transfer_price", command.UnitTransferPrice.Or(fallback: null), 0m, MaxAmount);
        TransferPricingChecks.Range(context, "remaining_value", command.RemainingValue.Or(fallback: null), 0m, MaxAmount);
        TransferPricingChecks.Range(context, "seller_carrying_value", command.SellerCarryingValue.Or(fallback: null), 0m, MaxAmount);
        TransferPricingChecks.Range(context, "seller_margin_pct", command.SellerMarginPct.Or(fallback: null), -100m, 100m);
        TransferPricingChecks.Range(context, "useful_life_years", command.UsefulLifeYears.Or(fallback: null), 1m, 60m);
        TransferPricingChecks.Range(context, "years_elapsed", command.YearsElapsed.Or(fallback: null), 0m, 60m);
        TransferPricingChecks.Range(context, "buyer_tax_rate_pct", command.BuyerTaxRatePct.Or(fallback: null), 0m, 100m);
    }

    private static void RequireId(ValidationContext<SaveLotCommand> context, string field, Messaging.Optional<Guid?> value, bool creating)
    {
        if ((creating || value.HasValue) && value.Value is null)
        {
            TransferPricingChecks.Missing(context, field);
        }
    }
}
