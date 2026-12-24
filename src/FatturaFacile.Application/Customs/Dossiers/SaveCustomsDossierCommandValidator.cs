// <copyright file="SaveCustomsDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Validates <see cref="SaveCustomsDossierCommand"/>.</summary>
public sealed class SaveCustomsDossierCommandValidator : AbstractValidator<SaveCustomsDossierCommand>
{
    private const decimal Highest = 999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="SaveCustomsDossierCommandValidator"/> class.</summary>
    public SaveCustomsDossierCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var create = command.Id is null;
            Require(context, "customer_contact_id", create, command.CustomerContactId.HasValue, command.CustomerContactId.Value is null);
            Require(context, "service_type", create, command.ServiceType.HasValue, string.IsNullOrWhiteSpace(command.ServiceType.Value));
            Require(context, "direction", create, command.Direction.HasValue, string.IsNullOrWhiteSpace(command.Direction.Value));
            Require(context, "currency", create, command.Currency.HasValue, string.IsNullOrWhiteSpace(command.Currency.Value));
            CustomsChecks.Text(context, "service_type", command.ServiceType, 40);
            CustomsChecks.OneOf(context, "direction", command.Direction, CustomsDeclarationTypes.All, notNull: false);
            if (command.Currency.Value is { Length: not 3 })
            {
                context.AddFailure("currency", "The currency field must be 3 characters.");
            }

            if (create && command.Status.HasValue)
            {
                context.AddFailure("status", "The status field is prohibited.");
            }
            else
            {
                CustomsChecks.OneOf(context, "status", command.Status, CustomsDossierStatuses.All);
            }

            CustomsChecks.Country(context, "origin_country", command.OriginCountry.Value);
            CustomsChecks.Country(context, "destination_country", command.DestinationCountry.Value);
            CustomsChecks.OneOf(context, "incoterms", command.Incoterms, Incoterms.All, notNull: false);
            Number(context, "gross_weight_kg", command.GrossWeightKg);
            Number(context, "volume_m3", command.VolumeM3);
            if (command.Packages.HasValue && command.Packages.Value is null)
            {
                CustomsChecks.Required(context, "packages");
            }

            CustomsChecks.Range(context, "packages", command.Packages.Value, 0, Highest);
        });
    }

    private static void Require(ValidationContext<SaveCustomsDossierCommand> context, string field, bool create, bool sent, bool empty)
    {
        if ((create || sent) && empty)
        {
            CustomsChecks.Required(context, field);
        }
    }

    private static void Number(ValidationContext<SaveCustomsDossierCommand> context, string field, Optional<decimal?> value)
    {
        if (value.HasValue && value.Value is null)
        {
            CustomsChecks.Required(context, field);
        }

        CustomsChecks.Range(context, field, value.Value, 0, Highest);
    }
}
