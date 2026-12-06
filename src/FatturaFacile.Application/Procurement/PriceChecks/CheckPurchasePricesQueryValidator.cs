// <copyright file="CheckPurchasePricesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// Validates <see cref="CheckPurchasePricesQuery"/>: the order is required, the invoice is required when no lines are sent, the
/// tolerance is not negative and every line has a unit price.
/// </summary>
public sealed class CheckPurchasePricesQueryValidator : AbstractValidator<CheckPurchasePricesQuery>
{
    /// <summary>
    /// The maximum length of an article code.
    /// </summary>
    public const int CodeMaxLength = 100;

    /// <summary>
    /// The maximum length of a description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="CheckPurchasePricesQueryValidator"/> class.
    /// </summary>
    public CheckPurchasePricesQueryValidator()
    {
        _ = RuleFor(q => q.Input.PurchaseOrderId)
            .NotNull()
            .WithMessage("The purchase order id field is required.")
            .OverridePropertyName("purchase_order_id");
        _ = RuleFor(q => q.Input.PassiveInvoiceId)
            .NotNull()
            .WithMessage("The passive invoice id field is required when lines is not present.")
            .When(q => q.Input.Lines is null)
            .OverridePropertyName("passive_invoice_id");
        _ = RuleFor(q => q.Input.TolerancePercent)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("The tolerance percent field must be at least 0.")
            .When(q => q.Input.TolerancePercent is not null)
            .OverridePropertyName("tolerance_percent");
        _ = RuleFor(q => q.Input.Lines)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(q => q.Input.Lines is not null)
            .OverridePropertyName("lines");
        _ = RuleFor(q => q.Input.Lines)
            .Custom((lines, context) => ValidateLines(lines!, context))
            .When(q => q.Input.Lines is { Count: > 0 });
    }

    private static void ValidateLines(IReadOnlyList<PriceCheckLineInput> lines, ValidationContext<CheckPurchasePricesQuery> context)
    {
        for (var index = 0; index < lines.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            if (line.UnitPrice is null)
            {
                context.AddFailure(key + "unit_price", "The lines." + index.ToString(CultureInfo.InvariantCulture) + ".unit price field is required.");
            }

            if (line.Code?.Length > CodeMaxLength)
            {
                context.AddFailure(key + "code", "The lines." + index.ToString(CultureInfo.InvariantCulture) + ".code field must not be greater than 100 characters.");
            }

            if (line.Description?.Length > DescriptionMaxLength)
            {
                context.AddFailure(key + "description", "The lines." + index.ToString(CultureInfo.InvariantCulture) + ".description field must not be greater than 1000 characters.");
            }
        }
    }
}
