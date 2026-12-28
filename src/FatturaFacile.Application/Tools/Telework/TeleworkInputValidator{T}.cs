// <copyright file="TeleworkInputValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>Validates a telework input, both when it is calculated and when it is printed.</summary>
/// <typeparam name="T">The query.</typeparam>
public abstract class TeleworkInputValidator<T> : AbstractValidator<T>
{
    private const int MaximumDays = 1100;
    private const decimal MaximumWeeklyHours = 80m;

    /// <summary>Initializes a new instance of the <see cref="TeleworkInputValidator{T}"/> class.</summary>
    /// <param name="input">Gets the content of a query.</param>
    protected TeleworkInputValidator(Func<T, TeleworkInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ = RuleFor(q => input(q).Year)
            .NotNull()
            .InclusiveBetween(FrontierRules.Default.TeleworkValidFrom.Year, 2100)
            .OverridePropertyName("year");
        _ = RuleFor(q => input(q).WeeklyHours)
            .Must(h => h is null or (> 0m and <= MaximumWeeklyHours))
            .WithMessage("The weekly hours must be more than 0 and at most 80.")
            .OverridePropertyName("weekly_hours");
        _ = RuleFor(q => input(q).Workdays)
            .Must(w => w is null || (w.Count > 0 && w.All(d => d is >= 1 and <= 7) && w.ToHashSet().Count == w.Count))
            .WithMessage("The weekdays are numbers from 1 to 7, each once.")
            .OverridePropertyName("workdays");
        _ = RuleFor(q => input(q).Canton).Must(ToolCalendar.IsKnownCanton).WithMessage("The canton is unknown.").OverridePropertyName("canton");
        _ = RuleFor(q => input(q).Days)
            .Cascade(CascadeMode.Stop)
            .Must(d => d is null || d.Count <= MaximumDays).WithMessage("Too many days.")
            .Must(d => d?.All(e => e is { Date: not null } && TeleworkDayKinds.IsEntry(e.Kind)) != false).WithMessage("Every day needs a date and a known kind.")
            .Must(d => d is null || d.Select(e => e.Date).ToHashSet().Count == d.Count).WithMessage("A day is entered twice.")
            .OverridePropertyName("days");
        _ = RuleFor(q => input(q).Name).MaximumLength(ToolInputLimits.NameLength).OverridePropertyName("name");
        _ = RuleFor(q => input(q).Employer).MaximumLength(ToolInputLimits.NameLength).OverridePropertyName("employer");
    }
}
