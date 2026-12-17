// <copyright file="RecordPlantMeterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Validates <see cref="RecordPlantMeterCommand"/>.</summary>
public sealed class RecordPlantMeterCommandValidator : AbstractValidator<RecordPlantMeterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordPlantMeterCommandValidator"/> class.</summary>
    public RecordPlantMeterCommandValidator()
    {
        this.Check((command, failures) =>
        {
            AssetRules.DecimalPlaces(failures, "operating_hours", command.OperatingHours, 2, 0m, 999_999_999_999m);
            ContractRules.WholeNumber(failures, "cycle_count", command.CycleCount, Presence.Optional, 0);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 500);
            if (command.OperatingHours.Value is null && command.CycleCount.Value is null)
            {
                ContractRules.Add(failures, "operating_hours", "The operating hours field is required when cycle count is not present.");
            }
        });
    }
}
