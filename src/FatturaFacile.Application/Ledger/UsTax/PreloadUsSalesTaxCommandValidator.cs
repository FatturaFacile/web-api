// <copyright file="PreloadUsSalesTaxCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Validates <see cref="PreloadUsSalesTaxCommand"/> (Laravel "UsTaxController@preload"): every state is a code of the catalog.
/// </summary>
public sealed class PreloadUsSalesTaxCommandValidator : AbstractValidator<PreloadUsSalesTaxCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreloadUsSalesTaxCommandValidator"/> class.
    /// </summary>
    public PreloadUsSalesTaxCommandValidator()
    {
        _ = RuleFor(c => c.States)
            .Must(states => states?.All(UsSalesTaxRateCatalog.IsState) ?? true)
            .WithMessage("The selected states is invalid.")
            .OverridePropertyName("states");
    }
}
