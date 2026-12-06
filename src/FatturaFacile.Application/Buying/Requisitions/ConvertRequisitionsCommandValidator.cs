// <copyright file="ConvertRequisitionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Validates <see cref="ConvertRequisitionsCommand"/> with the rules of Laravel "ConvertPurchaseRequisitionsRequest": the
/// target is "rfq" or "po", an order needs a supplier, every item names a distinct line with a positive quantity.
/// </summary>
public sealed class ConvertRequisitionsCommandValidator : AbstractValidator<ConvertRequisitionsCommand>
{
    private const int TitleMaxLength = 255;
    private const int NotesMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertRequisitionsCommandValidator"/> class.
    /// </summary>
    public ConvertRequisitionsCommandValidator()
    {
        _ = RuleFor(c => c.TargetType)
            .NotEmpty()
            .WithMessage("The target type field is required.")
            .Must(ConversionTargets.IsKnown)
            .WithMessage("The target type must be rfq or po.")
            .OverridePropertyName("target_type");
        _ = RuleFor(c => c.SupplierId)
            .NotNull()
            .WithMessage("A supplier is required to create a purchase order.")
            .When(c => string.Equals(c.TargetType, ConversionTargets.PurchaseOrder, StringComparison.Ordinal))
            .OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Title)
            .MaximumLength(TitleMaxLength)
            .WithMessage($"The title field must not be greater than {TitleMaxLength} characters.")
            .OverridePropertyName("title");
        _ = RuleFor(c => c.Notes)
            .MaximumLength(NotesMaxLength)
            .WithMessage($"The notes field must not be greater than {NotesMaxLength} characters.")
            .OverridePropertyName("notes");
        _ = RuleFor(c => c.Items)
            .Must(items => items is { Count: > 0 })
            .WithMessage("At least one line to convert is required.")
            .OverridePropertyName("items");
        _ = When(c => c.Items is { Count: > 0 }, () =>
            RuleFor(c => c.Items).Custom((items, context) => ValidateItems(items!, context)));
    }

    private static void ValidateItems(IReadOnlyList<ConversionItem> items, ValidationContext<ConvertRequisitionsCommand> context)
    {
        var seen = new HashSet<Guid>();
        for (var index = 0; index < items.Count; index++)
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var item = items[index];
            if (item.RequisitionLineId == Guid.Empty)
            {
                context.AddFailure(key + "requisition_line_id", "The requisition line id field is required.");
            }
            else if (!seen.Add(item.RequisitionLineId))
            {
                context.AddFailure(key + "requisition_line_id", "The requisition line id field has a duplicate value.");
            }

            if (item.Quantity is null)
            {
                context.AddFailure(key + "quantity", "The quantity field is required.");
            }
            else if (item.Quantity <= 0m)
            {
                context.AddFailure(key + "quantity", "The quantity must be greater than zero.");
            }
        }
    }
}
