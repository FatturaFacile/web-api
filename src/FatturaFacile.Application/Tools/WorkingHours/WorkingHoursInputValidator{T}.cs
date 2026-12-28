// <copyright file="WorkingHoursInputValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>Validates a timesheet, both when it is calculated and when it is printed.</summary>
/// <typeparam name="T">The query.</typeparam>
public abstract class WorkingHoursInputValidator<T> : AbstractValidator<T>
{
    private const int MaximumDays = 62;
    private const int MaximumPause = 1440;

    private static readonly string[] Periods = [WorkingHoursPeriods.Week, WorkingHoursPeriods.TwoWeeks, WorkingHoursPeriods.Month];

    /// <summary>Initializes a new instance of the <see cref="WorkingHoursInputValidator{T}"/> class.</summary>
    /// <param name="input">Gets the timesheet of a query.</param>
    protected WorkingHoursInputValidator(Func<T, WorkingHoursInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ = RuleFor(q => input(q).Period)
            .Must(p => Periods.Contains(p, StringComparer.Ordinal))
            .WithMessage("The period must be week, two_weeks or month.")
            .OverridePropertyName("period");
        _ = RuleFor(q => input(q).Anchor)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(a => a!.Value.Year is >= 2000 and <= 2100).WithMessage("The year must be between 2000 and 2100.")
            .OverridePropertyName("anchor");
        _ = RuleFor(q => input(q).Canton).Must(ToolCalendar.IsKnownCanton).WithMessage("The canton is unknown.").OverridePropertyName("canton");
        _ = RuleFor(q => input(q).Days)
            .Cascade(CascadeMode.Stop)
            .Must(d => d is null || d.Count <= MaximumDays).WithMessage("Too many days.")
            .Must(d => d?.All(IsValid) != false).WithMessage("Every day needs a date, times as H:mm and a break from 0 to 1440 minutes.")
            .Must(d => d is null || d.Select(e => e.Date).ToHashSet().Count == d.Count).WithMessage("A day is entered twice.")
            .OverridePropertyName("days");
        _ = RuleFor(q => input(q).ContractWeeklyHours).InclusiveBetween(0m, 168m).OverridePropertyName("contract_weekly_hours");
        _ = RuleFor(q => input(q).HourlyRate).InclusiveBetween(0m, 100_000m).OverridePropertyName("hourly_rate");
        _ = RuleFor(q => input(q).VacationWeeks)
            .Must(w => w is null or 4 or 5 or 6)
            .WithMessage("The holiday weeks must be 4, 5 or 6.")
            .OverridePropertyName("vacation_weeks");
        _ = RuleFor(q => input(q).HolidayPercent).InclusiveBetween(0m, 50m).OverridePropertyName("holiday_percent");
        _ = RuleFor(q => input(q).Name).MaximumLength(ToolInputLimits.NameLength).OverridePropertyName("name");
        _ = RuleFor(q => input(q).Employer).MaximumLength(ToolInputLimits.NameLength).OverridePropertyName("employer");
    }

    private static bool IsValid(WorkingHoursDayInput? day) =>
        day is { Date: not null, PauseMinutes: null or (>= 0 and <= MaximumPause) } && IsTime(day.Start) && IsTime(day.End);

    private static bool IsTime(string? text) => string.IsNullOrEmpty(text) || WorkingHoursCalculation.TryReadTime(text, out _);
}
