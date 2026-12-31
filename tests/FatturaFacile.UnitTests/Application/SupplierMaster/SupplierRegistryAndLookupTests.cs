// <copyright file="SupplierRegistryAndLookupTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.SupplierMaster;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SupplierMaster;

/// <summary>The registry, its export and the public register lookups.</summary>
public sealed class SupplierRegistryAndLookupTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly Mock<ICompanyRegistryGateway> _gateway = new();

    /// <summary>The filters narrow the rows, the sort orders them and the page is cut.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Registry_FiltersSortsAndPages()
    {
        var alpha = _harness.AddSupplier("A-1", "Alpha");
        var beta = _harness.AddSupplier("B-1", "Beta");
        alpha.Rate(95m, "A");
        _harness.Repository<SupplierMasterProfile>().Items.Add(new SupplierMasterProfile { SupplierId = beta.Id, CountryCode = "CH" });
        _ = _harness.AddDocument(beta.Id, "rc_insurance", "2026-11-01");
        _ = _harness.AddDocument(alpha.Id, "iso_9001", "2026-12-15");
        var handler = Handlers();

        var page = await handler.Handle(new ListSupplierRegistryQuery(new RegistryFilter(Sort: "supplier_code", Direction: "desc"), 1, 1), CancellationToken.None);
        var swiss = await handler.Handle(new ListSupplierRegistryQuery(new RegistryFilter(Country: "CH"), null, null), CancellationToken.None);
        var expired = await handler.Handle(new ListSupplierRegistryQuery(new RegistryFilter(Certification: "expired"), null, null), CancellationToken.None);
        var expiring = await handler.Handle(new ListSupplierRegistryQuery(new RegistryFilter(Certification: "expiring"), null, null), CancellationToken.None);
        var tier = await handler.Handle(new ListSupplierRegistryQuery(new RegistryFilter(RatingTier: "A", Sort: "rating_score"), null, null), CancellationToken.None);
        var none = await handler.Handle(new ListSupplierRegistryQuery(new RegistryFilter(QualificationStatus: "blacklisted", Search: "alp"), null, null), CancellationToken.None);
        var blocked = await handler.Handle(new ListSupplierRegistryQuery(new RegistryFilter(PoBlocked: true, Sort: "created_at"), null, null), CancellationToken.None);

        Assert.Equal(2, page.Meta.Total);
        Assert.Equal("B-1", Assert.Single(page.Data).SupplierCode);
        Assert.Equal("Beta", Assert.Single(swiss.Data).CompanyName);
        Assert.Equal("Beta", Assert.Single(expired.Data).CompanyName);
        Assert.Equal("Alpha", Assert.Single(expiring.Data).CompanyName);
        Assert.Equal("Alpha", Assert.Single(tier.Data).CompanyName);
        Assert.Empty(none.Data);
        Assert.Empty(blocked.Data);
    }

    /// <summary>The export writes CSV, XLSX and PDF and neutralises formulas.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_WritesEveryFormat()
    {
        _ = _harness.AddSupplier("=1+1", "Alpha");
        var pdf = new Mock<ITabularPdfRenderer>();
        _ = pdf.Setup(p => p.RenderAsync(It.IsAny<TabularPdfDocument>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync([1, 2, 3]);
        var handler = Handlers(pdf.Object);
        var filter = new RegistryFilter(Search: "Alpha");

        var csv = await handler.Handle(new ExportSupplierRegistryQuery(filter, "csv"), CancellationToken.None);
        var xlsx = await handler.Handle(new ExportSupplierRegistryQuery(filter, "xlsx"), CancellationToken.None);
        var document = await handler.Handle(new ExportSupplierRegistryQuery(new RegistryFilter(), "pdf"), CancellationToken.None);

        Assert.Contains("'=1+1", Encoding.UTF8.GetString(csv.Content.Span), StringComparison.Ordinal);
        Assert.EndsWith(".xlsx", xlsx.FileName, StringComparison.Ordinal);
        Assert.False(xlsx.Content.IsEmpty);
        Assert.Equal("application/pdf", document.ContentType);
    }

    /// <summary>Zefix reports invalid, unavailable and unknown numbers, and stores what it found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Zefix_ReportsAndRecords()
    {
        var supplier = _harness.AddSupplier();
        var profile = new SupplierMasterProfile { SupplierId = supplier.Id, CountryCode = "CH" };
        _harness.Repository<SupplierMasterProfile>().Items.Add(profile);
        var handler = Lookups();

        var invalid = await handler.Handle(new LookupZefixCommand("CHE-1", null, null), CancellationToken.None);
        var unavailable = await handler.Handle(new LookupZefixCommand(null, "Alpha", null), CancellationToken.None);
        _ = _gateway.Setup(g => g.SearchZefixAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var unknown = await handler.Handle(new LookupZefixCommand("CHE-116.281.710", null, null), CancellationToken.None);
        _ = _gateway.Setup(g => g.SearchZefixAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new RegistryCompany("Alpha SA", "CHE116281710", "Lugano", "SA", Active: true)]);
        var found = await handler.Handle(new LookupZefixCommand("CHE-116.281.710", null, supplier.Id), CancellationToken.None);

        Assert.Equal("invalid_uid", invalid.Status);
        Assert.Equal("unavailable", unavailable.Status);
        Assert.Equal("not_found", unknown.Status);
        Assert.Equal("ok", found.Status);
        Assert.Equal("Lugano", profile.LegalSeat);
        Assert.Equal(_harness.Now, profile.ZefixVerifiedAt);
        Assert.NotNull(profile.LookupPayload);
    }

    /// <summary>VIES checks the format first and records only a valid number.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Vies_ReportsAndRecords()
    {
        var supplier = _harness.AddSupplier();
        var profile = new SupplierMasterProfile { SupplierId = supplier.Id };
        _harness.Repository<SupplierMasterProfile>().Items.Add(profile);
        var handler = Lookups();

        var format = await handler.Handle(new LookupViesCommand("it", "IT123", null), CancellationToken.None);
        var unavailable = await handler.Handle(new LookupViesCommand("DE", "DE 123", null), CancellationToken.None);
        _ = _gateway.Setup(g => g.CheckVatAsync("DE", "123", It.IsAny<CancellationToken>())).ReturnsAsync(new ViesAnswer(false, "---", " "));
        var invalid = await handler.Handle(new LookupViesCommand("DE", "123", supplier.Id), CancellationToken.None);
        var before = profile.ViesVerifiedAt;
        _ = _gateway.Setup(g => g.CheckVatAsync("IT", "00743110157", It.IsAny<CancellationToken>())).ReturnsAsync(new ViesAnswer(true, "Alpha", "Milano"));
        var valid = await handler.Handle(new LookupViesCommand("IT", "IT00743110157", supplier.Id), CancellationToken.None);

        Assert.Equal("invalid_format", format.Status);
        Assert.Equal("unavailable", unavailable.Status);
        Assert.Equal("invalid", invalid.Status);
        Assert.Null(invalid.Name);
        Assert.Null(before);
        Assert.Equal("ok", valid.Status);
        Assert.Equal(_harness.Now, profile.ViesVerifiedAt);
    }

    /// <inheritdoc/>
    public void Dispose() => _harness.Dispose();

    private SupplierRegistryHandlers Handlers(ITabularPdfRenderer? pdf = null) => new(
        _harness.Service<SupplierRegistry>(),
        Mock.Of<ITranslator>(),
        pdf ?? Mock.Of<ITabularPdfRenderer>(),
        _harness.CurrentUser.Object,
        _harness.Clock.Object);

    private RegistryLookupHandlers Lookups() => new(
        _gateway.Object,
        _harness.Service<SupplierVault>(),
        _harness.Repository<SupplierMasterProfile>(),
        _harness.Clock.Object,
        _harness.UnitOfWork.Object);
}
