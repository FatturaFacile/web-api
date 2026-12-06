// <copyright file="OpenItemSkontoValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The cash discount rules shared by the creation of an open item and the override of its terms: the percentage is above 0 and at
/// most 100, the days are between 0 and 365, and each one is required with the other.
/// </summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class OpenItemSkontoValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OpenItemSkontoValidator{T}"/> class.
    /// </summary>
    /// <param name="percentage">Reads the percentage of the request.</param>
    /// <param name="days">Reads the days of the request.</param>
    /// <param name="mustBePresent">Whether both fields must be sent, even as null (the Laravel "present" rule).</param>
    protected OpenItemSkontoValidator(Func<T, Optional<decimal?>> percentage, Func<T, Optional<int?>> days, bool mustBePresent)
    {
        ArgumentNullException.ThrowIfNull(percentage);
        ArgumentNullException.ThrowIfNull(days);
        if (mustBePresent)
        {
            _ = RuleFor(r => percentage(r).HasValue)
                .Must(present => present)
                .WithMessage("The skonto percentage field must be present.")
                .OverridePropertyName("skonto_percentage");
            _ = RuleFor(r => days(r).HasValue)
                .Must(present => present)
                .WithMessage("The skonto days field must be present.")
                .OverridePropertyName("skonto_days");
        }

        _ = RuleFor(r => percentage(r).Value)
            .Must(value => value > 0m)
            .WithMessage("The skonto percentage field must be greater than 0.")
            .When(r => percentage(r).Value is not null)
            .OverridePropertyName("skonto_percentage");
        _ = RuleFor(r => percentage(r).Value)
            .Must(value => value <= PayableRuleLimits.SkontoMaxPercentage)
            .WithMessage("The skonto percentage field must not be greater than 100.")
            .When(r => percentage(r).Value is not null)
            .OverridePropertyName("skonto_percentage");
        _ = RuleFor(r => percentage(r).Value)
            .NotNull()
            .WithMessage("The skonto percentage field is required when skonto days is present.")
            .When(r => days(r).Value is not null)
            .OverridePropertyName("skonto_percentage");
        _ = RuleFor(r => days(r).Value)
            .Must(value => value >= 0)
            .WithMessage("The skonto days field must be at least 0.")
            .When(r => days(r).Value is not null)
            .OverridePropertyName("skonto_days");
        _ = RuleFor(r => days(r).Value)
            .Must(value => value <= PayableRuleLimits.SkontoMaxDays)
            .WithMessage("The skonto days field must not be greater than " + PayableRuleLimits.SkontoMaxDays.ToString(CultureInfo.InvariantCulture) + ".")
            .When(r => days(r).Value is not null)
            .OverridePropertyName("skonto_days");
        _ = RuleFor(r => days(r).Value)
            .NotNull()
            .WithMessage("The skonto days field is required when skonto percentage is present.")
            .When(r => percentage(r).Value is not null)
            .OverridePropertyName("skonto_days");
    }
}
