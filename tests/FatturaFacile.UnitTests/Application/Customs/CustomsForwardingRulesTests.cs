// <copyright file="CustomsForwardingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Consolidations;
using FatturaFacile.Application.Customs.OriginCertificates;
using FatturaFacile.Application.Customs.Quotes;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.UnitTests.Application.Customs;

/// <summary>The pricing, sharing, numbering and validation rules of quotes, consolidations and certificates.</summary>
public sealed class CustomsForwardingRulesTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    /// <summary>The grid must be active, of the service and currency, and valid on the day.</summary>
    [Fact]
    public void SelectGrid_PicksTheLatestValidGrid()
    {
        var dossier = Dossier();
        var latest = Grid(new DateOnly(2026, 1, 1), null);
        var older = Grid(validFrom: null, Day);
        var expired = Grid(null, Day.AddDays(-1));
        var future = Grid(Day.AddDays(1), null);

        Assert.Same(latest, CustomsFreightPricing.SelectGrid([older, expired, future, latest], dossier, Day));
        Assert.Null(CustomsFreightPricing.SelectGrid([expired, future], dossier, Day));
    }

    /// <summary>A rate of the destination goes before a rate for any; ranges exclude the others.</summary>
    [Fact]
    public void SelectRate_PrefersTheDestination()
    {
        var dossier = Dossier();
        var any = new CustomsTariffGridRate { Rate = 1m };
        var swiss = new CustomsTariffGridRate { Rate = 2m, DestinationCountry = "CH" };
        var heavy = new CustomsTariffGridRate { MinWeightKg = 1000m };

        Assert.Same(swiss, CustomsFreightPricing.SelectRate([any, swiss], dossier));
        Assert.Same(any, CustomsFreightPricing.SelectRate([heavy, any], dossier));
        Assert.Null(CustomsFreightPricing.SelectRate([heavy], dossier));
    }

    /// <summary>The price follows the basis, never below the minimum, less the discount.</summary>
    /// <param name="basis">The basis.</param>
    /// <param name="minimum">The minimum charge.</param>
    /// <param name="expected">The price.</param>
    [Theory]
    [InlineData(CustomsRateBases.Flat, 0, 9)]
    [InlineData(CustomsRateBases.PerKg, 0, 900)]
    [InlineData(CustomsRateBases.PerM3, 0, 18)]
    [InlineData(CustomsRateBases.Flat, 50, 45)]
    public void Price_FollowsBasisMinimumAndDiscount(string basis, int minimum, int expected)
    {
        var rate = new CustomsTariffGridRate { Basis = basis, Rate = 10m, MinimumCharge = minimum };

        Assert.Equal(expected, CustomsFreightPricing.Price(rate, Dossier(), 10m));
    }

    /// <summary>The shares add up to the freight and are never negative.</summary>
    [Fact]
    public void Split_GivesTheRemainderToTheLast()
    {
        Assert.Equal([33.33m, 33.33m, 33.34m], CustomsFreightAllocation.Split(100m, [1m, 1m, 1m]));
        Assert.All(CustomsFreightAllocation.Split(0.01m, [1m, 1m, 0m]), share => Assert.True(share >= 0));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => CustomsFreightAllocation.Split(1m, [0m]));
    }

    /// <summary>Numbers follow the highest of the series.</summary>
    [Fact]
    public void NextNumber_FollowsTheHighest()
    {
        Assert.Equal("EUR1-2026-00001", CustomsCertificateRules.NextNumber("EUR1-2026-", []));
        Assert.Equal("EUR1-2026-00008", CustomsCertificateRules.NextNumber("EUR1-2026-", ["EUR1-2026-00007", "EUR1-2026-x"]));
    }

    /// <summary>Spot quotes, statuses, consolidations and certificates check their fields.</summary>
    [Fact]
    public void Validators_CheckTheirFields()
    {
        var spot = new CreateCustomsSpotQuoteCommandValidator();
        var line = new CustomsQuoteLineInput("Pickup", 1m, 10m);
        Assert.True(spot.Validate(new CreateCustomsSpotQuoteCommand { Lines = Lines(line) }).IsValid);
        Assert.False(spot.Validate(new CreateCustomsSpotQuoteCommand()).IsValid);
        Assert.False(spot.Validate(new CreateCustomsSpotQuoteCommand { Lines = Lines(line with { Quantity = 0.0001m }) }).IsValid);
        Assert.False(spot.Validate(new CreateCustomsSpotQuoteCommand { Lines = Lines([.. Enumerable.Repeat(line, 501)]) }).IsValid);

        var status = new SetCustomsQuoteStatusCommandValidator();
        Assert.True(status.Validate(new SetCustomsQuoteStatusCommand { Status = new("sent") }).IsValid);
        Assert.False(status.Validate(new SetCustomsQuoteStatusCommand { Status = new("draft") }).IsValid);

        var consolidation = new CreateCustomsConsolidationCommandValidator();
        Assert.True(consolidation.Validate(new CreateCustomsConsolidationCommand { Reference = new("G"), FreightCost = new(1m), Currency = new("CHF") }).IsValid);
        Assert.False(consolidation.Validate(new CreateCustomsConsolidationCommand { Reference = new("G"), FreightCost = new(-1m), Currency = new("12A") }).IsValid);

        var certificate = new IssueCustomsCertificateCommandValidator();
        var item = Guid.NewGuid();
        var input = new CustomsCertificateLineInput(item, "8471", "P", null, 1m);
        var valid = new IssueCustomsCertificateCommand { InvoiceId = new(Guid.NewGuid()), CertificateType = new("eur1"), IssuingAuthority = new("Office") };
        Assert.True(certificate.Validate(valid).IsValid);
        Assert.False(certificate.Validate(valid with { CertificateType = new("form_a") }).IsValid);
        Assert.False(certificate.Validate(valid with { Lines = new([input, input]) }).IsValid);
        Assert.False(certificate.Validate(valid with { Lines = new([input with { OriginCriterion = "Z", InvoiceItemId = null }]) }).IsValid);
    }

    private static Optional<IReadOnlyList<CustomsQuoteLineInput>?> Lines(params CustomsQuoteLineInput[] quoted) => new(quoted);

    private static CustomsDossier Dossier() => new() { ServiceType = "forwarding", Currency = "CHF", DestinationCountry = "CH", GrossWeightKg = 100m, VolumeM3 = 2m };

    private static CustomsTariffGrid Grid(DateOnly? validFrom, DateOnly? validTo) =>
        new() { Name = "Grid", ServiceType = "forwarding", Currency = "CHF", IsActive = true, ValidFrom = validFrom, ValidTo = validTo };
}
