// <copyright file="AddCustomsDossierDeliveryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Validates <see cref="AddCustomsDossierDeliveryCommand"/>.</summary>
public sealed class AddCustomsDossierDeliveryCommandValidator : AbstractValidator<AddCustomsDossierDeliveryCommand>
{
    private const decimal Highest = 999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="AddCustomsDossierDeliveryCommandValidator"/> class.</summary>
    public AddCustomsDossierDeliveryCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Packages.Value is null)
            {
                CustomsChecks.Required(context, "packages");
            }

            CustomsChecks.Range(context, "packages", command.Packages.Value, 1, Highest);
            CustomsChecks.Range(context, "gross_weight_kg", command.GrossWeightKg.Value, 0, Highest);
            CustomsChecks.Text(context, "recipient", command.Recipient, 120);
        });
    }
}
