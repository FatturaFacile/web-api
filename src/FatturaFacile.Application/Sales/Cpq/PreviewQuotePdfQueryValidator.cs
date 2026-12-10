// <copyright file="PreviewQuotePdfQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Validates <see cref="PreviewQuotePdfQuery"/> (Laravel "QuotePdfPreviewRequest").
/// </summary>
public sealed class PreviewQuotePdfQueryValidator : AbstractValidator<PreviewQuotePdfQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewQuotePdfQueryValidator"/> class.
    /// </summary>
    public PreviewQuotePdfQueryValidator()
    {
        _ = RuleFor(q => q.Locale)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The locale field is required.")
            .Must(CpqLocales.IsSupported)
            .WithMessage("The selected locale is invalid.")
            .OverridePropertyName("locale");
    }
}
