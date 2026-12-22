// <copyright file="SaveIntrastatProductProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Intrastat;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Validates <see cref="SaveIntrastatProductProfileCommand"/>.</summary>
public sealed class SaveIntrastatProductProfileCommandValidator : AbstractValidator<SaveIntrastatProductProfileCommand>
{
    private const decimal QuantityMax = 9_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="SaveIntrastatProductProfileCommandValidator"/> class.</summary>
    public SaveIntrastatProductProfileCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveIntrastatProductProfileCommand command, ValidationContext<SaveIntrastatProductProfileCommand> context)
    {
        IntrastatChecks.OneOf(context, "supply_kind", command.SupplyKind, IntrastatSupplyKinds.All, required: true, creating: true);
        IntrastatChecks.Pattern(context, "cn8_code", command.Cn8Code, IntrastatPatterns.Cn8);
        Quantity(context, "net_mass_kg", command.NetMassKg);
        Quantity(context, "supplementary_units_per_unit", command.SupplementaryUnitsPerUnit);
        IntrastatChecks.Pattern(context, "service_code", command.ServiceCode, IntrastatPatterns.ServiceCode);
        IntrastatChecks.Pattern(context, "origin_country_code", command.OriginCountryCode, IntrastatPatterns.TwoLetters);
        IntrastatChecks.Pattern(context, "origin_province_code", command.OriginProvinceCode, IntrastatPatterns.TwoLetters);
    }

    private static void Quantity(ValidationContext<SaveIntrastatProductProfileCommand> context, string field, Optional<decimal?> value)
    {
        if (!value.HasValue || value.Value is not { } number)
        {
            return;
        }

        if (number < 0)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be at least 0.");
        }
        else if (number > QuantityMax)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {QuantityMax:0}."));
        }
    }
}
