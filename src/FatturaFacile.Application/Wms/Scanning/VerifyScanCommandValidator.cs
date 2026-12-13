// <copyright file="VerifyScanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Scanning.Workflows;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Validates <see cref="VerifyScanCommand"/>.
/// </summary>
public sealed class VerifyScanCommandValidator : AbstractValidator<VerifyScanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyScanCommandValidator"/> class.</summary>
    /// <param name="warehouses">The warehouses.</param>
    public VerifyScanCommandValidator(IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        this.Check((command, failures) =>
        {
            if (string.IsNullOrWhiteSpace(command.Data.Scan))
            {
                ContractRules.Add(failures, "scan", "The scan field is required.");
            }

            foreach (var (field, message) in ScanFlowDataRules.Check(command.Data))
            {
                ContractRules.Add(failures, field, message);
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.Data.WarehouseId is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            }
        });
    }
}
