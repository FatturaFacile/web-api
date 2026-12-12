// <copyright file="MoveLoadUnitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates <see cref="MoveLoadUnitCommand"/>.
/// </summary>
public sealed class MoveLoadUnitCommandValidator : AbstractValidator<MoveLoadUnitCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MoveLoadUnitCommandValidator"/> class.
    /// </summary>
    /// <param name="bins">The bins.</param>
    public MoveLoadUnitCommandValidator(IRepository<WarehouseBin> bins)
    {
        ArgumentNullException.ThrowIfNull(bins);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "destination_bin_id", command.DestinationBinId, Presence.Required);
            ContractRules.Text(failures, "scanned_source_barcode", command.ScannedSourceBarcode, Presence.Optional, 100);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.DestinationBinId.Value is { } bin && !await bins.AnyAsync(b => b.Id == bin, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "destination_bin_id", "The selected destination bin id is invalid.");
            }
        });
    }
}
