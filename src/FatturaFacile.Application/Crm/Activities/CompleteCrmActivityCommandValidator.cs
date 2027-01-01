// <copyright file="CompleteCrmActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Validates <see cref="CompleteCrmActivityCommand"/>.</summary>
public sealed class CompleteCrmActivityCommandValidator : AbstractValidator<CompleteCrmActivityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteCrmActivityCommandValidator"/> class.</summary>
    public CompleteCrmActivityCommandValidator()
    {
        _ = RuleFor(c => c.Outcome).MaximumLength(100);
    }
}
