// <copyright file="ReceiveProcurementGoodsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Validates a goods receipt request (Laravel "ProcessGoodsReceiptRequest"): the quantities are decimals of at most four
/// places, the warehouse must belong to the tenant and the receipt number is prohibited.
/// </summary>
public sealed class ReceiveProcurementGoodsCommandValidator : AbstractValidator<ReceiveProcurementGoodsCommand>
{
    private static readonly string[] InspectionStatuses = ["passed", "failed", "conditional"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ReceiveProcurementGoodsCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses of the tenant.</param>
    public ReceiveProcurementGoodsCommandValidator(IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        _ = RuleFor(c => c.Input).Custom((input, context) =>
        {
            FulfilmentValidation.RequiredText(input.SupplierDeliveryNoteRef, "supplier_delivery_note_ref", PurchaseReceipt.DeliveryNoteMaxLength, context);
            if (input.ReceivedDate is null)
            {
                context.AddFailure("received_date", "The received date field is required.");
            }

            if (!string.IsNullOrEmpty(input.ReceiptNumber))
            {
                context.AddFailure("receipt_number", "The receipt number field is prohibited.");
            }

            if (input.InspectionStatus is { Length: > 0 } status && !InspectionStatuses.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("inspection_status", "The selected inspection status is invalid.");
            }

            FulfilmentValidation.OptionalText(input.Notes, "notes", PurchaseReceipt.NotesMaxLength, context);
            Lines(input, context);
        });
        _ = RuleFor(c => c.Input.WarehouseId)
            .MustAsync(async (id, cancellationToken) => await warehouses.AnyAsync(w => w.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected warehouse id is invalid.")
            .When(c => c.Input.WarehouseId is not null)
            .OverridePropertyName("warehouse_id");
    }

    private static void Lines(ReceiptInput input, ValidationContext<ReceiveProcurementGoodsCommand> context)
    {
        var lines = input.Lines ?? [];
        if (lines.Count == 0)
        {
            context.AddFailure("lines", "The lines field is required.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            FulfilmentValidation.RequiredId(line.PurchaseOrderLineId, FulfilmentValidation.LineField(index, "purchase_order_line_id"), context);
            FulfilmentValidation.PositiveQuantity(line.QuantityReceived, FulfilmentValidation.LineField(index, "quantity_received"), context);
            FulfilmentValidation.NonNegative(line.QuantityAccepted, FulfilmentValidation.LineField(index, "quantity_accepted"), decimals: 4, context);
            FulfilmentValidation.NonNegative(line.QuantityRejected, FulfilmentValidation.LineField(index, "quantity_rejected"), decimals: 4, context);
            FulfilmentValidation.OptionalText(line.LotNumber, FulfilmentValidation.LineField(index, "lot_number"), PurchaseReceiptLine.IdentifierMaxLength, context);
            FulfilmentValidation.OptionalText(line.SerialNumber, FulfilmentValidation.LineField(index, "serial_number"), PurchaseReceiptLine.IdentifierMaxLength, context);
            FulfilmentValidation.OptionalText(line.RejectionReason, FulfilmentValidation.LineField(index, "rejection_reason"), PurchaseReceiptLine.ReasonMaxLength, context);
            Serials(line, index, context);
        }
    }

    private static void Serials(ReceiptLineInput line, int index, ValidationContext<ReceiveProcurementGoodsCommand> context)
    {
        var serials = line.SerialNumbers ?? [];
        for (var position = 0; position < serials.Count; position++)
        {
            var field = FulfilmentValidation.LineField(index, "serial_numbers") + "." + position.ToString(System.Globalization.CultureInfo.InvariantCulture);
            FulfilmentValidation.OptionalText(serials[position], field, PurchaseReceiptLine.IdentifierMaxLength, context);
            if (serials.Take(position).Contains(serials[position], StringComparer.Ordinal))
            {
                context.AddFailure(field, $"The {field.Replace('_', ' ')} field has a duplicate value.");
            }
        }
    }
}
