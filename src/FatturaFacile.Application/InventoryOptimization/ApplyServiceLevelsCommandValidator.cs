// <copyright file="ApplyServiceLevelsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The apply service levels command validator.</summary>
public sealed class ApplyServiceLevelsCommandValidator : AbstractValidator<ApplyServiceLevelsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApplyServiceLevelsCommandValidator"/> class.</summary>
    public ApplyServiceLevelsCommandValidator()
    {
        _ = RuleFor(c => c.ServiceLevels).NotEmpty();
        _ = RuleFor(c => c.ServiceLevels).Must(ServiceLevelRules.Valid).WithMessage("Service levels are given per quadrant, between 50 and 99.99.");
    }
}
