// <copyright file="CreateShipmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Validates a new shipment.
/// </summary>
public sealed class CreateShipmentCommandValidator : AbstractValidator<CreateShipmentCommand>
{
    /// <summary>The most units of one shipment.</summary>
    public const int MaxUnits = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateShipmentCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="services">The carrier services.</param>
    /// <param name="doors">The dock doors.</param>
    public CreateShipmentCommandValidator(IRepository<Warehouse> warehouses, IRepository<CarrierService> services, IRepository<DockDoor> doors)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(doors);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            _ = ContractRules.Filled(failures, "carrier_service_id", command.CarrierServiceId, Presence.Required);
            var units = command.LoadUnitIds.Value;
            if (units is null || units.Count is 0 or > MaxUnits || units.Any(u => !Guid.TryParse(u, out _)))
            {
                ContractRules.Add(failures, "load_unit_ids", "The load unit ids field must list between 1 and 200 valid UUIDs.");
            }

            ContractRules.Text(failures, "recipient.name", command.RecipientName, Presence.Required, WmsShipment.RecipientNameMaxLength);
            ContractRules.Text(failures, "recipient.address", command.RecipientAddress, Presence.Required, WmsShipment.AddressMaxLength);
            ContractRules.Text(failures, "recipient.postal_code", command.RecipientPostalCode, Presence.Required, WmsShipment.PostalCodeMaxLength);
            ContractRules.Text(failures, "recipient.city", command.RecipientCity, Presence.Required, WmsShipment.CityMaxLength);
            ContractRules.Text(failures, "recipient.phone", command.RecipientPhone, Presence.Optional, WmsShipment.PhoneMaxLength);
            ContractRules.Text(failures, "destination_country", command.DestinationCountry, Presence.Required, 2);
            if (command.DestinationCountry.Value is { Length: 1 })
            {
                ContractRules.Add(failures, "destination_country", "The destination country field must be 2 characters.");
            }

            ContractRules.Text(failures, "rate_zone", command.RateZone, Presence.Optional, WmsShipment.RateZoneMaxLength);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            }

            if (command.CarrierServiceId.Value is { } service && !await services.AnyAsync(s => s.Id == service, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "carrier_service_id", "The selected carrier service id is invalid.");
            }

            if (command.DockDoorId.Value is { } door && !await doors.AnyAsync(d => d.Id == door, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "dock_door_id", "The selected dock door id is invalid.");
            }
        });
    }
}
