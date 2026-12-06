// <copyright file="RecordOrderConfirmationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Validates a supplier confirmation request (Laravel "StorePurchaseOrderConfirmationRequest").
/// </summary>
public sealed class RecordOrderConfirmationCommandValidator : AbstractValidator<RecordOrderConfirmationCommand>
{
    /// <summary>
    /// The maximum length of the confirmation number.
    /// </summary>
    public const int NumberMaxLength = 80;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The maximum length of the reason of a variance.
    /// </summary>
    public const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordOrderConfirmationCommandValidator"/> class.
    /// </summary>
    public RecordOrderConfirmationCommandValidator()
    {
        _ = RuleFor(c => c.Input).Custom((input, context) =>
        {
            FulfilmentValidation.RequiredText(input.ConfirmationNumber, "confirmation_number", NumberMaxLength, context);
            FulfilmentValidation.LooseDate(input.ConfirmedAt, "confirmed_at", context);
            FulfilmentValidation.LooseDate(input.ConfirmedDeliveryDate, "confirmed_delivery_date", context);
            FulfilmentValidation.OptionalText(input.Notes, "notes", NotesMaxLength, context);
            var lines = input.Lines ?? [];
            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                FulfilmentValidation.RequiredId(line.PurchaseOrderLineId, FulfilmentValidation.LineField(index, "purchase_order_line_id"), context);
                FulfilmentValidation.NonNegative(line.ConfirmedQuantity, FulfilmentValidation.LineField(index, "confirmed_quantity"), decimals: 0, context);
                FulfilmentValidation.NonNegative(line.ConfirmedUnitPrice, FulfilmentValidation.LineField(index, "confirmed_unit_price"), decimals: 0, context);
                FulfilmentValidation.LooseDate(line.ConfirmedDeliveryDate, FulfilmentValidation.LineField(index, "confirmed_delivery_date"), context);
                FulfilmentValidation.OptionalText(line.VarianceReason, FulfilmentValidation.LineField(index, "variance_reason"), ReasonMaxLength, context);
            }
        });
    }
}
