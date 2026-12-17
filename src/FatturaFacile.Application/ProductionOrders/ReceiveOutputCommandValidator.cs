// <copyright file="ReceiveOutputCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Validates <see cref="ReceiveOutputCommand"/>.</summary>
public sealed class ReceiveOutputCommandValidator : AbstractValidator<ReceiveOutputCommand>
{
    private const int MaxSerials = 1000;

    /// <summary>Initializes a new instance of the <see cref="ReceiveOutputCommandValidator"/> class.</summary>
    /// <param name="warehouses">The warehouses.</param>
    public ReceiveOutputCommandValidator(IRepository<Warehouse> warehouses)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.WarehouseId.Value is { } id && await warehouses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "warehouse_id");
            }
        });
    }

    private static void Fields(ReceiveOutputCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        ContractRules.Text(failures, "lot_number", command.LotNumber, Presence.Optional, StockLot.LotNumberMaxLength);
        if (command.SerialNumbers.Value is { } serials
            && (serials.Count > MaxSerials
                || serials.Any(s => string.IsNullOrWhiteSpace(s) || s.Length > StockSerialNumber.SerialNumberMaxLength)
                || serials.Distinct(StringComparer.Ordinal).Take(serials.Count + 1).Count() != serials.Count))
        {
            MasterDataRules.Invalid(failures, "serial_numbers");
        }
    }
}
