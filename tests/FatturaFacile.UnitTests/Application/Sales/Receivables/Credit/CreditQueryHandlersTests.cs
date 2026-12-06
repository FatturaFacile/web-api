// <copyright file="CreditQueryHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Credit;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Credit;

public sealed class CreditQueryHandlersTests
{
    private readonly CreditManagementHarness _harness = new();

    [Fact]
    public async Task CreditLookup_OfAnExistingCustomer_Completes()
    {
        var customer = _harness.AddCustomer();

        var error = await Record.ExceptionAsync(() => _harness.Customers.EnsureAsync(customer.Id, CancellationToken.None));

        Assert.Null(error);
    }

    [Fact]
    public async Task CreditLookup_OfAnUnknownCustomer_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Customers.EnsureAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Contains(nameof(Contact), error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public Task GetCustomerCredit_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task GetCustomerCredit_EvaluatesAndCreatesTheProfile()
    {
        var customer = _harness.AddCustomer();
        var order = _harness.Sales.AddOrder(status: SalesOrderStatus.Confirmed, contact: customer.Id);
        _ = _harness.Sales.AddItem(order, quantity: 3m, unitPrice: 100m, taxRate: 0m);

        var dto = await Handler().Handle(new GetCustomerCreditQuery(customer.Id), CancellationToken.None);

        var stored = Assert.Single(_harness.Receivables.ProfileRepository.Items);
        Assert.Equal((stored.Id, customer.Id, 300m, 300m), (dto.Id, dto.CustomerId, dto.PendingOrdersAmount, dto.TotalExposure));
    }

    [Fact]
    public Task GetCustomerCredit_OfAnUnknownCustomer_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetCustomerCreditQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public Task Status_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => StatusHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Status_ReportsTheLimitTheExposureAndTheUtilization()
    {
        var customer = _harness.AddCustomer();
        var limit = _harness.AddLimit(customer.Id, 1000m);
        _ = _harness.AddOpenItem(customer.Id, open: 300m, daysPastDue: 0);

        var dto = await StatusHandler().Handle(new GetReceivablesCreditStatusQuery(customer.Id), CancellationToken.None);

        Assert.Equal((customer.Id, _harness.Today, limit.Id), (dto.CustomerId, dto.AsOf, dto.Limit!.Id));
        Assert.Equal((300m, 300m), (dto.Exposure.OpenInvoices, dto.Exposure.TotalExposure));
        Assert.Equal(("30.00", "700.00", false, false), (dto.UtilizationPercent, dto.AvailableCredit, dto.IsCreditHold, dto.IsBlocked));
    }

    [Fact]
    public async Task Status_WithoutALimit_HasNoUtilization()
    {
        var customer = _harness.AddCustomer();

        var dto = await StatusHandler().Handle(new GetReceivablesCreditStatusQuery(customer.Id), CancellationToken.None);

        Assert.Null(dto.Limit);
        Assert.Null(dto.UtilizationPercent);
        Assert.Null(dto.AvailableCredit);
        Assert.Empty(dto.Overrides);
    }

    [Fact]
    public Task Status_OfAnUnknownCustomer_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => StatusHandler().Handle(new GetReceivablesCreditStatusQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public Task ListLimits_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => ListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task ListLimits_ReturnsTheHistoryLatestStartFirst()
    {
        var customer = _harness.AddCustomer();
        var other = _harness.AddCustomer("Other");
        var older = _harness.AddLimit(customer.Id, 100m, from: _harness.Today.AddDays(-200), to: _harness.Today.AddDays(-101));
        var newer = _harness.AddLimit(customer.Id, 200m, from: _harness.Today.AddDays(-100));
        _ = _harness.AddLimit(other.Id, 999m);

        var dtos = await ListHandler().Handle(new ListCustomerCreditLimitsQuery(customer.Id), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], dtos.Select(d => d.Id));
        Assert.Equal([200m, 100m], dtos.Select(d => d.GrantedLimit));
    }

    [Fact]
    public Task ListLimits_OfAnUnknownCustomer_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => ListHandler().Handle(new ListCustomerCreditLimitsQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public Task Risk_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => RiskHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Risk_AssessesTheCustomer()
    {
        var customer = _harness.AddCustomer();

        var dto = await RiskHandler().Handle(new GetCreditRiskQuery(customer.Id), CancellationToken.None);

        Assert.Equal((customer.Id, 0, "low"), (dto.CustomerId, dto.Score, dto.Rating));
    }

    [Fact]
    public Task Risk_OfAnUnknownCustomer_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => RiskHandler().Handle(new GetCreditRiskQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public Task Check_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CheckHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Check_WithoutALimit_IsOkWithTheDefaults()
    {
        var customer = _harness.AddCustomer();

        var dto = await CheckHandler().Handle(new CheckCreditQuery(customer.Id, Scope: null, Amount: null), CancellationToken.None);

        Assert.Equal(CreditOutcome.Ok.ToWire(), dto.Outcome);
        Assert.Empty(dto.Breaches);
    }

    [Fact]
    public async Task Check_AboveTheLimit_BlocksTheOrder()
    {
        var customer = _harness.AddCustomer();
        _ = _harness.AddLimit(customer.Id, 100m, reaction: CreditReactionPolicy.BlockOrder);
        _ = _harness.AddOpenItem(customer.Id, open: 90m, daysPastDue: 0);

        var within = await CheckHandler().Handle(new CheckCreditQuery(customer.Id, "order", "5"), CancellationToken.None);
        var above = await CheckHandler().Handle(new CheckCreditQuery(customer.Id, "order", "20.50"), CancellationToken.None);
        var defaultScope = await CheckHandler().Handle(new CheckCreditQuery(customer.Id, " ", "20.50"), CancellationToken.None);

        Assert.Equal(CreditOutcome.Ok.ToWire(), within.Outcome);
        Assert.Equal(CreditOutcome.Block.ToWire(), above.Outcome);
        Assert.Equal((110.5m, 100m), (above.Exposure, above.Limit));
        Assert.Equal(above.Outcome, defaultScope.Outcome);
    }

    [Fact]
    public async Task Check_ForADeliveryNote_UsesThatScope()
    {
        var customer = _harness.AddCustomer();
        _ = _harness.AddLimit(customer.Id, 100m, reaction: CreditReactionPolicy.BlockOrder);
        _ = _harness.AddOpenItem(customer.Id, open: 90m, daysPastDue: 0);

        var dto = await CheckHandler().Handle(new CheckCreditQuery(customer.Id, "delivery_note", "20"), CancellationToken.None);

        Assert.NotEqual(CreditOutcome.Block.ToWire(), dto.Outcome);
    }

    private GetCustomerCreditQueryHandler Handler() => new(_harness.Customers, _harness.Receivables.Evaluator);

    private GetReceivablesCreditStatusQueryHandler StatusHandler() => new(_harness.Customers, _harness.Receivables.StatusReader);

    private ListCustomerCreditLimitsQueryHandler ListHandler() => new(_harness.Customers, _harness.Receivables.Catalog);

    private GetCreditRiskQueryHandler RiskHandler() => new(_harness.Customers, _harness.Assessor);

    private CheckCreditQueryHandler CheckHandler() => new(_harness.Receivables.Enforcement);
}
