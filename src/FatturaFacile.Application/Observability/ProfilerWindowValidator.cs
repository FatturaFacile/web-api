// <copyright file="ProfilerWindowValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="ProfilerWindow"/>.</summary>
public sealed class ProfilerWindowValidator : AbstractValidator<ProfilerWindow>
{
    /// <summary>Initializes a new instance of the <see cref="ProfilerWindowValidator"/> class.</summary>
    public ProfilerWindowValidator()
    {
        _ = RuleFor(w => w.Hours).Must(v => Within(v, 720)).WithMessage("The hours must be a number from 1 to 720.").OverridePropertyName("hours");
        _ = RuleFor(w => w.Limit).Must(v => Within(v, 100)).WithMessage("The limit must be a number from 1 to 100.").OverridePropertyName("limit");
    }

    private static bool Within(string? value, int max) =>
        value is null || (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number >= 1 && number <= max);
}
