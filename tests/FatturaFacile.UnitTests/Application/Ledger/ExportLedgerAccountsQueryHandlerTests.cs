// <copyright file="ExportLedgerAccountsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportLedgerAccountsQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<ITenantProvider> _tenants = new();

    public ExportLedgerAccountsQueryHandlerTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc));
        var cash = _harness.AddAccount("1000");
        cash.SetTemplateCode("ch_kmu_pme");
        var bank = _harness.AddAccount("1020");
        bank.SetActive(active: false);
        _ = _harness.AddMapping(cash, "22.02");
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_DefaultsToAnExcelWorkbook()
    {
        var file = await CreateHandler().Handle(new ExportLedgerAccountsQuery(), CancellationToken.None);

        Assert.Equal(ExportLedgerAccountsQueryHandler.XlsxContentType, file.ContentType);
        Assert.Equal("chart-of-accounts-2026-05-06.xlsx", file.FileName);
        Assert.Equal((byte)'P', file.Content.Span[0]);
    }

    [Fact]
    public async Task Handle_FallsBackToExcelForAnUnknownFormat()
    {
        var file = await CreateHandler().Handle(new ExportLedgerAccountsQuery("pdf"), CancellationToken.None);

        Assert.EndsWith(".xlsx", file.FileName, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_ExportsCsv()
    {
        var file = await CreateHandler().Handle(new ExportLedgerAccountsQuery(" CSV "), CancellationToken.None);

        Assert.Equal(ExportLedgerAccountsQueryHandler.CsvContentType, file.ContentType);
        Assert.Equal("chart-of-accounts-2026-05-06.csv", file.FileName);
        Assert.Contains("1020", Encoding.UTF8.GetString(file.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_ExportsXmlWithTheTenantAndTheFilter()
    {
        var tenant = Guid.NewGuid();
        _tenants.SetupGet(t => t.TenantId).Returns(tenant);

        var file = await CreateHandler().Handle(new ExportLedgerAccountsQuery("xml", "ch_kmu_pme"), CancellationToken.None);

        Assert.Equal(ExportLedgerAccountsQueryHandler.XmlContentType, file.ContentType);
        var root = XDocument.Parse(Encoding.UTF8.GetString(file.Content.Span)).Root!;
        Assert.Equal(tenant.ToString(), root.Element("Metadata")!.Element("TenantId")!.Value);
        Assert.Equal("ch_kmu_pme", root.Element("Metadata")!.Element("TemplateFilter")!.Value);
        Assert.Single(root.Element("Accounts")!.Elements("Account"));
        Assert.Single(root.Element("Mappings")!.Elements("Mapping"));
    }

    [Fact]
    public async Task Handle_FiltersByTheActiveFlag()
    {
        var file = await CreateHandler().Handle(new ExportLedgerAccountsQuery("csv", IsActive: false), CancellationToken.None);

        var text = Encoding.UTF8.GetString(file.Content.Span);
        Assert.Contains("\"1020\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain("\"1000\";", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_ExportsEveryMappingWhenNoAccountMatches()
    {
        var file = await CreateHandler().Handle(new ExportLedgerAccountsQuery("xml", "fr_pcg"), CancellationToken.None);

        var root = XDocument.Parse(Encoding.UTF8.GetString(file.Content.Span)).Root!;
        Assert.Empty(root.Element("Accounts")!.Elements("Account"));
        Assert.Single(root.Element("Mappings")!.Elements("Mapping"));
    }

    private ExportLedgerAccountsQueryHandler CreateHandler() =>
        new(_harness.Accounts, _harness.Mappings, _harness.Presenter, _clock.Object, _tenants.Object);
}
