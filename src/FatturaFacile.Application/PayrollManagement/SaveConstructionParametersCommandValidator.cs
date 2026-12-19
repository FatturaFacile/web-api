// <copyright file="SaveConstructionParametersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SaveConstructionParametersCommand"/>.</summary>
public sealed class SaveConstructionParametersCommandValidator : AbstractValidator<SaveConstructionParametersCommand>
{
    private const int MaximumCodeLength = 30;
    private const int MinimumSourceLength = 5;
    private const int MaximumSourceLength = 2000;
    private const decimal MaximumAnnualHours = 3000m;

    /// <summary>Initializes a new instance of the <see cref="SaveConstructionParametersCommandValidator"/> class.</summary>
    public SaveConstructionParametersCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            CheckCode(command.AgreementCode.Value, context);
            if (command.ValidFrom.Value is null)
            {
                context.AddFailure("valid_from", "The valid from field is required.");
            }

            if (command.AnnualHours.Value is not { } hours)
            {
                context.AddFailure("annual_hours", "The annual hours field is required.");
            }
            else if (hours is < 1m or > MaximumAnnualHours)
            {
                context.AddFailure("annual_hours", "The annual hours field must be between 1 and 3000.");
            }

            if (command.AccountingYearStartMonth.Value is not { } month)
            {
                context.AddFailure("accounting_year_start_month", "The accounting year start month field is required.");
            }
            else if (month is < 1 or > 12)
            {
                context.AddFailure("accounting_year_start_month", "The accounting year start month field must be between 1 and 12.");
            }

            CheckWages(command, context);
            CheckSource(command.Source.Value, context);
        });
    }

    private static void CheckCode(string? code, ValidationContext<SaveConstructionParametersCommand> context)
    {
        if (string.IsNullOrEmpty(code))
        {
            context.AddFailure("agreement_code", "The agreement code field is required.");
        }
        else if (code.Length > MaximumCodeLength)
        {
            context.AddFailure("agreement_code", "The agreement code field must not be greater than 30 characters.");
        }
    }

    private static void CheckSource(string? source, ValidationContext<SaveConstructionParametersCommand> context)
    {
        if (string.IsNullOrEmpty(source))
        {
            context.AddFailure("source", "The source field is required.");
        }
        else if (source.Length < MinimumSourceLength)
        {
            context.AddFailure("source", "The source field must be at least 5 characters.");
        }
        else if (source.Length > MaximumSourceLength)
        {
            context.AddFailure("source", "The source field must not be greater than 2000 characters.");
        }
    }

    private static void CheckWages(SaveConstructionParametersCommand command, ValidationContext<SaveConstructionParametersCommand> context)
    {
        if (command.MinimumWages.Value is not { } wages)
        {
            context.AddFailure("minimum_wages", command.MinimumWages.HasValue ? "The minimum wages field must be an array." : "The minimum wages field must be present.");
            return;
        }

        foreach (var (level, categories) in wages)
        {
            foreach (var (category, wage) in categories)
            {
                CheckFigure(wage.Monthly.Value, $"minimum_wages.{level}.{category}.monthly", context);
                CheckFigure(wage.Hourly.Value, $"minimum_wages.{level}.{category}.hourly", context);
            }
        }
    }

    private static void CheckFigure(decimal? value, string field, ValidationContext<SaveConstructionParametersCommand> context)
    {
        if (value is not { } figure)
        {
            context.AddFailure(field, $"The {field} field is required.");
        }
        else if (figure < 0m)
        {
            context.AddFailure(field, $"The {field} field must be at least 0.");
        }
    }
}
