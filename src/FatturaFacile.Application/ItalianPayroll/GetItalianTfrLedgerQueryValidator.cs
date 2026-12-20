// <copyright file="GetItalianTfrLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="GetItalianTfrLedgerQuery"/>.</summary>
public sealed class GetItalianTfrLedgerQueryValidator : AbstractValidator<GetItalianTfrLedgerQuery>
{
    private const int MinYear = 2000;
    private const int MaxYear = 2100;
    private const decimal MinFoi = -5m;
    private const decimal MaxFoi = 30m;

    /// <summary>Initializes a new instance of the <see cref="GetItalianTfrLedgerQueryValidator"/> class.</summary>
    public GetItalianTfrLedgerQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Year is not { } year)
            {
                context.AddFailure("year", "The year field is required.");
            }
            else if (year is < MinYear or > MaxYear)
            {
                context.AddFailure("year", $"The year field must be between {MinYear} and {MaxYear}.");
            }

            if (query.FoiPercent is { } foi && (foi < MinFoi || foi > MaxFoi))
            {
                context.AddFailure("foi_percent", "The foi percent field must be between -5 and 30.");
            }
        });
    }
}
