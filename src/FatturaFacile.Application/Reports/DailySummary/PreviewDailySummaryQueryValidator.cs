// <copyright file="PreviewDailySummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Reports;
using FluentValidation;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Validates <see cref="PreviewDailySummaryQuery"/> (Laravel "PreviewDailySummaryRequest").
/// </summary>
public sealed class PreviewDailySummaryQueryValidator : AbstractValidator<PreviewDailySummaryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewDailySummaryQueryValidator"/> class.
    /// </summary>
    public PreviewDailySummaryQueryValidator()
    {
        _ = RuleFor(q => q.Language).Must(value => value is null || ReportLanguages.Supported.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected language is invalid.");
    }
}
