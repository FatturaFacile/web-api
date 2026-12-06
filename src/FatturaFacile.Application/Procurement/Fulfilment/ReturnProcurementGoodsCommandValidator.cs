// <copyright file="ReturnProcurementGoodsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Validates a purchase return request (Laravel "ProcessPurchaseReturnRequest"): the receipt must belong to the tenant, a line
/// names an order line unless it names a receipt line, and the quantities are decimals of at most four places.
/// </summary>
public sealed class ReturnProcurementGoodsCommandValidator : AbstractValidator<ReturnProcurementGoodsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReturnProcurementGoodsCommandValidator"/> class.
    /// </summary>
    /// <param name="receipts">The goods receipts of the tenant.</param>
    public ReturnProcurementGoodsCommandValidator(IRepository<PurchaseReceipt> receipts)
    {
        ArgumentNullException.ThrowIfNull(receipts);
        _ = RuleFor(c => c.Input).Custom((input, context) =>
        {
            if (input.ReturnDate is null)
            {
                context.AddFailure("return_date", "The return date field is required.");
            }

            if (input.ReturnType is { Length: > 0 } type && !PurchaseReturnStatuses.Types.Contains(type, StringComparer.Ordinal))
            {
                context.AddFailure("return_type", "The selected return type is invalid.");
            }

            FulfilmentValidation.OptionalText(input.Reason, "reason", PurchaseReturn.ReasonMaxLength, context);
            FulfilmentValidation.OptionalText(input.Notes, "notes", PurchaseReturn.NotesMaxLength, context);
            var lines = input.Lines ?? [];
            if (lines.Count == 0)
            {
                context.AddFailure("lines", "The lines field is required.");
            }

            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                if (line.PurchaseOrderLineId is null && line.PurchaseReceiptLineId is null)
                {
                    context.AddFailure(FulfilmentValidation.LineField(index, "purchase_order_line_id"), "The lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".purchase order line id field is required when lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".purchase receipt line id is not present.");
                }

                FulfilmentValidation.PositiveQuantity(line.QuantityReturned, FulfilmentValidation.LineField(index, "quantity_returned"), context);
                FulfilmentValidation.NonNegative(line.UnitPrice, FulfilmentValidation.LineField(index, "unit_price"), decimals: 4, context);
                FulfilmentValidation.OptionalText(line.Reason, FulfilmentValidation.LineField(index, "reason"), PurchaseReturnLine.ReasonMaxLength, context);
            }
        });
        _ = RuleFor(c => c.Input.PurchaseReceiptId)
            .MustAsync(async (id, cancellationToken) => await receipts.AnyAsync(r => r.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected purchase receipt id is invalid.")
            .When(c => c.Input.PurchaseReceiptId is not null)
            .OverridePropertyName("purchase_receipt_id");
    }
}
