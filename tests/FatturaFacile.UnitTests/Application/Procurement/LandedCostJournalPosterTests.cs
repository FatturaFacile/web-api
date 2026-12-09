// <copyright file="LandedCostJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

/// <summary>
/// Tests the ledger entry of a posted landed cost.
/// </summary>
public sealed class LandedCostJournalPosterTests
{
    private static readonly DateOnly CostDate = new(2026, 5, 10);

    private readonly PostingHarness _harness = new();
    private readonly InMemoryRepository<ProcurementSetting> _settings = new();

    /// <summary>
    /// The cost raises the inventory against the landed cost clearing account of the settings.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_DebitsInventoryAndCreditsTheLandedCostClearingAccountOnTheCostDate()
    {
        var cost = Cost(120m);

        var entryId = await Poster().PostAsync(cost, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.LandedCostSource, cost.Id, CostDate, "LC-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.EntryNumber));
        Assert.Equal((120m, -120m), (_harness.NetDebit(_harness.Account("1200")), _harness.NetDebit(_harness.Account("2015"))));
    }

    /// <summary>
    /// A repeated posting answers the entry that exists.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_BooksACostOnlyOnce()
    {
        var cost = Cost(120m);

        var first = await Poster().PostAsync(cost, CancellationToken.None);
        var second = await Poster().PostAsync(cost, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    /// <summary>
    /// A cost without amount books nothing.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_BooksNothingForACostWithoutAmount() =>
        Assert.Null(await Poster().PostAsync(Cost(0m), CancellationToken.None));

    /// <summary>
    /// A date without a fiscal period refuses the posting.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_RefusesADateWithoutAFiscalPeriod() =>
        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(new LandedCost("LC-2", "freight", "by_value", 5m, "EUR", new DateOnly(2035, 1, 1)), CancellationToken.None));

    /// <summary>
    /// A missing argument is refused.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_RejectsANullCost() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, CancellationToken.None));

    private static LandedCost Cost(decimal amount) => new("LC-1", "freight", "by_value", amount, "EUR", CostDate);

    private LandedCostJournalPoster Poster() =>
        new(_harness.Poster, _harness.DefaultAccounts, new ProcurementSettingsService(_settings, _harness.Ledger.TenantProvider.Object));
}
