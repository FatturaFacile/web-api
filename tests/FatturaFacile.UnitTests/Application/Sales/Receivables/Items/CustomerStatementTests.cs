// <copyright file="CustomerStatementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Items;

public sealed class CustomerStatementTests
{
    private static readonly DateOnly Today = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private ReceivablesHarness Harness => _scenario.Harness;

    [Fact]
    public async Task Build_OnTheGivenPeriod_CarriesTheOpeningBalanceAndTheMovementsOfThePeriod()
    {
        SeedLedger();

        var statement = await Builder().BuildAsync(_scenario.Customer, Today.AddDays(-20), Today, currency: null, CancellationToken.None);

        Assert.Equal(("EUR", Today, Today.AddDays(-20), Today), (statement.Currency, statement.AsOf, statement.Period.From, statement.Period.To));
        Assert.Equal((230m, 200m), (statement.OpeningBalance, statement.ClosingBalance));
        var movement = Assert.Single(statement.Movements);
        Assert.Equal(30m, movement.Credit);
        Assert.Equal(("Acme SA", "Customer SA"), (statement.Tenant.Name, statement.Customer.Name));
    }

    [Fact]
    public async Task Build_ListsTheOpenItemsOfTheCurrencyAndTheirOverdueTotals()
    {
        SeedLedger();

        var statement = await Builder().BuildAsync(_scenario.Customer, from: null, to: null, currency: null, CancellationToken.None);

        Assert.Equal(["INV-1", "INV-2"], statement.OpenItems.Select(i => i.DocumentNumber));
        Assert.Equal((120m, 70m), (statement.TotalOpen, statement.TotalOverdue));
        var overdue = statement.OpenItems[0];
        Assert.Equal((70m, 30, true), (overdue.OpenAmount, overdue.DaysPastDue, overdue.IsOverdue));
        Assert.False(statement.OpenItems[1].IsOverdue);
    }

    [Fact]
    public async Task Build_WithoutAPeriod_CoversTheLastThreeMonths()
    {
        SeedLedger();

        var statement = await Builder().BuildAsync(_scenario.Customer, from: null, to: null, currency: null, CancellationToken.None);

        Assert.Equal((Today.AddMonths(-CustomerStatementBuilder.DefaultMonths), Today), (statement.Period.From, statement.Period.To));
        Assert.Equal((0m, 200m, 4), (statement.OpeningBalance, statement.ClosingBalance, statement.Movements.Count));
    }

    [Fact]
    public async Task Build_WithoutMovementsInThePeriod_ClosesOnTheOpeningBalance()
    {
        SeedLedger();

        var before = await Builder().BuildAsync(_scenario.Customer, Today.AddDays(-200), Today.AddDays(-100), currency: null, CancellationToken.None);
        var after = await Builder().BuildAsync(_scenario.Customer, Today.AddDays(1), Today.AddDays(5), currency: null, CancellationToken.None);

        Assert.Equal((0m, 0m, 0), (before.OpeningBalance, before.ClosingBalance, before.Movements.Count));
        Assert.Equal((200m, 200m, 0), (after.OpeningBalance, after.ClosingBalance, after.Movements.Count));
    }

    [Fact]
    public async Task Build_ForAnotherCurrency_OnlyCarriesThatCurrency()
    {
        SeedLedger();

        var statement = await Builder().BuildAsync(_scenario.Customer, from: null, to: null, currency: "CHF", CancellationToken.None);

        Assert.Equal("CHF", statement.Currency);
        var open = Assert.Single(statement.OpenItems);
        Assert.Equal(30m, open.OpenAmount);
        Assert.Equal(30m, statement.TotalOpen);
        Assert.Equal(30m, Assert.Single(statement.Movements).Debit);
    }

    [Fact]
    public async Task Build_ForACustomerWithoutItems_IsEmpty()
    {
        var statement = await Builder().BuildAsync(_scenario.Customer, from: null, to: null, currency: null, CancellationToken.None);

        Assert.Empty(statement.OpenItems);
        Assert.Empty(statement.Movements);
        Assert.Equal((0m, 0m, 0m), (statement.TotalOpen, statement.TotalOverdue, statement.ClosingBalance));
    }

    [Fact]
    public async Task Build_ReportsTheCreditLimitWhenThereIsOne()
    {
        _ = _scenario.AddLimit(1000m);
        _ = _scenario.AddItem(100m);

        var withLimit = await Builder().BuildAsync(_scenario.Customer, from: null, to: null, currency: null, CancellationToken.None);

        Assert.NotNull(withLimit.Credit.GrantedLimit);
        Assert.NotNull(withLimit.Credit.AvailableCredit);
    }

