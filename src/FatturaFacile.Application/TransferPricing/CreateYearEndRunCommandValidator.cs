// <copyright file="CreateYearEndRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="CreateYearEndRunCommand"/>.</summary>
public sealed class CreateYearEndRunCommandValidator : AbstractValidator<CreateYearEndRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateYearEndRunCommandValidator"/> class.</summary>
    public CreateYearEndRunCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => YearEndChecks.Validate(command.Input, context));
    }
}
