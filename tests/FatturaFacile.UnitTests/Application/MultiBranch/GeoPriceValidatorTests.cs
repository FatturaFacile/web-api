// <copyright file="GeoPriceValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Domain.MultiBranch;

namespace FatturaFacile.UnitTests.Application.MultiBranch;

/// <summary>Validators of the geographic price lists and of the branch profit and loss.</summary>
public sealed class GeoPriceValidatorTests
{
    /// <summary>A new list needs code, name and currency.</summary>
    [Fact]
    public void Save_RequiresCodeNameAndCurrency()
    {
        var errors = new SaveGeoPriceListCommandValidator().Validate(new SaveGeoPriceListCommand()).Errors.ConvertAll(e => e.PropertyName);

        Assert.Contains("code", errors);
        Assert.Contains("name", errors);
        Assert.Contains("currency_code", errors);
    }

    /// <summary>Every out of range value is reported under its field.</summary>
    [Fact]
    public void Save_RefusesValuesOutOfRange()
    {
        var command = new SaveGeoPriceListCommand
        {
            Id = Guid.NewGuid(),
            CurrencyCode = new Optional<string?>("USD"),
            RegionalMarkupOrDiscountPct = new Optional<decimal?>(-101m),
            TransportZoneSurchargeType = new Optional<string?>("Other"),
            TransportZoneSurchargeValue = new Optional<decimal?>(-1m),
            Priority = new Optional<int?>(-1),
            Zones = new Optional<GeoZones?>(new GeoZones(["CHE"], ["TIC"], [new string('r', 61)], ["COM"], ["x"])),
            TransportZoneWeightTiers = new Optional<IReadOnlyList<GeoWeightTierInput>?>([new(0m, null)]),
            Overrides = new Optional<IReadOnlyList<GeoPriceOverrideInput>?>([new(null, -1m, 0m), new(Guid.NewGuid(), null, null)]),
        };

        var errors = new SaveGeoPriceListCommandValidator().Validate(command).Errors.ConvertAll(e => e.PropertyName);

        string[] expected =
        [
            "currency_code", "regional_markup_or_discount_pct", "transport_zone_surcharge_type", "transport_zone_surcharge_value", "priority",
            "region_canton_or_branch_list.countries.0", "region_canton_or_branch_list.cantons.0", "region_canton_or_branch_list.regions.0",
            "region_canton_or_branch_list.provinces.0", "region_canton_or_branch_list.branch_ids.0",
            "transport_zone_weight_tiers.0.up_to_kg", "transport_zone_weight_tiers.0.amount",
            "overrides.0.product_id", "overrides.0.override_unit_price", "overrides.0.min_quantity", "overrides.1.override_unit_price",
        ];
        Assert.All(expected, field => Assert.Contains(field, errors));
    }

    /// <summary>The item prices must be sent and are limited.</summary>
    [Fact]
    public void Sync_RequiresTheListAndLimitsIt()
    {
        var validator = new SyncGeoPriceOverridesCommandValidator();
        var many = Enumerable.Repeat(new GeoPriceOverrideInput(Guid.NewGuid(), 1m, 1m), GeoPriceChecks.MaxOverrides + 1).ToList();

        Assert.False(validator.Validate(new SyncGeoPriceOverridesCommand(Guid.NewGuid(), Overrides: null)).IsValid);
        Assert.False(validator.Validate(new SyncGeoPriceOverridesCommand(Guid.NewGuid(), many)).IsValid);
        Assert.True(validator.Validate(new SyncGeoPriceOverridesCommand(Guid.NewGuid(), [])).IsValid);
    }

    /// <summary>A price needs a product and a positive quantity.</summary>
    [Fact]
    public void Resolve_ChecksItsFields()
    {
        var validator = new ResolveGeoPriceQueryValidator();

        var errors = validator.Validate(new ResolveGeoPriceQuery { Country = "CHE", Currency = "USD", WeightKg = -1m }).Errors.ConvertAll(e => e.PropertyName);

        Assert.All(["product_id", "quantity", "country", "currency", "weight_kg"], field => Assert.Contains(field, errors));
        Assert.True(validator.Validate(new ResolveGeoPriceQuery { ProductId = Guid.NewGuid(), Quantity = 1m }).IsValid);
    }

    /// <summary>The report needs a period in order.</summary>
    [Fact]
    public void ProfitAndLoss_RequiresAnOrderedPeriod()
    {
        var validator = new GetBranchProfitAndLossQueryValidator();

        Assert.Equal(2, validator.Validate(new GetBranchProfitAndLossQuery(From: null, To: null, BranchIds: null)).Errors.Count);
        Assert.False(validator.Validate(new GetBranchProfitAndLossQuery(new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1), BranchIds: null)).IsValid);
        Assert.True(validator.Validate(new GetBranchProfitAndLossQuery(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1), BranchIds: null)).IsValid);
    }

    /// <summary>The margins follow the sums, and without revenues the percentages are zero.</summary>
    [Fact]
    public void Tally_ComputesTheMargins()
    {
        var tally = new BranchPnlTally { Revenue = 200m, Cogs = 50m, DirectExpenses = 30m };
        tally.Add(new BranchPnlTally { TransportSurcharges = 4m });

        var figures = tally.ToFigures();

        Assert.Equal((150m, 75m, 120m, 60m, 4m), (figures.GrossMargin, figures.GrossMarginPct, figures.NetMargin, figures.NetMarginPct, figures.TransportSurcharges));
        Assert.Equal(0m, new BranchPnlTally { Cogs = 1m }.ToFigures().GrossMarginPct);
        Assert.True(new BranchPnlTally().IsEmpty);
    }
}
