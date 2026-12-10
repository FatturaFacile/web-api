// <copyright file="BillingHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Billing;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The handlers and the presenter of the billing preview and the billing runs.
/// </summary>
public sealed class BillingHandlerTests
{
    private static readonly DateTime Now = new(2026, 3, 10, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 3, 10);

    private readonly Mock<IRepository<RecurringContract>> _contracts = new();
    private readonly Mock<IRepository<RecurringContractLine>> _lines = new();
    private readonly Mock<IRepository<Contact>> _contacts = new();
    private readonly Mock<IRepository<PaymentTerm>> _terms = new();
    private readonly Mock<IRepository<BillingRun>> _runs = new();
    private readonly Mock<IRepository<BillingRunItem>> _items = new();
    private readonly Mock<IRepository<Invoice>> _invoices = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly List<BillingRunItem> _stored = [];
    private readonly RecurringContract _contract = new(Guid.NewGuid(), "CTR-1", "Maintenance", "maintenance", new DateOnly(2026, 1, 1), "CHF");
    private readonly Contact _customer = new("customer", "CH");
    private readonly RecurringBillingService _service;
    private readonly BillingRunPresenter _presenter;

    public BillingHandlerTests()
    {
        _customer.SetLegalProfile(legalType: null, "Acme AG", firstName: null, lastName: null);
        _contract.SetStatus(RecurringContractStatuses.Active);
        _contract.SetBilling(BillingFrequencies.Monthly, customDays: null, BillingTimings.InAdvance, new DateOnly(2026, 3, 1));
        _ = _calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Now);
        _ = _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
        _ = _runs.Setup(r => r.AddAsync(It.IsAny<BillingRun>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _ = _items.Setup(r => r.AddAsync(It.IsAny<BillingRunItem>(), It.IsAny<CancellationToken>()))
            .Callback<BillingRunItem, CancellationToken>((item, _) => _stored.Add(item))
            .Returns(Task.CompletedTask);
        _ = _items.Setup(r => r.ListAsync(It.IsAny<Expression<Func<BillingRunItem, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => [.. _stored]);
        _ = _contracts.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContract, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_contract]);
        _ = _contacts.Setup(r => r.ListAsync(It.IsAny<Expression<Func<Contact, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_customer]);
        _ = _invoices.Setup(r => r.ListAsync(It.IsAny<Expression<Func<Invoice, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var line = new RecurringContractLine(_contract.Id, "Support", 2m, 100m);
        line.Configure(productId: null, sortOrder: 0, discountPercent: 0m, vatRateId: null, 7.7m, ProrationModes.None);
        _ = _lines.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContractLine, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([line]);
        _service = new RecurringBillingService(
            _contracts.Object,
            _lines.Object,
            _contacts.Object,
            _runs.Object,
            _items.Object,
            new ContractInvoiceFactory(_terms.Object, new InvoiceIssuer(null!, null!, null!, null!, null!, null!, null!)),
            _calendar.Object);
        _presenter = new BillingRunPresenter(_items.Object, _contracts.Object, _contacts.Object, _invoices.Object);
    }

    [Fact]
    public async Task Preview_DefaultsTheCutoffToToday()
    {
        var handler = new PreviewBillingQueryHandler(_service, _calendar.Object);

        var dto = await handler.Handle(new PreviewBillingQuery(CutoffDate: null), CancellationToken.None);

        Assert.Equal(Today, dto.CutoffDate);
        Assert.Equal(1, dto.TotalDue);
        Assert.Equal("215.4000", Assert.Single(dto.Items).Total);
    }

    [Fact]
    public async Task Preview_UsesTheCutoffOfTheRequest()
    {
        var handler = new PreviewBillingQueryHandler(_service, _calendar.Object);

        var dto = await handler.Handle(new PreviewBillingQuery("2026-03-31"), CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 3, 31), dto.CutoffDate);
    }

    [Fact]
    public async Task Run_SavesTheRunAndReturnsItsItems()
    {
        var empty = new Mock<IRepository<RecurringContractLine>>();
        _ = empty.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContractLine, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var service = new RecurringBillingService(_contracts.Object, empty.Object, _contacts.Object, _runs.Object, _items.Object, new ContractInvoiceFactory(_terms.Object, new InvoiceIssuer(null!, null!, null!, null!, null!, null!, null!)), _calendar.Object);
        var handler = new RunBillingCommandHandler(service, _presenter, _calendar.Object, _unitOfWork.Object);
        var command = new RunBillingCommand { ContractIds = new Optional<IReadOnlyList<string>?>([_contract.Id.ToString("D")]) };

        var dto = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(BillingRunTypes.Manual, dto.RunType);
        Assert.Equal(Today, dto.TargetDate);
        Assert.Equal(BillingRunStatuses.Failed, dto.Status);
        Assert.Equal("0.0000", dto.TotalAmount);
        var item = Assert.Single(dto.Items);
        Assert.Equal(BillingRunItemStatuses.Failed, item.Status);
        Assert.Equal("CTR-1", item.ContractNumber);
        Assert.Null(item.InvoiceNumber);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Run_WithACutoffOfTheRequest_UsesIt()
    {
        var handler = new RunBillingCommandHandler(_service, _presenter, _calendar.Object, _unitOfWork.Object);
        var command = new RunBillingCommand { CutoffDate = new Optional<DateOnly?>(new DateOnly(2026, 2, 1)), ContractIds = new Optional<IReadOnlyList<string>?>([Guid.NewGuid().ToString("D")]) };

        var dto = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 2, 1), dto.TargetDate);
        Assert.Equal(0, dto.ContractsProcessed);
        Assert.Empty(dto.Items);
    }

