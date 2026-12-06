// <copyright file="InspectGoodsReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Validates the inspection of a goods receipt (Laravel "InspectGoodsReceiptRequest"): at least one result, each naming a
/// distinct receipt line with a released quantity of at most four decimals that is not negative.
/// </summary>
public sealed class InspectGoodsReceiptCommandValidator : AbstractValidator<InspectGoodsReceiptCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InspectGoodsReceiptCommandValidator"/> class.
    /// </summary>
    public InspectGoodsReceiptCommandValidator()
    {
        _ = RuleFor(c => c.Input).Custom((input, context) =>
        {
            var results = input.Results ?? [];
            if (results.Count == 0)
            {
                context.AddFailure("results", "The results field is required.");
            }

            var duplicated = results.Where(r => r.PurchaseReceiptLineId is not null).GroupBy(r => r.PurchaseReceiptLineId).Where(g => g.Skip(1).Any()).Select(g => g.Key).ToHashSet();
            for (var index = 0; index < results.Count; index++)
            {
                var result = results[index];
                var lineField = ResultField(index, "purchase_receipt_line_id");
                FulfilmentValidation.RequiredId(result.PurchaseReceiptLineId, lineField, context);
                if (duplicated.Contains(result.PurchaseReceiptLineId))
                {
                    context.AddFailure(lineField, "The " + lineField.Replace('_', ' ') + " field has a duplicate value.");
                }

                var quantityField = ResultField(index, "quantity_released");
                if (result.QuantityReleased is null)
                {
                    context.AddFailure(quantityField, "The " + quantityField.Replace('_', ' ') + " field is required.");
                }
                else
                {
                    FulfilmentValidation.NonNegative(result.QuantityReleased, quantityField, decimals: 4, context);
                }

                FulfilmentValidation.OptionalText(result.Notes, ResultField(index, "notes"), PurchaseReceiptLine.InspectionNotesMaxLength, context);
            }
        });
    }

    private static string ResultField(int index, string name) => "results." + index.ToString(CultureInfo.InvariantCulture) + "." + name;
}
