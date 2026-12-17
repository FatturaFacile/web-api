// <copyright file="UpdateSalaryComponentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Validates <see cref="UpdateSalaryComponentCommand"/>.</summary>
public sealed class UpdateSalaryComponentCommandValidator : AbstractValidator<UpdateSalaryComponentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateSalaryComponentCommandValidator"/> class.</summary>
    public UpdateSalaryComponentCommandValidator()
    {
        this.Check<UpdateSalaryComponentCommand>((command, failures) => ContractValidation.Component(failures, command, Presence.RequiredWhenSent));
    }
}
