// <copyright file="CalculateUsSalesTaxQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CalculateUsSalesTaxQueryHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_ChargesEveryCoveringJurisdictionAndRoundsEachToCents()
    {
        _harness.GrantAccounting();
        var state = _harness.AddJurisdiction("US-CA", "CA");
        var county = _harness.AddJurisdiction("CA-KERN", "CA", UsTaxVocabulary.LevelCounty, county: "Kern");
        _ = _harness.AddJurisdiction("CA-LA", "CA", UsTaxVocabulary.LevelCounty, county: "Los Angeles");
        _ = _harness.AddRate(state, 7.25m, shipping: true);
        _ = _harness.AddRate(county, 1m);
        _ = _harness.AddNexus("CA");

        var dto = await Handler().Handle(Query() with { State = "ca", County = "kern", TaxableAmount = 100m, ShippingAmount = 10m }, CancellationToken.None);

        Assert.Equal(("CA", "2027-01-15", "100.00", "10.00", "8.2500", "8.98", "118.98", false, true), (dto.State, dto.Date, dto.TaxableAmount, dto.ShippingAmount, dto.CombinedRatePercent, dto.TaxAmount, dto.TotalAmount, dto.Exempt, dto.Nexus));
        Assert.Equal(["US-CA", "CA-KERN"], dto.Breakdown.Select(b => b.Code));
        Assert.Equal(("7.25", "0.73", "7.98"), (dto.Breakdown[0].TaxOnGoods, dto.Breakdown[0].TaxOnShipping, dto.Breakdown[0].TaxAmount));
        Assert.Equal(("1.00", "0.00"), (dto.Breakdown[1].TaxOnGoods, dto.Breakdown[1].TaxOnShipping));
    }

    [Fact]
    public async Task Handle_UsesTheRateInForceOnTheDayAndTheLatestOne()
    {
        _harness.GrantAccounting();
        var state = _harness.AddJurisdiction();
        _ = _harness.AddRate(state, 5m, "2020-01-01", "2024-12-31");
        _ = _harness.AddRate(state, 6m, "2025-01-01");
        _ = _harness.AddRate(state, 7m, "2026-06-01");
        _ = _harness.AddRate(state, 9m, "2028-01-01");

        var dto = await Handler().Handle(Query() with { Date = new DateOnly(2026, 7, 1) }, CancellationToken.None);
        var old = await Handler().Handle(Query() with { Date = new DateOnly(2024, 6, 1) }, CancellationToken.None);

        Assert.Equal("7.0000", Assert.Single(dto.Breakdown).RatePercent);
        Assert.Equal("5.0000", Assert.Single(old.Breakdown).RatePercent);
    }

    [Fact]
    public async Task Handle_IgnoresInactiveJurisdictionsAndJurisdictionsWithoutARateInForce()
    {
        _harness.GrantAccounting();
        var inactive = _harness.AddJurisdiction("US-CA", "CA", active: false);
        _ = _harness.AddRate(inactive);
        var future = _harness.AddJurisdiction("CA-LA", "CA", UsTaxVocabulary.LevelCounty, county: "Los Angeles");
        _ = _harness.AddRate(future, 1m, "2030-01-01");

        var dto = await Handler().Handle(Query() with { County = "Los Angeles" }, CancellationToken.None);
        var nothing = await Handler().Handle(Query() with { State = "ZZ" }, CancellationToken.None);

        Assert.Empty(dto.Breakdown);
        Assert.Equal(("0.00", "0.0000", "100.00", false, false), (dto.TaxAmount, dto.CombinedRatePercent, dto.TotalAmount, dto.Exempt, dto.Nexus));
        Assert.Empty(nothing.Breakdown);
    }

    [Fact]
    public async Task Handle_ACertificateOfTheWholeStateExemptsEverything()
    {
        _harness.GrantAccounting();
        var customer = Guid.NewGuid();
        var state = _harness.AddJurisdiction();
        var county = _harness.AddJurisdiction("CA-KERN", "CA", UsTaxVocabulary.LevelCounty, county: "Kern");
        _ = _harness.AddRate(state, 7.25m);
        _ = _harness.AddRate(county, 1m);
        var certificate = _harness.AddCertificate(customer);

        var dto = await Handler().Handle(Query() with { County = "Kern", CustomerId = customer }, CancellationToken.None);

        Assert.True(dto.Exempt);
        Assert.Equal(("0.00", "0.0000", "100.00"), (dto.TaxAmount, dto.CombinedRatePercent, dto.TotalAmount));
        Assert.All(dto.Breakdown, b => Assert.True(b.Exempt));
        Assert.All(dto.Breakdown, b => Assert.Equal(certificate.Id, b.ExemptionCertificateId));
    }

    [Fact]
    public async Task Handle_ACertificateOfOneJurisdictionExemptsOnlyThatOne()
    {
        _harness.GrantAccounting();
        var customer = Guid.NewGuid();
        var state = _harness.AddJurisdiction();
        var county = _harness.AddJurisdiction("CA-KERN", "CA", UsTaxVocabulary.LevelCounty, county: "Kern");
        _ = _harness.AddRate(state, 7.25m);
        _ = _harness.AddRate(county, 1m);
        _ = _harness.AddCertificate(customer, jurisdictionId: county.Id);

        var dto = await Handler().Handle(Query() with { County = "Kern", CustomerId = customer }, CancellationToken.None);

        Assert.False(dto.Exempt);
        Assert.Equal(("7.25", "7.2500"), (dto.TaxAmount, dto.CombinedRatePercent));
        Assert.Equal([false, true], dto.Breakdown.Select(b => b.Exempt));
    }

    [Fact]
    public async Task Handle_IgnoresCertificatesThatDoNotApply()
    {
        _harness.GrantAccounting();
        var customer = Guid.NewGuid();
        _ = _harness.AddRate(_harness.AddJurisdiction(), 10m);
        _ = _harness.AddCertificate(customer, active: false);
        _ = _harness.AddCertificate(customer, expires: "2025-12-31");
        _ = _harness.AddCertificate(customer, issued: "2028-01-01");
        _ = _harness.AddCertificate(customer, "TX");
        _ = _harness.AddCertificate(Guid.NewGuid());

        var dto = await Handler().Handle(Query() with { CustomerId = customer }, CancellationToken.None);
        var anonymous = await Handler().Handle(Query(), CancellationToken.None);

        Assert.Equal("10.00", dto.TaxAmount);
        Assert.False(dto.Exempt);
        Assert.Equal("10.00", anonymous.TaxAmount);
    }

    [Fact]
    public async Task Handle_TheNexusFlagFollowsThePeriodOfTheNexus()
    {
        _harness.GrantAccounting();
        _ = _harness.AddNexus("CA", "2025-01-01", "2026-12-31");
        _ = _harness.AddNexus("TX", "2028-01-01");

        var inside = await Handler().Handle(Query() with { Date = new DateOnly(2026, 6, 1) }, CancellationToken.None);
        var after = await Handler().Handle(Query() with { Date = new DateOnly(2027, 1, 1) }, CancellationToken.None);
        var before = await Handler().Handle(Query() with { State = "TX" }, CancellationToken.None);

        Assert.Equal([true, false, false], [inside.Nexus, after.Nexus, before.Nexus]);
    }

    [Fact]
    public async Task Handle_AZipPrefixJurisdictionCoversTheSale()
    {
        _harness.GrantAccounting();
        var special = _harness.AddJurisdiction("CA-SP", "CA", UsTaxVocabulary.LevelSpecial, zipPrefix: "941");
        _ = _harness.AddRate(special, 0.5m);

        var covered = await Handler().Handle(Query() with { Zip = "94105" }, CancellationToken.None);
        var other = await Handler().Handle(Query() with { Zip = "90001" }, CancellationToken.None);
        var none = await Handler().Handle(Query(), CancellationToken.None);

        Assert.Single(covered.Breakdown);
        Assert.Empty(other.Breakdown);
        Assert.Empty(none.Breakdown);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(Query(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static CalculateUsSalesTaxQuery Query() => new() { State = "CA", TaxableAmount = 100m };

    private CalculateUsSalesTaxQueryHandler Handler() => new(_harness.Access, _harness.Calculator, _harness.Ledger.Clock.Object);
}
