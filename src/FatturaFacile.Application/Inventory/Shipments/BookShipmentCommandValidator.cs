// <copyright file="BookShipmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Validates <see cref="BookShipmentCommand"/> (the legacy "BookShipmentRequest"). The packing list is not checked: the packing lists are
/// not part of the API yet.
/// </summary>
public sealed class BookShipmentCommandValidator : AbstractValidator<BookShipmentCommand>
{
    /// <summary>
    /// The maximum length of a service code.
    /// </summary>
    public const int ServiceCodeMaxLength = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="BookShipmentCommandValidator"/> class.
    /// </summary>
    /// <param name="carriers">The carriers.</param>
    /// <param name="deliveryNotes">The delivery notes.</param>
    public BookShipmentCommandValidator(IRepository<ShippingCarrier> carriers, IRepository<DeliveryNote> deliveryNotes)
    {
        this.Required(c => c.ShippingCarrierId.Value, "shipping_carrier_id");
        this.Exists(c => c.ShippingCarrierId.Value, "shipping_carrier_id", carriers);
        this.Exists(c => c.DeliveryNoteId.Value, "delivery_note_id", deliveryNotes);
        this.OneOf(c => c.LabelFormat.Value, "label_format", CarrierDrivers.BookableLabelFormats);
        this.MaxLength(c => c.ServiceCode.Value, "service_code", ServiceCodeMaxLength);
        _ = RuleFor(c => c.ServiceCode.Value)
            .Must(code => code?.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_') ?? true)
            .WithMessage("The service code field must only contain letters, numbers, dashes and underscores.")
            .OverridePropertyName("service_code");
        this.BetweenInt(c => c.PackagesCount.Value, "packages_count", 1, int.MaxValue);
        this.Between(c => c.GrossWeightKg.Value, "gross_weight_kg", min: 0m, max: null);
        _ = RuleFor(c => c.Recipient.Value)
            .NotNull()
            .WithMessage("The recipient field is required.")
            .OverridePropertyName("recipient");
        _ = When(c => c.Recipient.Value is not null, () => RuleFor(c => c.Recipient.Value!).Custom((recipient, context) => CarrierRecipientRules.Check(recipient, context)));
    }
}
