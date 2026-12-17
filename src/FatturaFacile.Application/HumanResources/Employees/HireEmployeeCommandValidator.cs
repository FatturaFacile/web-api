// <copyright file="HireEmployeeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Validates <see cref="HireEmployeeCommand"/>.</summary>
public sealed class HireEmployeeCommandValidator : AbstractValidator<HireEmployeeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="HireEmployeeCommandValidator"/> class.</summary>
    /// <param name="rules">The employee rules.</param>
    public HireEmployeeCommandValidator(EmployeeValidation rules)
    {
        this.Check<HireEmployeeCommand>((command, failures) => EmployeeValidation.Check(failures, command));
        this.CheckLookups<HireEmployeeCommand>((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
