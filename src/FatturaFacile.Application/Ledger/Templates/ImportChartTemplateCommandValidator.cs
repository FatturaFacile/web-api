// <copyright file="ImportChartTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// Validates <see cref="ImportChartTemplateCommand"/> with the rules of Laravel "ProvisionChartTemplateRequest".
/// </summary>
public sealed class ImportChartTemplateCommandValidator : AbstractValidator<ImportChartTemplateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImportChartTemplateCommandValidator"/> class.
    /// </summary>
    public ImportChartTemplateCommandValidator()
    {
        _ = When(c => c.Language is not null, () =>
            RuleFor(c => c.Language)
                .Must(language => ChartTemplateReader.Languages.Contains(language, StringComparer.Ordinal))
                .WithMessage("The selected locale is invalid.")
                .OverridePropertyName("locale"));
    }
}
