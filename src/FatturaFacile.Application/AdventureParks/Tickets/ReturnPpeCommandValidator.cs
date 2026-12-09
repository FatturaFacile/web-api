// <copyright file="ReturnPpeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Validates the return of the equipment.
/// </summary>
public sealed class ReturnPpeCommandValidator : AbstractValidator<ReturnPpeCommand>
{
    private const int MaxBarcodes = 200;

    private const int MaxHours = 24;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReturnPpeCommandValidator"/> class.
    /// </summary>
    public ReturnPpeCommandValidator()
    {
        _ = RuleFor(c => c.Barcodes)
            .Must(list => list is null || list.Count <= MaxBarcodes)
            .WithMessage("The barcodes field must not have more than 200 items.")
            .OverridePropertyName("barcodes");
        _ = RuleFor(c => c.UsageHours)
            .Must(hours => hours is null or (>= 0 and <= MaxHours))
            .WithMessage("The usage hours field must be between 0 and 24.")
            .OverridePropertyName("usage_hours");
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var barcodes = command.Barcodes ?? [];
            for (var index = 0; index < barcodes.Count; index++)
            {
                if (barcodes[index].Length > PpeAsset.SerialCodeMaxLength)
                {
                    context.AddFailure(
                        string.Create(CultureInfo.InvariantCulture, $"barcodes.{index}"),
                        string.Create(CultureInfo.InvariantCulture, $"The barcodes.{index} field must not be greater than 60 characters."));
                }
            }
        });
    }
}
