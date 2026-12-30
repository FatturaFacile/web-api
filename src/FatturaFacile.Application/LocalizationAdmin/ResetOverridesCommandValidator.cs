// <copyright file="ResetOverridesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="ResetOverridesCommand"/>.</summary>
public sealed class ResetOverridesCommandValidator : AbstractValidator<ResetOverridesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResetOverridesCommandValidator"/> class.
    /// </summary>
    public ResetOverridesCommandValidator()
    {
        _ = RuleFor(c => c.Keys)
            .Must(k => k is null || k.Count is > 0 and <= 500)
            .WithMessage("Between 1 and 500 keys.");
        _ = RuleFor(c => c.Keys)
            .Must((c, k) => c.All || k is { Count: > 0 } || !string.IsNullOrWhiteSpace(c.ModuleScope))
            .WithMessage("A reset needs keys, a module scope or all=true.");
        _ = RuleForEach(c => c.LocaleCodes).Must(l => CustomizerLocales.Find(l) is not null).WithMessage("The locale is not supported.");
        _ = RuleFor(c => c.ModuleScope).MaximumLength(60);
    }
}
