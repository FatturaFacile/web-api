// <copyright file="SyncPriceBreaksCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The sync price breaks command validator.</summary>
public sealed class SyncPriceBreaksCommandValidator : AbstractValidator<SyncPriceBreaksCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SyncPriceBreaksCommandValidator"/> class.</summary>
    public SyncPriceBreaksCommandValidator()
    {
        _ = RuleFor(c => c.Breaks).NotNull().Must(b => b is null || b.Count <= 100).WithMessage("Send up to 100 price breaks.");
        _ = RuleForEach(c => c.Breaks).SetValidator(new PriceBreakInputValidator());
    }
}
