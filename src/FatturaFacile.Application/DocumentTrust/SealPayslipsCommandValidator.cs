// <copyright file="SealPayslipsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="SealPayslipsCommand"/>.</summary>
public sealed class SealPayslipsCommandValidator : AbstractValidator<SealPayslipsCommand>
{
    /// <summary>The first year that can be sealed.</summary>
    public const int MinYear = 2000;

    /// <summary>The last year that can be sealed.</summary>
    public const int MaxYear = 2100;

    /// <summary>Initializes a new instance of the <see cref="SealPayslipsCommandValidator"/> class.</summary>
    public SealPayslipsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Year is not { } year)
            {
                context.AddFailure("year", "The year field is required.");
            }
            else if (year is < MinYear or > MaxYear)
            {
                context.AddFailure("year", $"The year field must be between {MinYear} and {MaxYear}.");
            }

            if (command.Month is not { } month)
            {
                context.AddFailure("month", "The month field is required.");
            }
            else if (month is < 1 or > 12)
            {
                context.AddFailure("month", "The month field must be between 1 and 12.");
            }

            if (command.FolderId == Guid.Empty)
            {
                context.AddFailure("folder_id", "The folder id field must be a valid UUID.");
            }

            if (command.PackageId == Guid.Empty)
            {
                context.AddFailure("package_id", "The package id field must be a valid UUID.");
            }
        });
    }
}
