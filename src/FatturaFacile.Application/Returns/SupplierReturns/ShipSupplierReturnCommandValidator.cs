// <copyright file="ShipSupplierReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Validates <see cref="ShipSupplierReturnCommand"/> (Laravel "SupplierReturnShipRequest").
/// </summary>
public sealed class ShipSupplierReturnCommandValidator : AbstractValidator<ShipSupplierReturnCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShipSupplierReturnCommandValidator"/> class.
    /// </summary>
    public ShipSupplierReturnCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Optional);
            ContractRules.Text(failures, "carrier", command.Carrier, Presence.Optional, SupplierReturn.TransportMaxLength);
            ContractRules.Text(failures, "tracking_number", command.TrackingNumber, Presence.Optional, SupplierReturn.TransportMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
