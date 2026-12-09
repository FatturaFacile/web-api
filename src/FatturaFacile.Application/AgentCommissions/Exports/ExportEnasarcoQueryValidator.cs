// <copyright file="ExportEnasarcoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// Validates <see cref="ExportEnasarcoQuery"/> (the rules of the Laravel "ExportRequest").
/// </summary>
public sealed class ExportEnasarcoQueryValidator : AbstractValidator<ExportEnasarcoQuery>
{
    /// <summary>The first quarter.</summary>
    public const int MinQuarter = 1;

    /// <summary>The last quarter.</summary>
    public const int MaxQuarter = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportEnasarcoQueryValidator"/> class.
    /// </summary>
    public ExportEnasarcoQueryValidator()
    {
        _ = RuleFor(q => q.Year).Custom((value, context) => YearRules.Check(value, "year", required: true, context));
        _ = RuleFor(q => q.Quarter).Custom((value, context) =>
        {
            if (QueryText.Clean(value) is null)
            {
                return;
            }

            if (QueryText.WholeNumber(value) is not { } number)
            {
                context.AddFailure("quarter", "The quarter field must be an integer.");
            }
            else if (number < MinQuarter)
            {
                context.AddFailure("quarter", "The quarter field must be at least 1.");
            }
            else if (number > MaxQuarter)
            {
                context.AddFailure("quarter", "The quarter field must not be greater than 4.");
            }
        });
    }
}
