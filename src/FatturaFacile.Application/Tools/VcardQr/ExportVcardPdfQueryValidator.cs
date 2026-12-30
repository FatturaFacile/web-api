// <copyright file="ExportVcardPdfQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Validates <see cref="ExportVcardPdfQuery"/>.</summary>
public sealed class ExportVcardPdfQueryValidator : AbstractValidator<ExportVcardPdfQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportVcardPdfQueryValidator"/> class.</summary>
    public ExportVcardPdfQueryValidator()
    {
        _ = RuleFor(q => q.Input.Card!).NotNull().SetValidator(new VcardInputValidator()).OverridePropertyName("card");
        _ = RuleFor(q => q.Input.Format)
            .Must(f => f is null || string.Equals(f, VcardCardFormats.Sheet, StringComparison.Ordinal) || string.Equals(f, VcardCardFormats.Card, StringComparison.Ordinal))
            .WithMessage("The format is unknown.")
            .OverridePropertyName("format");
        _ = RuleFor(q => q.Input.Logo)
            .Must(logo => string.IsNullOrEmpty(logo) || VcardLogo.TryParse(logo, out _))
            .WithMessage("The logo must be a JPEG picture of at most 150 KB.")
            .OverridePropertyName("logo");
    }
}
