// <copyright file="SavePerDiemRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="SavePerDiemRateCommand"/>.</summary>
public sealed class SavePerDiemRateCommandValidator : AbstractValidator<SavePerDiemRateCommand>
{
    private const decimal MaxAmount = 999_999m;
    private const decimal MaxPercent = 100m;
    private const int MaxHours = 24;
    private const int MaxNotes = 500;

    /// <summary>Initializes a new instance of the <see cref="SavePerDiemRateCommandValidator"/> class.</summary>
    public SavePerDiemRateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Jurisdiction is null)
            {
                context.AddFailure("jurisdiction", "The jurisdiction field is required.");
            }
            else if (!TravelRules.IsJurisdiction(command.Jurisdiction))
            {
                context.AddFailure("jurisdiction", "The selected jurisdiction is invalid.");
            }

            CheckYear(command.Year, context);
            if (command.Scope is null)
            {
                context.AddFailure("scope", "The scope field is required.");
            }
            else if (!TravelRateScopes.All.Contains(command.Scope, StringComparer.Ordinal))
            {
                context.AddFailure("scope", "The selected scope is invalid.");
            }

            if (command.Country is { } country && !TravelRules.IsCountryCode(country))
            {
                context.AddFailure("country", "The country field must be 2 characters.");
            }

            if (command.Currency is null)
            {
                context.AddFailure("currency", "The currency field is required.");
            }
            else if (!TravelRules.Currencies.Contains(command.Currency, StringComparer.Ordinal))
            {
                context.AddFailure("currency", "The selected currency is invalid.");
            }

            if (command.DailyAmount is not { } daily)
            {
                context.AddFailure("daily_amount", "The daily amount field is required.");
            }
            else if (daily is < 0 or > MaxAmount)
            {
                context.AddFailure("daily_amount", "The daily amount field must be between 0 and 999999.");
            }

            if (command.TaxFreeDailyAmount is < 0 or > MaxAmount)
            {
                context.AddFailure("tax_free_daily_amount", "The tax free daily amount field must be between 0 and 999999.");
            }

            Percent(command.LodgingDeductionPercent, "lodging_deduction_percent", "lodging deduction percent", context);
            Percent(command.BreakfastDeductionPercent, "breakfast_deduction_percent", "breakfast deduction percent", context);
            Percent(command.MealDeductionPercent, "meal_deduction_percent", "meal deduction percent", context);
            Hours(command.HalfDayMinHours, "half_day_min_hours", "half day min hours", context);
            Hours(command.FullDayMinHours, "full_day_min_hours", "full day min hours", context);
            if (command.HalfDayMinHours is { } half and >= 1 and <= MaxHours && command.FullDayMinHours is { } full and >= 1 and <= MaxHours && full < half)
            {
                context.AddFailure("full_day_min_hours", "The full day min hours field must be greater than or equal to half day min hours.");
            }

            if (command.Notes is { Length: > MaxNotes })
            {
                context.AddFailure("notes", "The notes field must not be greater than 500 characters.");
            }
        });
    }

    private static void CheckYear(int? year, FluentValidation.ValidationContext<SavePerDiemRateCommand> context)
    {
        if (year is not { } value)
        {
            context.AddFailure("year", "The year field is required.");
        }
        else if (value is < TravelRules.MinYear or > TravelRules.MaxYear)
        {
            context.AddFailure("year", "The year field must be between 2000 and 2100.");
        }
    }

    private static void Percent(decimal? value, string field, string label, FluentValidation.ValidationContext<SavePerDiemRateCommand> context)
    {
        if (value is < 0 or > MaxPercent)
        {
            context.AddFailure(field, $"The {label} field must be between 0 and 100.");
        }
    }

    private static void Hours(int? value, string field, string label, FluentValidation.ValidationContext<SavePerDiemRateCommand> context)
    {
        if (value is < 1 or > MaxHours)
        {
            context.AddFailure(field, $"The {label} field must be between 1 and 24.");
        }
    }
}
