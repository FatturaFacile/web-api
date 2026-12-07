// <copyright file="LandedCostJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class LandedCostJournalPosterTests
{
    private static readonly DateOnly CostDate = new(2026, 5, 10);

    private readonly PostingHarness _harness = new();

    [Fact]
    public async Task PostAsync_DebitsTheGrIrClearingAndCreditsThePurchaseExpenseOnTheCostDate()
    {
        var expense = _harness.AddRole(PostingAccountRoles.PurchaseExpense, "6000", LedgerAccountTypes.Expense);
        var clearing = _harness.Ledger.AddAccount("2010");
        var cost = Cost(120m);

        var entryId = await Poster().PostAsync(cost, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.LandedCostSource, cost.Id, CostDate, "LC-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.DocumentNumber));
        Assert.Equal((120m, -120m), (_harness.NetDebit(clearing), _harness.NetDebit(expense)));
    }

    [Fact]
    public async Task PostAsync_BooksACostOnlyOnce()
    {
        _ = _harness.AddRole(PostingAccountRoles.PurchaseExpense, "6000", LedgerAccountTypes.Expense);
        _ = _harness.Ledger.AddAccount("2010");
        var cost = Cost(120m);

        var first = await Poster().PostAsync(cost, CancellationToken.None);
        var second = await Poster().PostAsync(cost, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksNothingForACostWithoutAmount() =>
        Assert.Null(await Poster().PostAsync(Cost(0m), CancellationToken.None));

    [Fact]
    public async Task PostAsync_RefusesWithoutThePurchaseExpenseRole()
    {
        _ = _harness.Ledger.AddAccount("2010");

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(Cost(120m), CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RefusesAClearingAccountThatIsNotInTheChart()
    {
        _ = _harness.AddRole(PostingAccountRoles.PurchaseExpense, "6000", LedgerAccountTypes.Expense);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(Cost(120m), CancellationToken.None));

        Assert.Contains("2010", Assert.Single(error.Errors["ledger"]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task PostAsync_RequiresAnActiveTenant()
    {
        _ = _harness.AddRole(PostingAccountRoles.PurchaseExpense, "6000", LedgerAccountTypes.Expense);
        var tenants = new Mock<ITenantProvider>();
        tenants.SetupGet(t => t.TenantId).Returns((Guid?)null);

        await Assert.ThrowsAsync<UnauthenticatedException>(() => Poster(tenants.Object).PostAsync(Cost(120m), CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RejectsANullCost() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, CancellationToken.None));

    private static LandedCost Cost(decimal amount) => new("LC-1", "freight", "by_value", amount, "EUR", CostDate);

    private LandedCostJournalPoster Poster(ITenantProvider? tenants = null)
    {
        var provider = tenants ?? _harness.Ledger.TenantProvider.Object;
        var context = new FulfilmentContext(new Mock<IDocumentSequence>().Object, provider, _harness.Ledger.Clock.Object, _harness.Ledger.CurrentUser.Object, new Mock<ITenantCalendar>().Object);
        return new LandedCostJournalPoster(
            _harness.Poster,
            _harness.Journals.PostingAccounts,
            new GrIrAccountMappingResolver(new InMemoryRepository<GrIrAccountMapping>(), _harness.Ledger.Tenants),
            _harness.Ledger.Accounts,
            context);
    }
}
