// <copyright file="AddCustomsTariffRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Validates <see cref="AddCustomsTariffRateCommand"/>.</summary>
public sealed class AddCustomsTariffRateCommandValidator : AbstractValidator<AddCustomsTariffRateCommand>
{
    private const decimal HighestMeasure = 999_999_999m;
    private const decimal HighestRate = 99_999_999_999m;
    private const decimal HighestCharge = 9_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="AddCustomsTariffRateCommandValidator"/> class.</summary>
    public AddCustomsTariffRateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Basis.Value))
            {
                CustomsChecks.Required(context, "basis");
            }

            CustomsChecks.OneOf(context, "basis", command.Basis, CustomsRateBases.All, notNull: false);
            if (command.Rate.Value is null)
            {
                CustomsChecks.Required(context, "rate");
            }

            CustomsChecks.Range(context, "rate", command.Rate.Value, 0, HighestRate);
            CustomsChecks.Country(context, "destination_country", command.DestinationCountry.Value);
            Number(context, "min_weight_kg", command.MinWeightKg, HighestMeasure);
            Number(context, "min_volume_m3", command.MinVolumeM3, HighestMeasure);
            Number(context, "minimum_charge", command.MinimumCharge, HighestCharge);
            Upper(context, "max_weight_kg", command.MaxWeightKg.Value, command.MinWeightKg.Value);
            Upper(context, "max_volume_m3", command.MaxVolumeM3.Value, command.MinVolumeM3.Value);
        });
    }

    private static void Number(ValidationContext<AddCustomsTariffRateCommand> context, string field, Optional<decimal?> value, decimal highest)
    {
        if (value.HasValue && value.Value is null)
        {
            CustomsChecks.Required(context, field);
        }

        CustomsChecks.Range(context, field, value.Value, 0, highest);
    }

    private static void Upper(ValidationContext<AddCustomsTariffRateCommand> context, string field, decimal? value, decimal? lower)
    {
        CustomsChecks.Range(context, field, value, 0, HighestMeasure);
        if (value < (lower ?? 0m))
        {
            context.AddFailure(field, $"The {CustomsChecks.Label(field)} field must not be less than the minimum.");
        }
    }
}
