// <copyright file="PushScanEventsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Validates <see cref="PushScanEventsCommand"/>.
/// </summary>
public sealed class PushScanEventsCommandValidator : AbstractValidator<PushScanEventsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PushScanEventsCommandValidator"/> class.</summary>
    /// <param name="warehouses">The warehouses.</param>
    public PushScanEventsCommandValidator(IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        this.Check((command, failures) =>
        {
            if (command.Events is not { Count: > 0 and <= PushScanEventsCommand.MaxEvents } events)
            {
                ContractRules.Add(failures, "events", "The events field must list between 1 and 500 events.");
                return;
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < events.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"events.{index}.");
                if (events[index] is not { } input)
                {
                    ContractRules.Add(failures, prefix + "client_event_uuid", "The event is required.");
                    continue;
                }

                foreach (var (field, message) in ScanEventRules.Check(input))
                {
                    ContractRules.Add(failures, prefix + field, message);
                }

                if (input.SequenceNumber is null)
                {
                    ContractRules.Add(failures, prefix + "sequence_number", "The sequence_number field is required.");
                }

                if (input.ScannedAt is null)
                {
                    ContractRules.Add(failures, prefix + "scanned_at", "The scanned_at field is required.");
                }

                if (input.ClientEventUuid is { } uuid && !seen.Add(uuid))
                {
                    ContractRules.Add(failures, prefix + "client_event_uuid", "The client_event_uuid field has a duplicate value.");
                }
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            var ids = (command.Events ?? []).Select(e => e?.Payload?.WarehouseId).OfType<Guid>().Distinct().ToList();
            if (ids.Count > 0 && await warehouses.CountAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false) != ids.Count)
            {
                ContractRules.Add(failures, "events", "The selected warehouse id is invalid.");
            }
        });
    }
}
