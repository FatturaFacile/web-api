// <copyright file="MarkDockForceMajeureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="MarkDockForceMajeureCommand"/>.</summary>
public sealed class MarkDockForceMajeureCommandValidator : AbstractValidator<MarkDockForceMajeureCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MarkDockForceMajeureCommandValidator"/> class.</summary>
    public MarkDockForceMajeureCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().MaximumLength(500).OverridePropertyName("reason");
    }
}
