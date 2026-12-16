// <copyright file="ScanPickingTaskLineQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Validates <see cref="ScanPickingTaskLineQuery"/>.</summary>
public sealed class ScanPickingTaskLineQueryValidator : AbstractValidator<ScanPickingTaskLineQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ScanPickingTaskLineQueryValidator"/> class.</summary>
    public ScanPickingTaskLineQueryValidator()
    {
        this.Check((query, failures) =>
        {
            ContractRules.OneOf(failures, "step", query.Step, Presence.Required, PickingTaskRules.ScanSteps);
            ContractRules.Text(failures, "barcode", query.Barcode, Presence.Required, 255);
        });
    }
}
