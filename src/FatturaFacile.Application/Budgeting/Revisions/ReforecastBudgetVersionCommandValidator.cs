// <copyright file="ReforecastBudgetVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Validates <see cref="ReforecastBudgetVersionCommand"/>.</summary>
public sealed class ReforecastBudgetVersionCommandValidator : AbstractValidator<ReforecastBudgetVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReforecastBudgetVersionCommandValidator"/> class.</summary>
    public ReforecastBudgetVersionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 160);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 2000);
            ClmValidation.Whole(failures, "from_period", command.FromPeriod, Presence.Required, 1, 12);
            ContractRules.OneOf(failures, "mode", command.Mode, Presence.Optional, BudgetReforecastModes.All);
            ContractRules.Amount(failures, "adjustment_percent", command.AdjustmentPercent, Presence.Optional, -100m, 1000m);
        });
    }
}
