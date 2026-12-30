// <copyright file="DueCalendarQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics;

/// <summary>Checks the filters of the due calendar.</summary>
public sealed class DueCalendarQueryValidator : AbstractValidator<DueCalendarQuery>
{
    private static readonly string[] Directions = [DueCalendarDirections.In, DueCalendarDirections.Out];

    private static readonly string[] Booleans = ["0", "1", "true", "false"];

    /// <summary>Initializes a new instance of the <see cref="DueCalendarQueryValidator"/> class.</summary>
    public DueCalendarQueryValidator()
    {
        _ = RuleFor(q => q.From).IsoDate();
        _ = RuleFor(q => q.To).IsoDate();
        _ = RuleFor(q => q.To).Must((q, to) => AnalyticsRules.InOrder(q.From, to)).WithMessage("The end of the period is before its start.");
        _ = RuleFor(q => q.Direction)
            .Must(v => v is null || Directions.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected direction is invalid.");
        _ = RuleFor(q => q.OverdueOnly)
            .Must(v => v is null || Booleans.Contains(v, StringComparer.Ordinal))
            .WithMessage("The overdue only field must be true or false.");
    }
}
