// <copyright file="RecurringBillingServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.RecurringContracts.Billing;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The preview and the billing runs of the recurring contracts, up to the point where the invoice engine takes over (the engine
/// itself is covered by the HTTP tests).
/// </summary>
public sealed class RecurringBillingServiceTests
{
    private static readonly DateTime Now = new(2026, 3, 10, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 3, 10);

    private readonly Mock<IRepository<RecurringContract>> _contracts = new();
    private readonly Mock<IRepository<RecurringContractLine>> _lines = new();
    private readonly Mock<IRepository<Contact>> _contacts = new();
    private readonly Mock<IRepository<PaymentTerm>> _terms = new();
    private readonly Mock<IRepository<BillingRun>> _runs = new();
    private readonly Mock<IRepository<BillingRunItem>> _items = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly List<BillingRun> _addedRuns = [];
    private readonly List<BillingRunItem> _addedItems = [];
    private readonly RecurringContract _contract = new(Guid.NewGuid(), "CTR-1", "Maintenance", "maintenance", new DateOnly(2026, 1, 1), "CHF");
    private readonly RecurringBillingService _service;

    public RecurringBillingServiceTests()
    {
        _contract.SetStatus(RecurringContractStatuses.Active);
        _contract.SetBilling(BillingFrequencies.Monthly, customDays: null, BillingTimings.InAdvance, new DateOnly(2026, 3, 1));
        _ = _calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Now);
        _ = _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
        _ = _runs.Setup(r => r.AddAsync(It.IsAny<BillingRun>(), It.IsAny<CancellationToken>()))
            .Callback<BillingRun, CancellationToken>((run, _) => _addedRuns.Add(run))
            .Returns(Task.CompletedTask);
        _ = _items.Setup(r => r.AddAsync(It.IsAny<BillingRunItem>(), It.IsAny<CancellationToken>()))
            .Callback<BillingRunItem, CancellationToken>((item, _) => _addedItems.Add(item))
            .Returns(Task.CompletedTask);
        SetupContacts();
        SetupItems();
        SetupLines(Line(2m, 100m, 7.7m));
        _ = _contracts.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContract, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_contract]);
        _service = new RecurringBillingService(
            _contracts.Object,
            _lines.Object,
            _contacts.Object,
            _runs.Object,
            _items.Object,
            new ContractInvoiceFactory(_terms.Object, new InvoiceIssuer(null!, null!, null!, null!, null!, null!, null!)),
            _calendar.Object);
    }

    [Fact]
    public async Task Preview_ComputesTheCycleAmounts()
    {
        var preview = await _service.PreviewAsync(new DateOnly(2026, 3, 31), CancellationToken.None);

        var item = Assert.Single(preview);
        Assert.Equal(_contract.Id, item.ContractId);
        Assert.Equal("CTR-1", item.ContractNumber);
        Assert.Equal(RecurringBillingService.UnknownCustomer, item.CustomerName);
        Assert.Equal("CHF", item.Currency);
        Assert.Equal(new DateOnly(2026, 3, 1), item.PeriodStart);
        Assert.Equal(new DateOnly(2026, 3, 31), item.PeriodEnd);
        Assert.Equal(new DateOnly(2026, 3, 1), item.NextBillingDate);
        Assert.Equal("200.0000", item.Subtotal);
        Assert.Equal("15.4000", item.Tax);
        Assert.Equal("215.4000", item.Total);
        Assert.Equal($"contract:{_contract.Id:D}:2026-03-01:2026-03-31", item.IdempotencyKey);
        Assert.False(item.IsAlreadyBilled);
    }

    [Fact]
    public async Task Preview_FlagsACycleThatWasBilled()
    {
        SetupItems(Success());

        var preview = await _service.PreviewAsync(new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.True(Assert.Single(preview).IsAlreadyBilled);
    }

    [Fact]
    public async Task Preview_OfNothingDue_IsEmpty()
    {
        _ = _contracts.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContract, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var preview = await _service.PreviewAsync(new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Empty(preview);
    }

    [Fact]
    public async Task Run_ReportsAContractWithoutLinesAsFailed_AndLeavesItAlone()
    {
        SetupLines();

        var run = await _service.RunAsync(new DateOnly(2026, 3, 31), BillingRunTypes.Manual, contractIds: null, CancellationToken.None);

        Assert.Same(run, Assert.Single(_addedRuns));
        Assert.Equal(BillingRunStatuses.Failed, run.Status);
        Assert.Equal(1, run.ContractsProcessed);
        Assert.Equal(0, run.InvoicesGenerated);
        Assert.Equal(0m, run.TotalAmount);
        Assert.Equal(Now, run.FinishedAt);
        var item = Assert.Single(_addedItems);
        Assert.Equal(BillingRunItemStatuses.Failed, item.Status);
        Assert.StartsWith($"contract:{_contract.Id:D}:2026-03-01:2026-03-31:failed:", item.IdempotencyKey, StringComparison.Ordinal);
        Assert.Equal("Contract CTR-1 has no lines to bill.", item.ErrorMessage);
        Assert.Null(item.InvoiceId);
        Assert.Equal(new DateOnly(2026, 3, 1), _contract.NextBillingDate);
        _contracts.Verify(r => r.Update(It.IsAny<RecurringContract>()), Times.Never);
    }

    [Fact]
    public async Task Run_SkipsACycleThatWasBilled_AndAdvancesTheContract()
    {
        var invoice = Guid.NewGuid();
        var earlier = Success(invoice);
        SetupItems(earlier);

        var run = await _service.RunAsync(new DateOnly(2026, 3, 31), BillingRunTypes.Scheduled, contractIds: null, CancellationToken.None);

        Assert.Equal(BillingRunStatuses.Completed, run.Status);
        Assert.Equal(BillingRunTypes.Scheduled, run.RunType);
        Assert.Equal(new DateOnly(2026, 3, 31), run.TargetDate);
        Assert.Equal(1, run.ContractsProcessed);
        Assert.Equal(0, run.InvoicesGenerated);
        var item = Assert.Single(_addedItems);
        Assert.Equal(BillingRunItemStatuses.Skipped, item.Status);
        Assert.Contains(":skipped:", item.IdempotencyKey, StringComparison.Ordinal);
        Assert.Equal(invoice, item.InvoiceId);
        Assert.Equal($"Billing period already processed in run {earlier.RunId:D}", item.ErrorMessage);
        Assert.Equal(new DateOnly(2026, 4, 1), _contract.NextBillingDate);
        Assert.Equal(new DateOnly(2026, 3, 31), _contract.LastBilledDate);
        _contracts.Verify(r => r.Update(_contract), Times.Once);
    }

    [Fact]
    public async Task Run_OnlyBillsTheContractsListed()
    {
        SetupItems(Success());

        var run = await _service.RunAsync(new DateOnly(2026, 3, 31), BillingRunTypes.Manual, [Guid.NewGuid()], CancellationToken.None);

        Assert.Equal(0, run.ContractsProcessed);
        Assert.Equal(BillingRunStatuses.Completed, run.Status);
        Assert.Empty(_addedItems);
    }

    [Fact]
    public async Task Run_PastTheEndOfAContract_ExpiresIt()
    {
        _contract.SetTerm(new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 15));
        SetupItems(Success());

        _ = await _service.RunAsync(new DateOnly(2026, 3, 31), BillingRunTypes.Manual, contractIds: null, CancellationToken.None);

        Assert.Equal(RecurringContractStatuses.Expired, _contract.Status);
        Assert.Equal(new DateOnly(2026, 4, 1), _contract.NextBillingDate);
        Assert.Equal(new DateOnly(2026, 3, 31), _contract.LastBilledDate);
    }

    [Fact]
    public async Task Run_PastTheEndOfAnAutoRenewingContract_ExtendsIt()
    {
        _contract.SetTerm(new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 15));
        _contract.SetRenewal(autoRenew: true, months: 12, noticeDays: 30);
        SetupItems(Success());

        _ = await _service.RunAsync(new DateOnly(2026, 3, 31), BillingRunTypes.Manual, contractIds: null, CancellationToken.None);

        Assert.Equal(RecurringContractStatuses.Active, _contract.Status);
        Assert.Equal(new DateOnly(2027, 3, 15), _contract.EndDate);
        Assert.Equal(new DateOnly(2026, 4, 1), _contract.NextBillingDate);
    }

    [Fact]
    public async Task Run_BeforeTheEndOfAContract_KeepsItActive()
    {
        _contract.SetTerm(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        SetupItems(Success());

        _ = await _service.RunAsync(new DateOnly(2026, 3, 31), BillingRunTypes.Manual, contractIds: null, CancellationToken.None);

        Assert.Equal(RecurringContractStatuses.Active, _contract.Status);
        Assert.Equal(new DateOnly(2026, 12, 31), _contract.EndDate);
    }

    [Fact]
    public async Task BillNow_RefusesACycleThatWasBilled()
    {
        _ = _items.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<BillingRunItem, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _service.BillNowAsync(_contract, CancellationToken.None));

        Assert.Equal("This billing period has already been billed.", Assert.Single(error.Errors[RecurringBillingService.ContractField]));
        Assert.Empty(_addedRuns);
    }

    [Fact]
    public async Task BillNow_RefusesAContractWithoutLines()
    {
        SetupLines();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _service.BillNowAsync(_contract, CancellationToken.None));

        Assert.Equal("Contract CTR-1 has no lines to bill.", Assert.Single(error.Errors[RecurringBillingService.ContractField]));
    }

    private static RecurringContractLine Line(RecurringContract contract, decimal quantity, decimal price, decimal tax)
    {
        var line = new RecurringContractLine(contract.Id, "Support", quantity, price);
        line.Configure(productId: null, sortOrder: 0, discountPercent: 0m, vatRateId: null, tax, ProrationModes.None);
        return line;
    }

    private RecurringContractLine Line(decimal quantity, decimal price, decimal tax) => Line(_contract, quantity, price, tax);

    private BillingRunItem Success(Guid? invoiceId = null)
    {
        var key = BillingPeriods.IdempotencyKey(_contract.Id, new BillingPeriod(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), new DateOnly(2026, 4, 1)));
        var item = new BillingRunItem(Guid.NewGuid(), _contract.Id, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), key, BillingRunItemStatuses.Success);
        item.LinkInvoice(invoiceId);
        return item;
    }

    private void SetupContacts() =>
        _ = _contacts.Setup(r => r.ListAsync(It.IsAny<Expression<Func<Contact, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

    private void SetupItems(params BillingRunItem[] existing) =>
        _ = _items.Setup(r => r.ListAsync(It.IsAny<Expression<Func<BillingRunItem, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

    private void SetupLines(params RecurringContractLine[] lines) =>
        _ = _lines.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContractLine, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(lines);
}
