// <copyright file="DockDoorRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// The field rules of the dock door form, worded like the Laravel "DockDoorRequest". A creation requires the warehouse and the code, a
/// change only validates the fields it sends.
/// </summary>
public static class DockDoorRules
{
    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="warehouseId">The warehouse (creation only).</param>
    /// <param name="code">The code.</param>
    /// <param name="name">The name.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="creating">Whether the door is created (the warehouse and the code are required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, Optional<string?> code, Optional<string?> name, Optional<string?> direction, Optional<string?> notes, bool creating)
    {
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        if (creating)
        {
            _ = ContractRules.Filled(failures, "warehouse_id", warehouseId, Presence.Required);
        }

        ContractRules.Text(failures, "code", code, presence, DockDoor.CodeMaxLength);
        ContractRules.Text(failures, "name", name, Presence.Optional, DockDoor.NameMaxLength);
        ContractRules.OneOf(failures, "direction", direction, Presence.Optional, WmsDockDirections.All);
        ContractRules.Text(failures, "notes", notes, Presence.Optional, DockDoor.NotesMaxLength);
    }
}
