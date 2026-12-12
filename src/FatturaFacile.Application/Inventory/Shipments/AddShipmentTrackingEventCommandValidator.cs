// <copyright file="AddShipmentTrackingEventCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Validates <see cref="AddShipmentTrackingEventCommand"/>.
/// </summary>
public sealed class AddShipmentTrackingEventCommandValidator : AbstractValidator<AddShipmentTrackingEventCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddShipmentTrackingEventCommandValidator"/> class.
    /// </summary>
    public AddShipmentTrackingEventCommandValidator()
    {
        this.Required(c => c.Status.Value, "status");
        this.OneOf(c => c.Status.Value, "status", Shipment.Statuses);
        this.MaxLength(c => c.Description.Value, "description", ShipmentTrackingEvent.DescriptionMaxLength);
        this.MaxLength(c => c.Location.Value, "location", ShipmentTrackingEvent.LocationMaxLength);
    }
}
