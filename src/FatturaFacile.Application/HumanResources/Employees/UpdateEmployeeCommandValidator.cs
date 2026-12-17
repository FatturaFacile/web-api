// <copyright file="UpdateEmployeeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Validates <see cref="UpdateEmployeeCommand"/>.</summary>
public sealed class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateEmployeeCommandValidator"/> class.</summary>
    public UpdateEmployeeCommandValidator()
    {
        this.Check<UpdateEmployeeCommand>((command, failures) => EmployeeValidation.Check(failures, command));
    }
}
