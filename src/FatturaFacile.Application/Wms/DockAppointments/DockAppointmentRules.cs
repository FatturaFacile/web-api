// <copyright file="DockAppointmentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// The field rules of the dock appointment form, worded like the Laravel "DockAppointmentRequest". A creation requires the door, the
/// carrier, the direction and the slot, a change only validates the fields it sends.
/// </summary>
public static class DockAppointmentRules
{
    private static readonly string[] Directions = [WmsDockDirections.Inbound, WmsDockDirections.Outbound];

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="dockDoorId">The door (creation only).</param>
    /// <param name="creating">Whether the appointment is created (the door, the carrier, the direction and the slot are required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, IDockAppointmentBody body, Optional<Guid?> dockDoorId, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        if (creating)
        {
            _ = ContractRules.Filled(failures, "dock_door_id", dockDoorId, Presence.Required);
        }

        ContractRules.Text(failures, "carrier_name", body.CarrierName, presence, DockAppointment.CarrierNameMaxLength);
        ContractRules.Text(failures, "reference", body.Reference, Presence.Optional, DockAppointment.ReferenceMaxLength);
        ContractRules.OneOf(failures, "direction", body.Direction, presence, Directions);
        _ = ContractRules.Filled(failures, "starts_at", body.StartsAt, presence);
        _ = ContractRules.Filled(failures, "ends_at", body.EndsAt, presence);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, DockAppointment.NotesMaxLength);
        if (body.StartsAt.Value is { } start && body.EndsAt.Value is { } end && end <= start)
        {
            ContractRules.Add(failures, "ends_at", "The end of the slot must be after its start.");
        }
    }
}
