// <copyright file="ExportDesignedReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Export;
using FluentValidation;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Checks the format and the locale.</summary>
public sealed class ExportDesignedReportCommandValidator : AbstractValidator<ExportDesignedReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExportDesignedReportCommandValidator"/> class.</summary>
    public ExportDesignedReportCommandValidator()
    {
        _ = RuleFor(c => c.Format)
            .NotEmpty()
            .Must(v => v is null || ExportFormats.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("format")
            .WithMessage("The selected format is invalid.");
        _ = RuleFor(c => c.Locale)
            .Must(v => v is null || ExportFormats.Locales.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("locale")
            .WithMessage("The selected locale is invalid.");
    }
}
