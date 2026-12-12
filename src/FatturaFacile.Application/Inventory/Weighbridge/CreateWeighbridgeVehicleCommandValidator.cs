// <copyright file="CreateWeighbridgeVehicleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Validates <see cref="CreateWeighbridgeVehicleCommand"/>.
/// </summary>
public sealed class CreateWeighbridgeVehicleCommandValidator : AbstractValidator<CreateWeighbridgeVehicleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateWeighbridgeVehicleCommandValidator"/> class.
    /// </summary>
    /// <param name="vehicles">The vehicle cards.</param>
    /// <param name="contacts">The contacts.</param>
    public CreateWeighbridgeVehicleCommandValidator(IRepository<WeighbridgeVehicle> vehicles, IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(vehicles);
        ArgumentNullException.ThrowIfNull(contacts);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "license_plate", command.LicensePlate, Presence.Required, WeighbridgeVehicle.PlateMaxLength);
            ContractRules.Text(failures, "card_number", command.CardNumber, Presence.Optional, WeighbridgeVehicle.CardMaxLength);
            ContractRules.Amount(failures, "stored_tare_kg", command.StoredTareKg, Presence.Optional, min: 0m, max: null, minExclusive: true);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, WeighbridgeVehicle.NotesMaxLength);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.LicensePlate.Value is { Length: > 0 and <= WeighbridgeVehicle.PlateMaxLength } plate
                && await vehicles.AnyAsync(v => v.LicensePlate == plate, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "license_plate", "The license plate has already been taken.");
            }

            if (command.ContactId.Value is { } contact && !await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "contact_id", "The selected contact id is invalid.");
            }
        });
    }
}
