// <copyright file="RecordDropshipmentDeliveryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Validates the delivery notice of a dropshipment (Laravel "RecordDropshipmentDeliveryRequest").
/// </summary>
public sealed class RecordDropshipmentDeliveryCommandValidator : AbstractValidator<RecordDropshipmentDeliveryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordDropshipmentDeliveryCommandValidator"/> class.
    /// </summary>
    public RecordDropshipmentDeliveryCommandValidator()
    {
        _ = RuleFor(c => c.Delivery).Custom((delivery, context) =>
        {
            FulfilmentValidation.OptionalText(delivery.DeliveryProofReference, "delivery_proof_reference", 190, context);
            FulfilmentValidation.OptionalText(delivery.SupplierShipmentReference, "supplier_shipment_reference", 120, context);
            var lines = delivery.Lines ?? [];
            for (var index = 0; index < lines.Count; index++)
            {
                FulfilmentValidation.RequiredId(lines[index].PurchaseOrderLineId, FulfilmentValidation.LineField(index, "purchase_order_line_id"), context);
                if (lines[index].QuantityDelivered is null)
                {
                    context.AddFailure(FulfilmentValidation.LineField(index, "quantity_delivered"), "The lines." + index.ToString(CultureInfo.InvariantCulture) + ".quantity delivered field is required.");
                }

                DropshipValidation.GreaterThanZero(lines[index].QuantityDelivered, FulfilmentValidation.LineField(index, "quantity_delivered"), context);
            }
        });
    }
}
