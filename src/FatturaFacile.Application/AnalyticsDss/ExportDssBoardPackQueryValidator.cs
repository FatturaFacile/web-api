// <copyright file="ExportDssBoardPackQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Validates <see cref="ExportDssBoardPackQuery"/>.</summary>
public sealed class ExportDssBoardPackQueryValidator : AbstractValidator<ExportDssBoardPackQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportDssBoardPackQueryValidator"/> class.</summary>
    /// <param name="filter">The filter validator.</param>
    public ExportDssBoardPackQueryValidator(DssFilterInputValidator filter)
    {
        _ = RuleFor(q => q.Filter).SetValidator(filter).OverridePropertyName(string.Empty);
        _ = RuleFor(q => q.Format)
            .Must(v => v is null || DssVocabulary.Formats.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("format")
            .WithMessage("The selected format is invalid.");
        _ = RuleFor(q => q.Locale)
            .Must(v => v is null || DssVocabulary.Locales.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("locale")
            .WithMessage("The selected locale is invalid.");
    }
}
