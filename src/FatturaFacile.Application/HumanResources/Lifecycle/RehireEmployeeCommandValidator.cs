// <copyright file="RehireEmployeeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Validates <see cref="RehireEmployeeCommand"/>.</summary>
public sealed class RehireEmployeeCommandValidator : AbstractValidator<RehireEmployeeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RehireEmployeeCommandValidator"/> class.</summary>
    public RehireEmployeeCommandValidator()
    {
        this.Check<RehireEmployeeCommand>((command, failures) => ContractRules.Amount(failures, "new_base_annual_salary", command.NewBaseAnnualSalary, Presence.Optional, 0m, LifecycleValidation.MaxSalary));
    }
}
