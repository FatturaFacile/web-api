// <copyright file="SaveWorkCalendarCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SaveWorkCalendarCommand"/>.</summary>
public sealed class SaveWorkCalendarCommandValidator : AbstractValidator<SaveWorkCalendarCommand>
{
    private const int MaximumCodeLength = 30;
    private const decimal MaximumHours = 400m;

    /// <summary>Initializes a new instance of the <see cref="SaveWorkCalendarCommandValidator"/> class.</summary>
    public SaveWorkCalendarCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrEmpty(command.AgreementCode.Value))
            {
                context.AddFailure("agreement_code", "The agreement code field is required.");
            }
            else if (command.AgreementCode.Value.Length > MaximumCodeLength)
            {
                context.AddFailure("agreement_code", "The agreement code field must not be greater than 30 characters.");
            }

            if (command.Months.Value is not { } months || months.Count == 0)
            {
                context.AddFailure("months", command.Months.Value is null ? "The months field is required." : "The months field must have at least 1 items.");
                return;
            }

            if (months.Count > SaveWorkCalendarCommand.MaximumMonths)
            {
                context.AddFailure("months", "The months field must not have more than 24 items.");
            }

            var seen = new HashSet<(int Year, int Month)>();
            for (var index = 0; index < months.Count; index++)
            {
                Check(months[index], index, seen, context);
            }
        });
    }

    private static void Check(WorkCalendarMonthInput month, int index, HashSet<(int Year, int Month)> seen, ValidationContext<SaveWorkCalendarCommand> context)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"months.{index}.");
        var year = month.Year.Value;
        var number = month.Month.Value;
        if (year is not { } y)
        {
            context.AddFailure(prefix + "year", string.Create(CultureInfo.InvariantCulture, $"The months.{index}.year field is required."));
        }
        else if (y is < PayrollPeriodRules.MinimumYear or > PayrollPeriodRules.MaximumYear)
        {
            context.AddFailure(prefix + "year", string.Create(CultureInfo.InvariantCulture, $"The months.{index}.year field must be between 2000 and 2100."));
        }

        if (number is not { } m)
        {
            context.AddFailure(prefix + "month", string.Create(CultureInfo.InvariantCulture, $"The months.{index}.month field is required."));
        }
        else if (m is < 1 or > 12)
        {
            context.AddFailure(prefix + "month", string.Create(CultureInfo.InvariantCulture, $"The months.{index}.month field must be between 1 and 12."));
        }
        else if (year is { } known && !seen.Add((known, m)))
        {
            context.AddFailure(prefix + "month", string.Create(CultureInfo.InvariantCulture, $"The months.{index}.month field has a duplicate value."));
        }

        if (month.PlannedHours.Value is not { } hours)
        {
            context.AddFailure(prefix + "planned_hours", string.Create(CultureInfo.InvariantCulture, $"The months.{index}.planned_hours field is required."));
        }
        else if (hours is < 0m or > MaximumHours)
        {
            context.AddFailure(prefix + "planned_hours", string.Create(CultureInfo.InvariantCulture, $"The months.{index}.planned_hours field must be between 0 and 400."));
        }
    }
}
