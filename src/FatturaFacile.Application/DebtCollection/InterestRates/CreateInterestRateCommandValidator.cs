// <copyright file="CreateInterestRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Validates <see cref="CreateInterestRateCommand"/>.</summary>
public sealed class CreateInterestRateCommandValidator : AbstractValidator<CreateInterestRateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateInterestRateCommandValidator"/> class.</summary>
    public CreateInterestRateCommandValidator()
    {
        this.Check((command, failures) => InterestRateRules.Check(failures, command));
    }
}
