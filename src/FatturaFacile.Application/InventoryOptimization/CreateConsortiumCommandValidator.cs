// <copyright file="CreateConsortiumCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The create consortium command validator.</summary>
public sealed class CreateConsortiumCommandValidator : AbstractValidator<CreateConsortiumCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateConsortiumCommandValidator"/> class.</summary>
    public CreateConsortiumCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().MaximumLength(40).Matches("^[A-Za-z0-9._-]+$");
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(160);
        _ = RuleFor(c => c.Currency).Length(3);
        _ = RuleFor(c => c.AllocationMethod).Must(m => m is null || OptimizationVocabulary.AllocationMethods.Contains(m, StringComparer.Ordinal)).WithMessage("The selected allocation method is invalid.");
        _ = RuleFor(c => c.Notes).MaximumLength(2000);
    }
}