    [Fact]
    public async Task Build_WithoutACreditLimit_LeavesTheLimitEmpty()
    {
        _ = _scenario.AddItem(100m);

        var statement = await Builder().BuildAsync(_scenario.Customer, from: null, to: null, currency: null, CancellationToken.None);

        Assert.Null(statement.Credit.GrantedLimit);
    }

    [Fact]
    public async Task Build_ForAnUnknownCustomer_IsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Builder().BuildAsync(Guid.NewGuid(), from: null, to: null, currency: null, CancellationToken.None));

    [Fact]
    public async Task Parties_WithoutATenantInTheScope_LeaveTheTenantEmpty()
    {
        var provider = new Mock<ITenantProvider>();
        provider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        var party = await new StatementParties(Harness.Contacts, Harness.TenantRepository, provider.Object).LoadAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal((null, string.Empty), (party.Tenant.Id, party.Tenant.Name));
        Assert.Equal(_scenario.Customer, party.Customer.Id);
    }

    [Fact]
    public async Task Parties_WithAnUnknownTenant_LeaveTheTenantNameEmpty()
    {
        var provider = new Mock<ITenantProvider>();
        var tenantId = Guid.NewGuid();
        provider.SetupGet(p => p.TenantId).Returns(tenantId);

        var party = await new StatementParties(Harness.Contacts, Harness.TenantRepository, provider.Object).LoadAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal((null, string.Empty), (party.Tenant.Id, party.Tenant.Name));
    }

    [Fact]
    public async Task Get_BuildsTheStatementOfTheFilterPeriodAndCurrency()
    {
        SeedLedger();
        var handler = new GetCustomerStatementQueryHandler(Builder());
        var filter = new ReceivablesFilter(_scenario.Customer) { From = Today.AddDays(-20).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), To = Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), Currency = " CHF " };

        var statement = await handler.Handle(new GetCustomerStatementQuery(_scenario.Customer, filter), CancellationToken.None);

        Assert.Equal(("CHF", Today.AddDays(-20)), (statement.Currency, statement.Period.From));
    }

    [Fact]
    public async Task Get_IgnoresBlankOrUnparsableFilterValues()
    {
        SeedLedger();
        var handler = new GetCustomerStatementQueryHandler(Builder());
        var filter = new ReceivablesFilter(_scenario.Customer) { From = "bad", To = "  ", Currency = "  " };

        var statement = await handler.Handle(new GetCustomerStatementQuery(_scenario.Customer, filter), CancellationToken.None);

        Assert.Equal(("EUR", Today), (statement.Currency, statement.Period.To));
    }

    [Fact]
    public Task Get_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new GetCustomerStatementQueryHandler(Builder()).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Validator_RejectsAnUnknownCustomerAndAcceptsAKnownOne()
    {
        var validator = new GetCustomerStatementQueryValidator(Harness.Contacts);

        var unknown = await validator.ValidateAsync(new GetCustomerStatementQuery(Guid.NewGuid(), new ReceivablesFilter(Guid.NewGuid())));
        var known = await validator.ValidateAsync(new GetCustomerStatementQuery(_scenario.Customer, new ReceivablesFilter(_scenario.Customer)));

        Assert.Contains(unknown.Errors, e => string.Equals(e.PropertyName, "customer_id", StringComparison.Ordinal));
        Assert.True(known.IsValid);
    }

    private CustomerStatementBuilder Builder() => new(
        new StatementParties(Harness.Contacts, Harness.TenantRepository, Harness.TenantProvider.Object),
        _scenario.Sales.Calendar.Object,
        Harness.Settings,
        new ReceivablesSync(Harness.Synchronizer, _scenario.Sales.UnitOfWork.Object),
        new ReceivableLedgerReader(Harness.Items, Harness.Settlements),
        new ReceivableAgingReader(Harness.Synchronizer, Harness.Items, Harness.Contacts, Harness.Settings),
        Harness.StatusReader);

    private void SeedLedger()
    {
        var overdue = _scenario.AddItem(100m, Today.AddDays(-30), 1);
        _ = _scenario.AddSettlement(overdue, "payment", ReceivableSettlement.OriginManual, 30m);
        overdue.ApplyBalance(70m, ReceivableStatus.PartiallyPaid, null);
        _ = _scenario.AddItem(50m, Today.AddDays(10), 2);

        var paid = _scenario.AddItem(80m, Today.AddDays(-5), 3);
        paid.ApplyBalance(0m, ReceivableStatus.Paid, null);

        var swiss = new ReceivableOpenItem(_scenario.Customer, null, 4);
        swiss.AssignTenant(_scenario.Sales.TenantId);
        swiss.Describe(_scenario.Customer, ReceivableOpenItem.DocumentInvoice, "INV-CHF", "CHF", 30m, Today.AddDays(-40), Today.AddDays(10));
        swiss.StampCreated(SalesFixtures.Now, by: null);
        Harness.Items.Items.Add(swiss);
    }
}
