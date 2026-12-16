// <copyright file="ShortPickingTaskLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Validates <see cref="ShortPickingTaskLineCommand"/>.</summary>
public sealed class ShortPickingTaskLineCommandValidator : AbstractValidator<ShortPickingTaskLineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ShortPickingTaskLineCommandValidator"/> class.</summary>
    public ShortPickingTaskLineCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, min: 0m, max: PickingTaskRules.MaxQuantity);
            ContractRules.OneOf(failures, "reason", command.Reason, Presence.Required, WmsShortReasons.All);
        });
    }
}
