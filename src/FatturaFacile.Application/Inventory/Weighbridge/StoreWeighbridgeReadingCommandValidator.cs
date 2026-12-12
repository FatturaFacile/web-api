// <copyright file="StoreWeighbridgeReadingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Validates <see cref="StoreWeighbridgeReadingCommand"/>.
/// </summary>
public sealed class StoreWeighbridgeReadingCommandValidator : AbstractValidator<StoreWeighbridgeReadingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StoreWeighbridgeReadingCommandValidator"/> class.
    /// </summary>
    public StoreWeighbridgeReadingCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "device_code", command.DeviceCode, Presence.Required, WeighbridgeReading.DeviceMaxLength);
            ContractRules.Amount(failures, "weight_kg", command.WeightKg, Presence.Required, min: 0m, max: null);
        });
    }
}
