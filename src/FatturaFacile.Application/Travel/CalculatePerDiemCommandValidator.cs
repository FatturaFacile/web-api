// <copyright file="CalculatePerDiemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="CalculatePerDiemCommand"/>.</summary>
public sealed class CalculatePerDiemCommandValidator : AbstractValidator<CalculatePerDiemCommand>
{
    private const int MaxDays = 366;

    /// <summary>Initializes a new instance of the <see cref="CalculatePerDiemCommandValidator"/> class.</summary>
    public CalculatePerDiemCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Days is not { } days)
            {
                return;
            }

            if (days.Count > MaxDays)
            {
                context.AddFailure("days", "The days field must not have more than 366 items.");
            }

            var seen = new HashSet<DateOnly>();
            for (var index = 0; index < days.Count; index++)
            {
                var key = $"days.{index.ToString(CultureInfo.InvariantCulture)}.day";
                if (days[index].Day is not { } day)
                {
                    context.AddFailure(key, $"The days.{index.ToString(CultureInfo.InvariantCulture)}.day field is required.");
                }
                else if (!seen.Add(day))
                {
                    context.AddFailure(key, $"The days.{index.ToString(CultureInfo.InvariantCulture)}.day field has a duplicate value.");
                }
            }
        });
    }
}
