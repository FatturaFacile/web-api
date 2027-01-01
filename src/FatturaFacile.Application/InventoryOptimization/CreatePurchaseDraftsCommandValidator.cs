// <copyright file="CreatePurchaseDraftsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The create purchase drafts command validator.</summary>
public sealed class CreatePurchaseDraftsCommandValidator : AbstractValidator<CreatePurchaseDraftsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePurchaseDraftsCommandValidator"/> class.</summary>
    public CreatePurchaseDraftsCommandValidator()
    {
        _ = RuleFor(c => c.CalculationIds).NotEmpty().Must(ids => ids is null || (ids.Count <= 200 && new HashSet<Guid>(ids).Count == ids.Count))
            .WithMessage("Send up to 200 distinct ids.");
    }
}
