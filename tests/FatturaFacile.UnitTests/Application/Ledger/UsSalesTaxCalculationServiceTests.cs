// <copyright file="UsSalesTaxCalculationServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsSalesTaxCalculationServiceTests
{
    private static readonly DateOnly Day = new(2026, 3, 10);
    private readonly InMemoryRepository<UsTaxJurisdiction> _jurisdictions = new();
    private readonly InMemoryRepository<UsTaxRate> _rates = new();
    private readonly InMemoryRepository<UsTaxExemptionCertificate> _certificates = new();
    private readonly InMemoryRepository<UsTaxNexus> _nexuses = new();

    [Fact]
    public async Task CalculateAsync_TaxesGoodsAndShippingPerJurisdictionAndRoundsHalfAwayFromZero()
    {
        var state = AddJurisdiction("S", "state");
        var county = AddJurisdiction("K", "county", county: "Kern");
        _ = AddRate(state, 6.25m, shipping: true);
        _ = AddRate(county, 1.5m, shipping: false);

        var dto = await Service().CalculateAsync(Sale(taxable: 100.10m, shipping: 10m, county: "Kern"), Day, CancellationToken.None);

        Assert.Equal(("CA", "2026-03-10", "100.10", "10.00", "7.7500", "8.39", "118.49", false), (dto.State, dto.Date, dto.TaxableAmount, dto.ShippingAmount, dto.CombinedRatePercent, dto.TaxAmount, dto.TotalAmount, dto.Exempt));
        Assert.Equal(("6.26", "0.63", "6.89"), (dto.Breakdown[0].TaxOnGoods, dto.Breakdown[0].TaxOnShipping, dto.Breakdown[0].TaxAmount));
        Assert.Equal(("1.50", "0.00", "1.50"), (dto.Breakdown[1].TaxOnGoods, dto.Breakdown[1].TaxOnShipping, dto.Breakdown[1].TaxAmount));
    }

    [Fact]
    public async Task CalculateAsync_RoundsAMidpointUp()
    {
        _ = AddRate(AddJurisdiction("S", "state"), 5m);

        var dto = await Service().CalculateAsync(Sale(taxable: 0.10m), Day, CancellationToken.None);

        Assert.Equal("0.01", dto.TaxAmount);
    }

    [Fact]
    public async Task CalculateAsync_AWholeStateCertificateExemptsEveryJurisdiction()
    {
        var customer = Guid.NewGuid();
        _ = AddRate(AddJurisdiction("S", "state"), 6m);
        _ = AddRate(AddJurisdiction("K", "county", county: "Kern"), 1m);
        var certificate = AddCertificate(customer, null);

        var dto = await Service().CalculateAsync(Sale(taxable: 100m, county: "Kern", customer: customer), Day, CancellationToken.None);

        Assert.Equal((true, "0.00", "0.0000"), (dto.Exempt, dto.TaxAmount, dto.CombinedRatePercent));
        Assert.All(dto.Breakdown, l => Assert.Equal((true, (Guid?)certificate.Id), (l.Exempt, l.ExemptionCertificateId)));
    }

    [Fact]
    public async Task CalculateAsync_ALimitedCertificateExemptsOnlyItsJurisdiction()
    {
        var customer = Guid.NewGuid();
        var state = AddJurisdiction("S", "state");
        _ = AddRate(state, 6m);
        var county = AddJurisdiction("K", "county", county: "Kern");
        _ = AddRate(county, 1m);
        _ = AddCertificate(customer, county.Id);

        var dto = await Service().CalculateAsync(Sale(taxable: 100m, county: "Kern", customer: customer), Day, CancellationToken.None);

        Assert.Equal((false, "6.00", "6.0000"), (dto.Exempt, dto.TaxAmount, dto.CombinedRatePercent));
        Assert.Equal([false, true], dto.Breakdown.Select(l => l.Exempt));
        Assert.Null(dto.Breakdown[0].ExemptionCertificateId);
    }

    [Fact]
    public async Task CalculateAsync_IgnoresInactiveExpiredAndForeignCertificates()
    {
        var customer = Guid.NewGuid();
        _ = AddRate(AddJurisdiction("S", "state"), 6m);
        _ = AddCertificate(customer, null, active: false);
        _ = AddCertificate(customer, null, expires: Day.AddDays(-1));
        _ = AddCertificate(Guid.NewGuid(), null);

        var dto = await Service().CalculateAsync(Sale(taxable: 100m, customer: customer), Day, CancellationToken.None);

        Assert.Equal(("6.00", false), (dto.TaxAmount, dto.Breakdown[0].Exempt));
    }

    [Fact]
    public async Task CalculateAsync_WithoutACustomerNoCertificateApplies()
    {
        _ = AddRate(AddJurisdiction("S", "state"), 6m);
        _ = AddCertificate(Guid.NewGuid(), null);

        var dto = await Service().CalculateAsync(Sale(taxable: 100m), Day, CancellationToken.None);

        Assert.Equal("6.00", dto.TaxAmount);
    }

    [Fact]
    public async Task CalculateAsync_ReportsTheNexusInForceOnTheDay()
    {
        var service = Service();

        var none = await service.CalculateAsync(Sale(taxable: 1m), Day, CancellationToken.None);
        var nexus = new UsTaxNexus("CA", "physical", new DateOnly(2026, 1, 1));
        _nexuses.Items.Add(nexus);
        var active = await service.CalculateAsync(Sale(taxable: 1m), Day, CancellationToken.None);
        var before = await service.CalculateAsync(Sale(taxable: 1m), new DateOnly(2025, 12, 31), CancellationToken.None);
        nexus.Revise("physical", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1), null, null, null);
        var ended = await service.CalculateAsync(Sale(taxable: 1m), Day, CancellationToken.None);
        _nexuses.Items.Add(new UsTaxNexus("NY", "physical", new DateOnly(2020, 1, 1)));
        var otherState = await service.CalculateAsync(Sale(taxable: 1m), Day, CancellationToken.None);

        Assert.Equal([false, true, false, false, false], [none.Nexus, active.Nexus, before.Nexus, ended.Nexus, otherState.Nexus]);
    }

    [Fact]
    public async Task CalculateAsync_WithoutJurisdictionsThereIsNoTaxAndNothingIsExempt()
    {
        var dto = await Service().CalculateAsync(Sale(taxable: 50m, shipping: 5m), Day, CancellationToken.None);

        Assert.Equal((false, "0.00", "55.00", "0.0000"), (dto.Exempt, dto.TaxAmount, dto.TotalAmount, dto.CombinedRatePercent));
        Assert.Empty(dto.Breakdown);
    }

    [Fact]
    public async Task CalculateAsync_UpperCasesTheState()
    {
        _ = AddRate(AddJurisdiction("S", "state"), 6m);

        var dto = await Service().CalculateAsync(Sale(taxable: 100m) with { State = "ca" }, Day, CancellationToken.None);

        Assert.Equal(("CA", "6.00"), (dto.State, dto.TaxAmount));
    }

    [Fact]
    public Task CalculateAsync_RejectsAMissingSale() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Service().CalculateAsync(null!, Day, CancellationToken.None));

    private static CalculateUsSalesTaxQuery Sale(decimal taxable, decimal? shipping = null, string? county = null, Guid? customer = null) =>
        new() { State = "CA", TaxableAmount = taxable, ShippingAmount = shipping, County = county, CustomerId = customer };

    private UsSalesTaxCalculationService Service() =>
        new(new UsSalesTaxRateResolver(_jurisdictions, _rates), _certificates, _nexuses);

    private UsTaxJurisdiction AddJurisdiction(string code, string level, string? county = null)
    {
        var jurisdiction = new UsTaxJurisdiction(code, code, "CA", level, county);
        _jurisdictions.Items.Add(jurisdiction);
        return jurisdiction;
    }

    private UsTaxRate AddRate(UsTaxJurisdiction jurisdiction, decimal percent, bool shipping = false)
    {
        var rate = new UsTaxRate(jurisdiction.Id, percent, new DateOnly(2020, 1, 1), null, shipping);
        _rates.Items.Add(rate);
        return rate;
    }

    private UsTaxExemptionCertificate AddCertificate(Guid customer, Guid? jurisdiction, bool active = true, DateOnly? expires = null)
    {
        var certificate = new UsTaxExemptionCertificate(customer, "CA", "C-1", new DateOnly(2020, 1, 1));
        certificate.Revise(jurisdiction, "C-1", "resale", new DateOnly(2020, 1, 1), expires, active, notes: null);
        _certificates.Items.Add(certificate);
        return certificate;
    }
}
