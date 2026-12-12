// <copyright file="BillWeighbridgeTicketCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Validates <see cref="BillWeighbridgeTicketCommand"/> (the legacy "BillWeighbridgeTicketRequest").
/// </summary>
public sealed class BillWeighbridgeTicketCommandValidator : AbstractValidator<BillWeighbridgeTicketCommand>
{
    private const string CubicMetres = "m3";

    /// <summary>
    /// Initializes a new instance of the <see cref="BillWeighbridgeTicketCommandValidator"/> class.
    /// </summary>
    /// <param name="lines">The delivery note lines.</param>
    public BillWeighbridgeTicketCommandValidator(IRepository<DeliveryNoteItem> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "delivery_note_item_id", command.DeliveryNoteItemId, Presence.Required);
            ContractRules.OneOf(failures, "billing_uom", command.BillingUom, Presence.Required, WeighbridgeTicket.BillingUnits);
            var cubic = string.Equals(command.BillingUom.Value, CubicMetres, StringComparison.Ordinal);
            ContractRules.Amount(failures, "density_kg_m3", command.DensityKgM3, cubic ? Presence.Required : Presence.Optional, min: 0m, max: null, minExclusive: true);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.DeliveryNoteItemId.Value is { } line && !await lines.AnyAsync(i => i.Id == line, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "delivery_note_item_id", "The selected delivery note item id is invalid.");
            }
        });
    }
}
