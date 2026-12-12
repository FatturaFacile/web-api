// <copyright file="WeighbridgeTicketRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// The field rules and database checks shared by the weighings of a ticket (the legacy "WeighbridgeTicketRequest").
/// </summary>
/// <param name="readings">The device readings.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="items">The stock items.</param>
/// <param name="vehicles">The vehicle cards.</param>
public sealed class WeighbridgeTicketRules(
    IRepository<WeighbridgeReading> readings,
    IRepository<Contact> contacts,
    IRepository<StockItem> items,
    IRepository<WeighbridgeVehicle> vehicles)
{
    /// <summary>
    /// Checks the weight fields.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The weight fields.</param>
    public static void CheckWeight(ICollection<ValidationFailure> failures, IWeighbridgeWeighingBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Amount(failures, "weight_kg", body.WeightKg, Presence.Optional, min: 0m, max: null, minExclusive: true);
    }

    /// <summary>
    /// Checks that the records a weighing names exist.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The weight fields.</param>
    /// <param name="vehicleId">The vehicle card, when the weighing names one.</param>
    /// <param name="contactId">The contact, when the weighing names one.</param>
    /// <param name="itemId">The stock item, when the weighing names one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckRecordsAsync(ICollection<ValidationFailure> failures, IWeighbridgeWeighingBody body, Guid? vehicleId, Guid? contactId, Guid? itemId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckRecordsCoreAsync(failures, body, (vehicleId, contactId, itemId), cancellationToken);
    }

    private async Task CheckRecordsCoreAsync(ICollection<ValidationFailure> failures, IWeighbridgeWeighingBody body, (Guid? VehicleId, Guid? ContactId, Guid? ItemId) records, CancellationToken cancellationToken)
    {
        var (vehicleId, contactId, itemId) = records;
        if (vehicleId is { } vehicle && !await vehicles.AnyAsync(v => v.Id == vehicle, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "weighbridge_vehicle_id", "The selected weighbridge vehicle id is invalid.");
        }

        if (contactId is { } contact && !await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "contact_id", "The selected contact id is invalid.");
        }

        if (itemId is { } item && !await items.AnyAsync(i => i.Id == item, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "stock_item_id", "The selected stock item id is invalid.");
        }

        if (body.ReadingId.Value is { } reading && !await readings.AnyAsync(r => r.Id == reading, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "reading_id", "The selected reading id is invalid.");
        }
    }
}
