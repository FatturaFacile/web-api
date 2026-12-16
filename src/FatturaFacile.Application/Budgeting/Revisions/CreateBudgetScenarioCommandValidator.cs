// <copyright file="CreateBudgetScenarioCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Validates <see cref="CreateBudgetScenarioCommand"/>.</summary>
public sealed class CreateBudgetScenarioCommandValidator : AbstractValidator<CreateBudgetScenarioCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBudgetScenarioCommandValidator"/> class.</summary>
    public CreateBudgetScenarioCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 160);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 2000);
            ContractRules.OneOf(failures, "scenario_kind", command.ScenarioKind, Presence.Required, BudgetScenarioKinds.All);
            ContractRules.Amount(failures, "adjustment_percent", command.AdjustmentPercent, Presence.Optional, -100m, 1000m);
        });
    }
}
