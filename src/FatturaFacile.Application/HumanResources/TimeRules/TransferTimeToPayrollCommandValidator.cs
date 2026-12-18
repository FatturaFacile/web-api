// <copyright file="TransferTimeToPayrollCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="TransferTimeToPayrollCommand"/>.</summary>
public sealed class TransferTimeToPayrollCommandValidator : AbstractValidator<TransferTimeToPayrollCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransferTimeToPayrollCommandValidator"/> class.</summary>
    public TransferTimeToPayrollCommandValidator()
    {
        this.Check<TransferTimeToPayrollCommand>((command, failures) => TimeRulesValidation.Period(failures, command.Year, command.Month));
    }
}
