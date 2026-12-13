// <copyright file="CommitScanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Scanning.Sync;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Validates <see cref="CommitScanCommand"/>.
/// </summary>
public sealed class CommitScanCommandValidator : AbstractValidator<CommitScanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CommitScanCommandValidator"/> class.</summary>
    /// <param name="warehouses">The warehouses.</param>
    public CommitScanCommandValidator(IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        this.Check((command, failures) =>
        {
            foreach (var (field, message) in ScanEventRules.Check(command.Event))
            {
                ContractRules.Add(failures, field.Replace("payload.", string.Empty, StringComparison.Ordinal), message);
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.Event.Payload?.WarehouseId is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            }
        });
    }
}
