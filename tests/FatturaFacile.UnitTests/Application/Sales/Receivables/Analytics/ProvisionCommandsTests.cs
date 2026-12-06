// <copyright file="ProvisionCommandsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Analytics;

public sealed class ProvisionCommandsTests
{
    private readonly ReceivablesAnalyticsHarness _harness = new();
    private readonly Guid _acme;

    public ProvisionCommandsTests()
    {
        _acme = _harness.AddCustomer("Acme").Id;
    }

    [Fact]
    public Task Handlers_RejectANullRequest() => Task.WhenAll(
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.SaveRatesHandler().Handle(null!, CancellationToken.None)),
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.PostHandler().Handle(null!, CancellationToken.None)));

    [Theory]
    [InlineData(TenantRoles.Member)]
    [InlineData("viewer")]
    public async Task SaveRates_WithoutTheManagerRole_IsForbidden(string role)
    {
        _harness.SetRole(role);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.SaveRatesHandler().Handle(Rates(("current", 1m)), CancellationToken.None));

        Assert.Empty(_harness.Rates.Added);
    }

    [Fact]
    public Task SaveRates_WithoutAMembership_IsForbidden() =>
        Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.SaveRatesHandler().Handle(Rates(("current", 1m)), CancellationToken.None));

    [Theory]
    [InlineData(TenantRoles.Owner)]
    [InlineData(TenantRoles.Admin)]
    [InlineData(TenantRoles.Accountant)]
    [InlineData("sales_manager")]
    public async Task SaveRates_ForAManager_StoresTheRates(string role)
    {
        _harness.SetRole(role);

        var stored = await _harness.SaveRatesHandler().Handle(Rates(("current", 1m)), CancellationToken.None);

        Assert.Equal("1.00", Assert.Single(stored).Value);
    }

    [Fact]
    public async Task SaveRates_CreatesTheRowsRoundsTheRatesAndIgnoresTheUnknownKeys()
    {
        _harness.SetRole(TenantRoles.Admin);

        var stored = await _harness.SaveRatesHandler().Handle(Rates(("current", 1.234m), ("1_30", 2m), ("unknown", 9m)), CancellationToken.None);

        Assert.Equal(["1_30=2.00", "current=1.23"], Pairs(stored));
        Assert.Equal(["current", "1_30"], _harness.Rates.Added.Select(r => r.BucketKey));
        Assert.Equal([1.23m, 2m], _harness.Rates.Added.Select(r => r.RatePercent));
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SaveRates_UpdatesTheExistingRowsAndReturnsTheOthersToo()
    {
        _harness.SetRole(TenantRoles.Admin);
        var current = _harness.AddRate("current", 1m);
        _ = _harness.AddRate("31_60", 4m);

        var stored = await _harness.SaveRatesHandler().Handle(Rates(("current", 7m), ("61_90", 12.5m)), CancellationToken.None);

        Assert.Equal(7m, current.RatePercent);
        Assert.Equal(["61_90"], _harness.Rates.Added.Select(r => r.BucketKey));
        Assert.Equal(["31_60=4.00", "61_90=12.50", "current=7.00"], Pairs(stored));
    }

    [Fact]
    public async Task SaveRates_WithoutRates_ReturnsTheStoredOnes()
    {
        _harness.SetRole(TenantRoles.Admin);
        _ = _harness.AddRate("current", 2m);

        var stored = await _harness.SaveRatesHandler().Handle(new SaveProvisionRatesCommand(), CancellationToken.None);

        Assert.Equal("2.00", Assert.Single(stored).Value);
        Assert.Empty(_harness.Rates.Added);
    }

    [Fact]
    public async Task SaveRates_KeepsOneRateWhenTheTenantHasDuplicates()
    {
        _harness.SetRole(TenantRoles.Admin);
        var first = _harness.AddRate("current", 2m);
        _ = _harness.AddRate("current", 3m);

        var stored = await _harness.SaveRatesHandler().Handle(Rates(("current", 5m)), CancellationToken.None);

        Assert.Equal(5m, first.RatePercent);
        Assert.Equal("5.00", Assert.Single(stored).Value);
    }

    [Fact]
    public async Task Post_WithoutTheManagerRole_IsForbidden()
    {
        _harness.SetRole(TenantRoles.Member);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None));

        Assert.Empty(_harness.Postings.Added);
    }

    [Fact]
    public async Task Post_WithNothingToProvide_BooksNothing()
    {
        _harness.SetRole(TenantRoles.Admin);

        var result = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None);

        Assert.False(result.Posted);
        Assert.Equal((0m, 0m, 0m), (result.TotalProvision, result.PreviousProvision, result.AdjustmentAmount));
        Assert.Null(result.Posting);
        Assert.Empty(_harness.Postings.Added);
        _harness.Journal.Verify(j => j.PostAsync(It.IsAny<ProvisionJournalRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Post_RecordsTheAdjustmentAndBooksItInTheLedger()
    {
        _harness.SetRole(TenantRoles.Accountant);
        SeedReceivables();

        var result = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None);

        Assert.True(result.Posted);
        Assert.Equal((205m, 0m, 205m), (result.TotalProvision, result.PreviousProvision, result.AdjustmentAmount));
        var posting = Assert.Single(_harness.Postings.Added);
        var dto = result.Posting!;
        Assert.Equal((posting.Id, ReceivablesAnalyticsHarness.Today, "EUR"), (dto.Id, dto.AsOf, dto.Currency));
        Assert.Equal((205m, 0m, 205m), (dto.TotalProvision, dto.PreviousProvision, dto.AdjustmentAmount));
        Assert.Equal(_harness.JournalEntryId, dto.JournalEntryId);
        Assert.Equal(_harness.JournalEntryId, posting.JournalEntryId);
        _harness.Journal.Verify(
            j => j.PostAsync(new ProvisionJournalRequest(posting.Id, ReceivablesAnalyticsHarness.Today, "EUR", 205m), It.IsAny<CancellationToken>()),
            Times.Once);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Post_StoresTheBreakdownOfTheLines()
    {
        _harness.SetRole(TenantRoles.Admin);
        SeedReceivables();

        var result = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None);

        var lines = result.Posting!.Breakdown!.Value;
        Assert.Equal(6, lines.GetArrayLength());
        var first = lines[0];
        Assert.Equal("current", first.GetProperty("key").GetString());
        Assert.Equal((0, "1000.00", "0.50", "5.00"), (first.GetProperty("from").GetInt32(), first.GetProperty("open_amount").GetString(), first.GetProperty("rate_percent").GetString(), first.GetProperty("provision").GetString()));
        Assert.True(first.GetProperty("is_default_rate").GetBoolean());
        var last = lines[5];
        Assert.Equal(("121_plus", "200.00"), (last.GetProperty("key").GetString(), last.GetProperty("provision").GetString()));
        Assert.Equal(JsonValueKind.Null, last.GetProperty("to").ValueKind);
    }

    [Fact]
    public async Task Post_AgainWithoutChanges_BooksNothingMore()
    {
        _harness.SetRole(TenantRoles.Admin);
        SeedReceivables();
        _ = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None);

        var second = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None);

        Assert.False(second.Posted);
        Assert.Equal((205m, 205m, 0m), (second.TotalProvision, second.PreviousProvision, second.AdjustmentAmount));
        Assert.Single(_harness.Postings.Added);
        _harness.Journal.Verify(j => j.PostAsync(It.IsAny<ProvisionJournalRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Post_WhenTheReceivablesShrink_ReleasesTheDifference()
    {
        _harness.SetRole(TenantRoles.Admin);
        var old = SeedReceivables();
        _ = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None);
        old.ApplyBalance(0m, ReceivableStatus.Paid, valueDate: null);

        var release = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None);

        Assert.True(release.Posted);
        Assert.Equal((5m, 205m, -200m), (release.TotalProvision, release.PreviousProvision, release.AdjustmentAmount));
        _harness.Journal.Verify(j => j.PostAsync(It.Is<ProvisionJournalRequest>(r => r.AdjustmentAmount == -200m), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Post_AsOfADay_AgesTheReceivablesOnThatDay()
    {
        _harness.SetRole(TenantRoles.Admin);
        _ = _harness.AddOpenItem(_acme, 1000m);
        var asOf = ReceivablesAnalyticsHarness.Today.AddDays(40);

        var result = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand { AsOf = new(asOf) }, CancellationToken.None);

        Assert.Equal((50m, asOf), (result.TotalProvision, result.Posting!.AsOf));
    }

    [Fact]
    public async Task Post_ForACurrency_CountsOnlyThePostingsOfThatCurrency()
    {
        _harness.SetRole(TenantRoles.Admin);
        _ = _harness.AddPosting(ReceivablesAnalyticsHarness.Today.AddDays(-1), 50m, 0m);
        _ = _harness.AddOpenItem(_acme, 100m, currency: "USD");

        var result = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand { Currency = new(" usd ") }, CancellationToken.None);

        Assert.Equal(("USD", 0m, 0.5m), (result.Posting!.Currency, result.PreviousProvision, result.AdjustmentAmount));
    }

    [Fact]
    public async Task Post_WithNullFields_UsesTodayAndTheDefaultCurrency()
    {
        _harness.SetRole(TenantRoles.Admin);
        _ = _harness.AddOpenItem(_acme, 100m);

        var result = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand { AsOf = new(null), Currency = new(null) }, CancellationToken.None);

        Assert.Equal((ReceivablesAnalyticsHarness.Today, "EUR"), (result.Posting!.AsOf, result.Posting.Currency));
    }

    [Fact]
    public async Task Post_WhenTheLedgerBooksNothing_LeavesTheEntryEmpty()
    {
        _harness.SetRole(TenantRoles.Admin);
        _harness.Journal
            .Setup(j => j.PostAsync(It.IsAny<ProvisionJournalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);
        _ = _harness.AddOpenItem(_acme, 100m);

        var result = await _harness.PostHandler().Handle(new PostBadDebtProvisionCommand(), CancellationToken.None);

        Assert.True(result.Posted);
        Assert.Null(result.Posting!.JournalEntryId);
    }

    private static string[] Pairs(IReadOnlyDictionary<string, string> map) =>
        [.. map.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => $"{p.Key}={p.Value}")];

    private static SaveProvisionRatesCommand Rates(params (string Key, decimal Rate)[] entries) =>
        new() { Rates = new(entries.ToDictionary(r => r.Key, r => r.Rate, StringComparer.Ordinal)) };

    private ReceivableOpenItem SeedReceivables()
    {
        var old = _harness.AddOpenItem(_acme, 400m, 200);
        _ = _harness.AddOpenItem(_acme, 1000m);
        return old;
    }
}
