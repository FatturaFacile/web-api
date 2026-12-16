// <copyright file="RollForwardBudgetVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Validates <see cref="RollForwardBudgetVersionCommand"/>.</summary>
public sealed class RollForwardBudgetVersionCommandValidator : AbstractValidator<RollForwardBudgetVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RollForwardBudgetVersionCommandValidator"/> class.</summary>
    public RollForwardBudgetVersionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Optional, 160);
            ClmValidation.Whole(failures, "shift_months", command.ShiftMonths, Presence.Optional, 1, 12);
            ContractRules.Amount(failures, "adjustment_percent", command.AdjustmentPercent, Presence.Optional, -100m, 1000m);
        });
    }
}
