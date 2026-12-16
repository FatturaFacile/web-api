// <copyright file="ScanWmsCountBurstCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Scanning.Sync;
using FluentValidation;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>Validates <see cref="ScanWmsCountBurstCommand"/>.</summary>
public sealed class ScanWmsCountBurstCommandValidator : AbstractValidator<ScanWmsCountBurstCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ScanWmsCountBurstCommandValidator"/> class.</summary>
    public ScanWmsCountBurstCommandValidator()
    {
        this.Check((command, failures) =>
        {
            foreach (var (field, message) in ScanEventRules.Check(command.Body.ToEvent(command.SessionId)))
            {
                ContractRules.Add(failures, field.Replace("payload.", string.Empty, StringComparison.Ordinal), message);
            }

            if (command.Body.Scans is not { Count: > 0 })
            {
                ContractRules.Add(failures, "scans", "The scans field is required.");
            }
        });
    }
}
