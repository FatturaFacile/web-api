// <copyright file="ExportKpiDetailQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics;

/// <summary>Checks the period of a detail export.</summary>
public sealed class ExportKpiDetailQueryValidator : AbstractValidator<ExportKpiDetailQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportKpiDetailQueryValidator"/> class.</summary>
    public ExportKpiDetailQueryValidator()
    {
        _ = RuleFor(q => q.From).IsoDate();
        _ = RuleFor(q => q.To).IsoDate();
        _ = RuleFor(q => q.To).Must((q, to) => AnalyticsRules.InOrder(q.From, to)).WithMessage("The end of the period is before its start.");
    }
}
