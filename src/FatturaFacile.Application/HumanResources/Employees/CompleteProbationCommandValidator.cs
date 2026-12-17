// <copyright file="CompleteProbationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Validates <see cref="CompleteProbationCommand"/>.</summary>
public sealed class CompleteProbationCommandValidator : AbstractValidator<CompleteProbationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteProbationCommandValidator"/> class.</summary>
    public CompleteProbationCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
    }
}
