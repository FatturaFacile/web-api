// <copyright file="AddSalaryComponentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Validates <see cref="AddSalaryComponentCommand"/>.</summary>
public sealed class AddSalaryComponentCommandValidator : AbstractValidator<AddSalaryComponentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddSalaryComponentCommandValidator"/> class.</summary>
    public AddSalaryComponentCommandValidator()
    {
        this.Check<AddSalaryComponentCommand>((command, failures) => ContractValidation.Component(failures, command, Presence.Required));
    }
}
