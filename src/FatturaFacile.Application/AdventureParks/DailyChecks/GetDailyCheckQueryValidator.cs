// <copyright file="GetDailyCheckQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// Validates the requested day.
/// </summary>
public sealed class GetDailyCheckQueryValidator : AbstractValidator<GetDailyCheckQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetDailyCheckQueryValidator"/> class.
    /// </summary>
    public GetDailyCheckQueryValidator()
    {
        _ = RuleFor(q => q.Date)
            .Must(value => string.IsNullOrEmpty(value) || DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .WithMessage("The date field must match the format Y-m-d.")
            .OverridePropertyName("date");
    }
}
