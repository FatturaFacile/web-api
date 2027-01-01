// <copyright file="UpdateConsortiumCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The update consortium command validator.</summary>
public sealed class UpdateConsortiumCommandValidator : AbstractValidator<UpdateConsortiumCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateConsortiumCommandValidator"/> class.</summary>
    public UpdateConsortiumCommandValidator()
    {
        _ = RuleFor(c => c.Name).MaximumLength(160);
        _ = RuleFor(c => c.Currency).Length(3);
        _ = RuleFor(c => c.AllocationMethod).Must(m => m is null || OptimizationVocabulary.AllocationMethods.Contains(m, StringComparer.Ordinal)).WithMessage("The selected allocation method is invalid.");
        _ = RuleFor(c => c.Status).Must(s => s is null || new[] { OptimizationVocabulary.ConsortiumActive, OptimizationVocabulary.ConsortiumClosed }.Contains(s, StringComparer.Ordinal)).WithMessage("The selected status is invalid.");
        _ = RuleFor(c => c.Notes).MaximumLength(2000);
    }
}
