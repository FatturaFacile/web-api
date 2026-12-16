// <copyright file="VentilatePackingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="VentilatePackingQuery"/>.</summary>
public sealed class VentilatePackingQueryValidator : AbstractValidator<VentilatePackingQuery>
{
    /// <summary>Initializes a new instance of the <see cref="VentilatePackingQueryValidator"/> class.</summary>
    /// <param name="lookups">The checks that need the database.</param>
    public VentilatePackingQueryValidator(PackingLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((query, failures) =>
        {
            _ = ContractRules.Filled(failures, "wave_id", query.WaveId, Presence.Required);
            ContractRules.Text(failures, "barcode", query.Barcode, Presence.Required, PackingWorkbenchRules.MaxBarcodeLength);
        });
        this.CheckLookups((query, failures, cancellationToken) => lookups.CheckWaveAsync(failures, query.WaveId, cancellationToken));
    }
}
