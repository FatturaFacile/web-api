// <copyright file="CreateRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates a stored simulation.</summary>
public sealed class CreateRunCommandValidator : AbstractValidator<CreateRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRunCommandValidator"/> class.</summary>
    public CreateRunCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => RunInputChecks.Validate(command.Input, context));
    }
}
