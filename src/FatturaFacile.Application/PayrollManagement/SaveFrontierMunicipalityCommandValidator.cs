// <copyright file="SaveFrontierMunicipalityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SaveFrontierMunicipalityCommand"/>.</summary>
public sealed partial class SaveFrontierMunicipalityCommandValidator : AbstractValidator<SaveFrontierMunicipalityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveFrontierMunicipalityCommandValidator"/> class.</summary>
    public SaveFrontierMunicipalityCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.IstatCode))
            {
                context.AddFailure("istat_code", "The istat code field is required.");
            }
            else if (!IstatCode.IsMatch(command.IstatCode))
            {
                context.AddFailure("istat_code", "The istat code field format is invalid.");
            }

            if (string.IsNullOrWhiteSpace(command.Name))
            {
                context.AddFailure("name", "The name field is required.");
            }
            else if (command.Name.Length > 120)
            {
                context.AddFailure("name", "The name field must not be greater than 120 characters.");
            }

            if (command.Province.Value is { } province && (province.Length != 2 || !province.All(char.IsAsciiLetter)))
            {
                context.AddFailure("province", province.Length != 2 ? "The province field must be 2 characters." : "The province field must only contain letters.");
            }

            if (command.DistanceKm.Value is { } distance && (distance < 0m || distance > 999m))
            {
                context.AddFailure("distance_km", "The distance km field must be between 0 and 999.");
            }

            if (command.InBorderZone.HasValue && command.InBorderZone.Value is null)
            {
                context.AddFailure("in_border_zone", "The in border zone field must be true or false.");
            }
        });
    }

    [GeneratedRegex(@"^\d{6}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex IstatCode { get; }
}
