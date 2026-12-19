// <copyright file="SaveFrontierProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SaveFrontierProfileCommand"/>.</summary>
public sealed partial class SaveFrontierProfileCommandValidator : AbstractValidator<SaveFrontierProfileCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveFrontierProfileCommandValidator"/> class.</summary>
    public SaveFrontierProfileCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Year.HasValue && (command.Year.Value is not { } year || year < FrontierFilter.MinimumYear || year > FrontierFilter.MaximumYear))
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {FrontierFilter.MinimumYear} and {FrontierFilter.MaximumYear}."));
            }

            if (command.Regime.HasValue && command.Regime.Value is { } regime && !PayrollFrontierRegimes.All.Contains(regime, StringComparer.Ordinal))
            {
                context.AddFailure("regime", "The selected regime is invalid.");
            }

            Flag(command.EmploymentInterrupted, "employment_interrupted", context);
            Flag(command.ReturnsDaily, "returns_daily", context);
            Flag(command.Apply80PercentBasis, "apply_80_percent_basis", context);
            if (command.ResidenceMunicipalityIstat.Value is { } istat && !IstatCode.IsMatch(istat))
            {
                context.AddFailure("residence_municipality_istat", "The residence municipality istat field must be 6 characters.");
            }

            if (command.WorkCanton.Value is { } canton && (canton.Length != 2 || !canton.All(char.IsAsciiLetter)))
            {
                context.AddFailure("work_canton", canton.Length != 2 ? "The work canton field must be 2 characters." : "The work canton field must only contain letters.");
            }

            if (command.SwissPermitType.Value is { Length: > 10 })
            {
                context.AddFailure("swiss_permit_type", "The swiss permit type field must not be greater than 10 characters.");
            }
        });
    }

    [GeneratedRegex(@"^\d{6}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex IstatCode { get; }

    private static void Flag(Optional<bool?> value, string field, ValidationContext<SaveFrontierProfileCommand> context)
    {
        if (value.HasValue && value.Value is null)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be true or false.");
        }
    }
}
