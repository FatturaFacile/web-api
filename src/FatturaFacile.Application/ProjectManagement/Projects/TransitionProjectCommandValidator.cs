// <copyright file="TransitionProjectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Validates <see cref="TransitionProjectCommand"/>.</summary>
public sealed class TransitionProjectCommandValidator : AbstractValidator<TransitionProjectCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionProjectCommandValidator"/> class.</summary>
    public TransitionProjectCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(500).OverridePropertyName("reason");
    }
}
