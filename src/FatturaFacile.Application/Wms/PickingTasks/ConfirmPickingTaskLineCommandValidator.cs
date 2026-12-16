// <copyright file="ConfirmPickingTaskLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Validates <see cref="ConfirmPickingTaskLineCommand"/>.</summary>
public sealed class ConfirmPickingTaskLineCommandValidator : AbstractValidator<ConfirmPickingTaskLineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConfirmPickingTaskLineCommandValidator"/> class.</summary>
    public ConfirmPickingTaskLineCommandValidator()
    {
        this.Check((command, failures) =>
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, min: 0m, max: PickingTaskRules.MaxQuantity, minExclusive: true));
    }
}
