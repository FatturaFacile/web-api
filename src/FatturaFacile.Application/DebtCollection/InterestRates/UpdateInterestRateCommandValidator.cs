// <copyright file="UpdateInterestRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Validates <see cref="UpdateInterestRateCommand"/>.</summary>
public sealed class UpdateInterestRateCommandValidator : AbstractValidator<UpdateInterestRateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateInterestRateCommandValidator"/> class.</summary>
    public UpdateInterestRateCommandValidator()
    {
        this.Check((command, failures) => InterestRateRules.Check(failures, command));
    }
}
