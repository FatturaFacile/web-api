// <copyright file="PickingCartRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// The field rules of a picking cart (the Laravel "PickingCartRequest").
/// </summary>
public static class PickingCartRules
{
    /// <summary>
    /// Checks the fields shared by the create and the update.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the cart is being created; the code and the slot count are then required.</param>
    public static void Check(ICollection<ValidationFailure> failures, IPickingCartBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, presence, PickingCart.CodeMaxLength);
        WmsRules.CodeFormat(failures, "code", body.Code);
        ContractRules.Text(failures, "barcode", body.Barcode, Presence.Optional, PickingCart.BarcodeMaxLength);
        ContractRules.WholeNumber(failures, "slot_count", body.SlotCount, presence, 1);
        if (body.SlotCount.Value is { } slots && slots > PickingCart.MaxSlots)
        {
            ContractRules.Add(failures, "slot_count", $"The slot count field must not be greater than {PickingCart.MaxSlots}.");
        }

        ContractRules.OneOf(failures, "status", body.Status, Presence.Optional, WmsCartStatuses.All);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, PickingCart.NotesMaxLength);
    }
}
