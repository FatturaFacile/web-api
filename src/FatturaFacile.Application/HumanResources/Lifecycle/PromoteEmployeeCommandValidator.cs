// <copyright file="PromoteEmployeeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Validates <see cref="PromoteEmployeeCommand"/>.</summary>
public sealed class PromoteEmployeeCommandValidator : AbstractValidator<PromoteEmployeeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PromoteEmployeeCommandValidator"/> class.</summary>
    /// <param name="rules">The reference rules.</param>
    public PromoteEmployeeCommandValidator(LifecycleValidation rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        this.Check<PromoteEmployeeCommand>((command, failures) =>
        {
            ContractRules.Amount(failures, "new_base_annual_salary", command.NewBaseAnnualSalary, Presence.Required, 0m, LifecycleValidation.MaxSalary);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 500);
        });
        this.CheckLookups<PromoteEmployeeCommand>(rules.CheckAsync);
    }
}
