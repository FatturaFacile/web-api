// <copyright file="SaveDriverMatrixCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>Validates <see cref="SaveDriverMatrixCommand"/>.</summary>
public sealed class SaveDriverMatrixCommandValidator : AbstractValidator<SaveDriverMatrixCommand>
{
    private const int MaxCells = 2000;

    /// <summary>Initializes a new instance of the <see cref="SaveDriverMatrixCommandValidator"/> class.</summary>
    public SaveDriverMatrixCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ClmValidation.Whole(failures, "period_year", command.PeriodYear, Presence.Required, 2000, 2100);
            ClmValidation.Whole(failures, "period_month", command.PeriodMonth, Presence.Required, 1, 12);
            if (command.Cells.Count is 0 or > MaxCells)
            {
                ContractRules.Add(failures, "cells", "The cells field must have between 1 and 2000 items.");
                return;
            }

            for (var index = 0; index < command.Cells.Count; index++)
            {
                CheckCell(failures, "cells." + index.ToString(CultureInfo.InvariantCulture) + ".", command.Cells[index]);
            }
        });
    }

    private static void CheckCell(ICollection<ValidationFailure> failures, string prefix, DriverMatrixCellInput cell)
    {
        _ = ContractRules.Filled(failures, prefix + "source_cost_center_id", cell.SourceCostCenterId, Presence.Required);
        _ = ContractRules.Filled(failures, prefix + "target_cost_center_id", cell.TargetCostCenterId, Presence.Required);
        ContractRules.Amount(failures, prefix + "driver_quantity", cell.DriverQuantity, Presence.Optional, 0m, 1_000_000_000_000m);
        ContractRules.Amount(failures, prefix + "allocation_percentage", cell.AllocationPercentage, Presence.Optional, 0m, 100m);
    }
}
