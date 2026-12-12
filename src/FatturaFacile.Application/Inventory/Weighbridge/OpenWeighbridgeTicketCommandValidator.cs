// <copyright file="OpenWeighbridgeTicketCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Validates <see cref="OpenWeighbridgeTicketCommand"/>.
/// </summary>
public sealed class OpenWeighbridgeTicketCommandValidator : AbstractValidator<OpenWeighbridgeTicketCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OpenWeighbridgeTicketCommandValidator"/> class.
    /// </summary>
    /// <param name="rules">The weighing rules.</param>
    public OpenWeighbridgeTicketCommandValidator(WeighbridgeTicketRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "weighbridge_vehicle_id", command.WeighbridgeVehicleId, Presence.Required);
            ContractRules.OneOf(failures, "direction", command.Direction, Presence.Required, WeighbridgeTicket.Directions);
            WeighbridgeTicketRules.CheckWeight(failures, command);
        });
        this.CheckLookups((command, failures, cancellationToken) =>
            rules.CheckRecordsAsync(failures, command, command.WeighbridgeVehicleId.Value, command.ContactId.Value, command.StockItemId.Value, cancellationToken));
    }
}
