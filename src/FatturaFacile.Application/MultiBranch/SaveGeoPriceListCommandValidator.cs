// <copyright file="SaveGeoPriceListCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.MultiBranch;
using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="SaveGeoPriceListCommand"/>; the rules that depend on the saved record are checked by the handler.</summary>
public sealed class SaveGeoPriceListCommandValidator : AbstractValidator<SaveGeoPriceListCommand>
{
    private static readonly string[] Currencies = ["CHF", "EUR"];

    /// <summary>Initializes a new instance of the <see cref="SaveGeoPriceListCommandValidator"/> class.</summary>
    public SaveGeoPriceListCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveGeoPriceListCommand command, ValidationContext<SaveGeoPriceListCommand> context)
    {
        var creating = command.Id is null;
        MultiBranchChecks.Required(context, "code", command.Code, 30, creating);
        MultiBranchChecks.Code(context, "code", command.Code.Value);
        MultiBranchChecks.Required(context, "name", command.Name, 200, creating);
        MultiBranchChecks.Required(context, "currency_code", command.CurrencyCode, 3, creating);
        MultiBranchChecks.OneOf(context, "currency_code", command.CurrencyCode.Value?.ToUpperInvariant(), Currencies);
        MultiBranchChecks.OneOf(context, "transport_zone_surcharge_type", command.TransportZoneSurchargeType.Value, GeoSurchargeTypes.All);

        if (command.RegionalMarkupOrDiscountPct.Value is < -100m or > 1000m)
        {
            context.AddFailure("regional_markup_or_discount_pct", "The regional markup or discount pct field must be between -100 and 1000.");
        }

        if (command.TransportZoneSurchargeValue.Value is < 0m or > 1_000_000_000m)
        {
            context.AddFailure("transport_zone_surcharge_value", "The transport zone surcharge value field must be between 0 and 1000000000.");
        }

        if (command.Priority.Value is < 0 or > 100000)
        {
            context.AddFailure("priority", "The priority field must be between 0 and 100000.");
        }

        Zones(context, command.Zones.Value);
        Tiers(context, command.TransportZoneWeightTiers.Value);
        if (command.Overrides.Value is { } overrides)
        {
            GeoPriceChecks.Overrides(context, overrides);
        }
    }

    private static void Zones(ValidationContext<SaveGeoPriceListCommand> context, GeoZones? sent)
    {
        if (sent is null)
        {
            return;
        }

        Each(context, "countries", sent.Countries, static value => value.Length == 2, "must be 2 characters");
        Each(context, "cantons", sent.Cantons, static value => value.Length == 2, "must be 2 characters");
        Each(context, "regions", sent.Regions, static value => value.Length <= 60, "must not be greater than 60 characters");
        Each(context, "provinces", sent.Provinces, static value => value.Length == 2, "must be 2 characters");
        Each(context, "branch_ids", sent.BranchIds, static value => Guid.TryParseExact(value, "D", out _), "must be a valid UUID");
    }

    private static void Each(ValidationContext<SaveGeoPriceListCommand> context, string key, IReadOnlyList<string> values, Func<string, bool> accepted, string rule)
    {
        for (var index = 0; index < values.Count; index++)
        {
            if (values[index].Length > 0 && !accepted(values[index]))
            {
                var field = string.Create(CultureInfo.InvariantCulture, $"region_canton_or_branch_list.{key}.{index}");
                context.AddFailure(field, $"The {field} field {rule}.");
            }
        }
    }

    private static void Tiers(ValidationContext<SaveGeoPriceListCommand> context, IReadOnlyList<GeoWeightTierInput>? sent)
    {
        for (var index = 0; index < (sent?.Count ?? 0); index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"transport_zone_weight_tiers.{index}.");
            if (sent![index].UpToKg <= 0m)
            {
                context.AddFailure(prefix + "up_to_kg", "The up to kg field must be greater than 0.");
            }

            if (sent[index].Amount is null or < 0m)
            {
                context.AddFailure(prefix + "amount", "The amount field is required and must be at least 0.");
            }
        }
    }
}
