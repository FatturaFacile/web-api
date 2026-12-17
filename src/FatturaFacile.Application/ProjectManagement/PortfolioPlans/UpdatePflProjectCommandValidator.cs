// <copyright file="UpdatePflProjectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="UpdatePflProjectCommand"/>.</summary>
public sealed class UpdatePflProjectCommandValidator : AbstractValidator<UpdatePflProjectCommand>
{
    private const decimal MaxValue = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="UpdatePflProjectCommandValidator"/> class.</summary>
    /// <param name="rules">The portfolio rules.</param>
    public UpdatePflProjectCommandValidator(PflProjectRules rules)
    {
        this.Check((command, failures) =>
        {
            PflProjectRules.Check(failures, command, Presence.RequiredWhenSent, Presence.RequiredWhenSent);
            ContractRules.Amount(failures, "planned_hours", command.PlannedHours, Presence.RequiredWhenSent, 0m, MaxValue);
            ContractRules.Amount(failures, "actual_hours", command.ActualHours, Presence.RequiredWhenSent, 0m, MaxValue);
            ContractRules.Amount(failures, "planned_cost", command.PlannedCost, Presence.RequiredWhenSent, 0m, MaxValue);
            ContractRules.Amount(failures, "actual_cost", command.ActualCost, Presence.RequiredWhenSent, 0m, MaxValue);
            ContractRules.Amount(failures, "planned_revenue", command.PlannedRevenue, Presence.RequiredWhenSent, 0m, MaxValue);
            ContractRules.Amount(failures, "percent_complete", command.PercentComplete, Presence.RequiredWhenSent, 0m, 100m);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, command.Id, cancellationToken));
    }
}
