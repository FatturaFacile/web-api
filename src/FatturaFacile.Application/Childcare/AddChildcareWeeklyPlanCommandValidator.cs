// <copyright file="AddChildcareWeeklyPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Childcare;
using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="AddChildcareWeeklyPlanCommand"/>.</summary>
public sealed class AddChildcareWeeklyPlanCommandValidator : AbstractValidator<AddChildcareWeeklyPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddChildcareWeeklyPlanCommandValidator"/> class.</summary>
    public AddChildcareWeeklyPlanCommandValidator()
    {
        _ = RuleFor(x => x.ValidFrom).NotNull();
        _ = RuleFor(x => x.ValidTo).Must((x, to) => to is null || x.ValidFrom is null || to >= x.ValidFrom).WithMessage("The end date may not precede the start date.");
        _ = RuleFor(x => x.Days).NotEmpty();
        _ = RuleFor(x => x.Days).Custom((days, context) =>
        {
            foreach (var (weekday, day) in days ?? new Dictionary<string, ChildcareWeeklyPlanDay>(StringComparer.Ordinal))
            {
                CheckDay(weekday, day, context);
            }
        });
    }

    private static bool IsTime(string? value) => TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    private static void CheckDay(string weekday, ChildcareWeeklyPlanDay? day, ValidationContext<AddChildcareWeeklyPlanCommand> context)
    {
        if (!ChildcareVocabulary.Weekdays.Contains(weekday, StringComparer.Ordinal))
        {
            context.AddFailure("days", $"The weekday {weekday} is invalid.");
        }

        if (!IsTime(day?.From))
        {
            context.AddFailure($"days.{weekday}.from", "The time must have the format HH:mm.");
        }

        if (!IsTime(day?.To))
        {
            context.AddFailure($"days.{weekday}.to", "The time must have the format HH:mm.");
        }

        if (day?.Meals?.All(meal => ChildcareVocabulary.Meals.Contains(meal, StringComparer.Ordinal)) == false)
        {
            context.AddFailure($"days.{weekday}.meals", "The selected meals are invalid.");
        }
    }
}
