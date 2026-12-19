// <copyright file="SaveTeleworkLogsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SaveTeleworkLogsCommand"/>.</summary>
public sealed class SaveTeleworkLogsCommandValidator : AbstractValidator<SaveTeleworkLogsCommand>
{
    private const decimal MinimumFraction = 0.25m;
    private const int MaximumNoteLength = 255;

    /// <summary>Initializes a new instance of the <see cref="SaveTeleworkLogsCommandValidator"/> class.</summary>
    public SaveTeleworkLogsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var year = command.Year.Value;
            if (year is not { } value)
            {
                context.AddFailure("year", "The year field is required.");
            }
            else if (value is < FrontierFilter.MinimumYear or > FrontierFilter.MaximumYear)
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {FrontierFilter.MinimumYear} and {FrontierFilter.MaximumYear}."));
            }

            if (command.Logs.Value is not { } logs)
            {
                context.AddFailure("logs", "The logs field is required.");
                return;
            }

            if (logs.Count == 0)
            {
                context.AddFailure("logs", "The logs field must have at least 1 items.");
            }
            else if (logs.Count > SaveTeleworkLogsCommand.MaximumDays)
            {
                context.AddFailure("logs", string.Create(CultureInfo.InvariantCulture, $"The logs field must not have more than {SaveTeleworkLogsCommand.MaximumDays} items."));
            }

            var seen = new HashSet<DateOnly>();
            for (var index = 0; index < logs.Count; index++)
            {
                Check(logs[index], index, year, seen, context);
            }
        });
    }

    private static void Check(FrontierWorkLogInput log, int index, int? year, HashSet<DateOnly> seen, ValidationContext<SaveTeleworkLogsCommand> context)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"logs.{index}.");
        if (log.WorkDate.Value is not { } day)
        {
            context.AddFailure(prefix + "work_date", string.Create(CultureInfo.InvariantCulture, $"The logs.{index}.work_date field is required."));
        }
        else if (!seen.Add(day))
        {
            context.AddFailure(prefix + "work_date", string.Create(CultureInfo.InvariantCulture, $"The logs.{index}.work_date field has a duplicate value."));
        }
        else if (year is { } expected && day.Year != expected)
        {
            context.AddFailure(prefix + "work_date", string.Create(CultureInfo.InvariantCulture, $"The logs.{index}.work_date field must be a date inside the year {expected}."));
        }

        if (log.Location.Value is not { } location)
        {
            context.AddFailure(prefix + "location", string.Create(CultureInfo.InvariantCulture, $"The logs.{index}.location field is required."));
        }
        else if (!PayrollFrontierWorkLocations.All.Contains(location, StringComparer.Ordinal))
        {
            context.AddFailure(prefix + "location", string.Create(CultureInfo.InvariantCulture, $"The selected logs.{index}.location is invalid."));
        }

        if (log.DayFraction.Value is { } fraction && (fraction is < MinimumFraction or > 1m))
        {
            context.AddFailure(prefix + "day_fraction", string.Create(CultureInfo.InvariantCulture, $"The logs.{index}.day_fraction field must be between 0.25 and 1."));
        }

        if (log.Note.Value is { Length: > MaximumNoteLength })
        {
            context.AddFailure(prefix + "note", string.Create(CultureInfo.InvariantCulture, $"The logs.{index}.note field must not be greater than {MaximumNoteLength} characters."));
        }
    }
}