    [Fact]
    public async Task Get_ShowsTheRunWithItsContractCustomerAndInvoice()
    {
        var run = new BillingRun(BillingRunTypes.Scheduled, Today, Now);
        run.Finish(BillingRunStatuses.Completed, 1, 1, 215.4m, Now);
        var invoice = new Invoice(_customer.Id, "REC-1", InvoiceTypes.Standard, Today, "CHF");
        invoice.SetTotals(200m, 0m, 200m, 15.4m, 215.4m);
        var contract = new RecurringContract(_customer.Id, "CTR-1", "Maintenance", "maintenance", new DateOnly(2026, 1, 1), "CHF");
        var item = new BillingRunItem(run.Id, contract.Id, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "key", BillingRunItemStatuses.Success);
        item.LinkInvoice(invoice.Id);
        _stored.Add(item);
        _ = _runs.Setup(r => r.GetByIdAsync(run.Id, It.IsAny<CancellationToken>())).ReturnsAsync(run);
        _ = _contracts.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContract, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([contract]);
        _ = _invoices.Setup(r => r.ListAsync(It.IsAny<Expression<Func<Invoice, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([invoice]);
        var handler = new GetBillingRunQueryHandler(_runs.Object, _presenter);

        var dto = await handler.Handle(new GetBillingRunQuery(run.Id), CancellationToken.None);

        Assert.Equal(run.Id, dto.Id);
        Assert.Equal("215.4000", dto.TotalAmount);
        var shown = Assert.Single(dto.Items);
        Assert.Equal("CTR-1", shown.ContractNumber);
        Assert.Equal("Acme AG", shown.CustomerName);
        Assert.Equal("REC-1", shown.InvoiceNumber);
        Assert.Equal("215.4000", shown.InvoiceTotal);
        Assert.Equal(invoice.Id, shown.InvoiceId);
        Assert.Equal(new DateOnly(2026, 3, 31), shown.BillingPeriodEnd);
    }

    [Fact]
    public async Task Get_OfAnUnknownRun_IsNotFound()
    {
        var handler = new GetBillingRunQueryHandler(_runs.Object, _presenter);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetBillingRunQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(RecurringContractErrors.RunNotFound, error.Code);
    }

    [Fact]
    public async Task Presenter_WithNoRuns_ReturnsNone()
    {
        var views = await _presenter.PresentManyAsync([], CancellationToken.None);

        Assert.Empty(views);
    }

    [Fact]
    public async Task Presenter_KeepsAnItemWhoseContractIsGone()
    {
        var run = new BillingRun(BillingRunTypes.Scheduled, Today, Now);
        var orphan = new BillingRunItem(run.Id, Guid.NewGuid(), new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "gone", BillingRunItemStatuses.Skipped);
        orphan.Explain("Billing period already processed");
        _stored.Add(orphan);

        var dto = await _presenter.PresentAsync(run, CancellationToken.None);

        var item = Assert.Single(dto.Items);
        Assert.Null(item.ContractNumber);
        Assert.Null(item.CustomerName);
        Assert.Null(item.InvoiceNumber);
        Assert.Equal("Billing period already processed", item.ErrorMessage);
        Assert.Null(dto.FinishedAt);
    }

}
