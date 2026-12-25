// <copyright file="CreateCustomsPortalShipmentRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>Validates <see cref="CreateCustomsPortalShipmentRequestCommand"/>.</summary>
public sealed class CreateCustomsPortalShipmentRequestCommandValidator : AbstractValidator<CreateCustomsPortalShipmentRequestCommand>
{
    private const decimal Largest = 999_999_999m;

    private static readonly string[] Directions = [CustomsDeclarationTypes.Import, CustomsDeclarationTypes.Export, CustomsDeclarationTypes.Transit];

    /// <summary>Initializes a new instance of the <see cref="CreateCustomsPortalShipmentRequestCommandValidator"/> class.</summary>
    public CreateCustomsPortalShipmentRequestCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Require(context, "service_type", command.ServiceType.Value);
            CustomsChecks.Text(context, "service_type", command.ServiceType, 40);
            Require(context, "direction", command.Direction.Value);
            if (!string.IsNullOrWhiteSpace(command.Direction.Value))
            {
                CustomsChecks.OneOf(context, "direction", command.Direction, Directions);
            }

            Require(context, "origin_country", command.OriginCountry.Value);
            CustomsChecks.Country(context, "origin_country", command.OriginCountry.Value);
            Require(context, "destination_country", command.DestinationCountry.Value);
            CustomsChecks.Country(context, "destination_country", command.DestinationCountry.Value);
            if (command.GrossWeightKg.Value is not { } weight)
            {
                CustomsChecks.Required(context, "gross_weight_kg");
            }
            else if (weight is <= 0m or > Largest)
            {
                context.AddFailure("gross_weight_kg", "The gross weight kg field must be greater than 0.");
            }

            CustomsChecks.Range(context, "volume_m3", command.VolumeM3.Value, 0m, Largest);
            if (command.Packages.Value is not { } packages)
            {
                CustomsChecks.Required(context, "packages");
            }
            else if (packages < 1)
            {
                context.AddFailure("packages", "The packages field must be at least 1.");
            }

            CustomsChecks.Text(context, "notes", command.Notes, 2000);
        });
    }

    private static void Require(ValidationContext<CreateCustomsPortalShipmentRequestCommand> context, string field, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            CustomsChecks.Required(context, field);
        }
    }
}
