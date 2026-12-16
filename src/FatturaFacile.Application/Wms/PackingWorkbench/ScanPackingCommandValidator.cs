// <copyright file="ScanPackingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="ScanPackingCommand"/>.</summary>
public sealed class ScanPackingCommandValidator : AbstractValidator<ScanPackingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ScanPackingCommandValidator"/> class.</summary>
    /// <param name="lookups">The checks that need the database.</param>
    public ScanPackingCommandValidator(PackingLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "station_id", command.StationId, Presence.Required);
            ContractRules.Text(failures, "barcode", command.Barcode, Presence.Required, PackingWorkbenchRules.MaxBarcodeLength);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckStationAsync(failures, command.StationId, cancellationToken));
    }
}
