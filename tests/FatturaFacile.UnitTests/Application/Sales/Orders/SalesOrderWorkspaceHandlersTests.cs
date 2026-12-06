// <copyright file="SalesOrderWorkspaceHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Orders;

public sealed class SalesOrderWorkspaceHandlersTests
{
    private readonly CreditManagementHarness _harness = new();
    private readonly Mock<IProductLookup> _products = new();

    [Fact]
    public async Task AtpCheck_ReportsEveryLineAsPromisableToday_WithTheLineWarehouseFirst()
    {
        var product = Guid.NewGuid();
        var lineWarehouse = Guid.NewGuid();
        var requestWarehouse = Guid.NewGuid();
        var query = new CheckSalesOrderAtpQuery(
            [new AtpCheckLineInput(product, 2.123456m, lineWarehouse, new DateOnly(2030, 1, 1)), new AtpCheckLineInput(null, null, null, null)],
            requestWarehouse);

        var results = await AtpHandler().Handle(query, CancellationToken.None);

        Assert.Equal(2, results.Count);
        Assert.Equal((product, lineWarehouse, 2.1235m, 2.1235m, 0m), (results[0].ProductId, results[0].WarehouseId, results[0].RequestedQuantity, results[0].AvailableNowQty, results[0].ShortageQty));
        Assert.Equal((AtpWireValues.AvailableOnTime, AtpWireValues.FullImmediate, false), (results[0].AtpStatus, results[0].FulfillmentSuggestion, results[0].StockRelevant));
        Assert.Equal(DateOnly.FromDateTime(_harness.Sales.Clock.Object.UtcNow), results[0].EarliestAtpDate);
        Assert.Null(results[0].CtpEstimatedDate);
        Assert.Equal((Guid.Empty, requestWarehouse, 0m), (results[1].ProductId, results[1].WarehouseId, results[1].RequestedQuantity));
    }

    [Fact]
    public async Task AtpCheck_WithoutLines_ReturnsNothing()
    {
        var results = await AtpHandler().Handle(new CheckSalesOrderAtpQuery(null, null), CancellationToken.None);

        Assert.Empty(results);
    }

    [Fact]
    public Task AtpCheck_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => AtpHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task AtpCheckValidator_AcceptsAValidRequest()
    {
        var warehouse = _harness.Sales.AddWarehouse();
        _ = _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var query = new CheckSalesOrderAtpQuery([new AtpCheckLineInput(Guid.NewGuid(), 1m, warehouse.Id, null)], warehouse.Id);

        var result = await AtpValidator().ValidateAsync(query);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task AtpCheckValidator_ReportsTheLinesRules()
    {
        _ = _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var query = new CheckSalesOrderAtpQuery(
            [
                new AtpCheckLineInput(null, null, null, null),
                new AtpCheckLineInput(Guid.NewGuid(), 0m, Guid.NewGuid(), null),
                new AtpCheckLineInput(Guid.NewGuid(), -1m, null, null),
            ],
            Guid.NewGuid());

        var result = await AtpValidator().ValidateAsync(query);

        Assert.Equal(
            ["lines.0.product_id", "lines.0.quantity", "lines.1.product_id", "lines.1.quantity", "lines.1.warehouse_id", "lines.2.product_id", "lines.2.quantity", "warehouse_id"],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.0.quantity field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.1.quantity field must be greater than 0.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AtpCheckValidator_ReportsTheNumberOfLines()
    {
        _ = _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var line = new AtpCheckLineInput(Guid.NewGuid(), 1m, null, null);

        var missing = await AtpValidator().ValidateAsync(new CheckSalesOrderAtpQuery(null, null));
        var empty = await AtpValidator().ValidateAsync(new CheckSalesOrderAtpQuery([], null));
        var tooMany = await AtpValidator().ValidateAsync(new CheckSalesOrderAtpQuery([.. Enumerable.Repeat(line, AtpWireValues.MaxLines + 1)], null));
        var atTheLimit = await AtpValidator().ValidateAsync(new CheckSalesOrderAtpQuery([.. Enumerable.Repeat(line, AtpWireValues.MaxLines)], null));

        Assert.Equal(["The lines field is required."], missing.Errors.Select(e => e.ErrorMessage));
        Assert.Equal(["The lines field must have at least 1 items."], empty.Errors.Select(e => e.ErrorMessage));
        Assert.Equal(["The lines field must not have more than 200 items."], tooMany.Errors.Select(e => e.ErrorMessage));
        Assert.True(atTheLimit.IsValid);
    }

    [Fact]
    public async Task ReevaluateAtp_ReturnsTheOrder()
    {
        var order = _harness.Sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        _ = _harness.Sales.AddItem(order, "Widget", quantity: 3m);

        var dto = await new ReevaluateSalesOrderAtpCommandHandler(_harness.Sales.Orders, _harness.Sales.Assembler).Handle(new ReevaluateSalesOrderAtpCommand(order.Id), CancellationToken.None);

        Assert.Equal((order.Id, SalesOrderStatus.Confirmed), (dto.Id, dto.Status));
        Assert.Single(dto.Items!);
    }

    [Fact]
    public async Task ReevaluateAtp_OfAnUnknownOrderIsNotFound_AndRequiresARequest()
    {
        var handler = new ReevaluateSalesOrderAtpCommandHandler(_harness.Sales.Orders, _harness.Sales.Assembler);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ReevaluateSalesOrderAtpCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task GenerateReplenishment_ReturnsTheOrderWithNothingCreated()
    {
        var order = _harness.Sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        _ = _harness.Sales.AddItem(order, "Widget", quantity: 3m);

        var dto = await new GenerateSalesOrderReplenishmentCommandHandler(_harness.Sales.Orders, _harness.Sales.Assembler).Handle(new GenerateSalesOrderReplenishmentCommand(order.Id), CancellationToken.None);

        Assert.Equal((order.Id, SalesOrderStatus.Confirmed), (dto.Id, dto.Status));
        Assert.Empty(_harness.Sales.Orders.Added);
    }

    [Fact]
    public async Task GenerateReplenishment_OfAnUnknownOrderIsNotFound_AndRequiresARequest()
    {
        var handler = new GenerateSalesOrderReplenishmentCommandHandler(_harness.Sales.Orders, _harness.Sales.Assembler);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GenerateSalesOrderReplenishmentCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task CreditRelease_ReleasesEveryCreditHoldAndConfirmsTheOrder()
    {
        _harness.GiveRole(CreditManagerGuard.SalesManagerRole);
        var order = _harness.Sales.AddOrder();
        var first = await _harness.Receivables.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over the limit", _harness.Receivables.UserId, CancellationToken.None);
        var second = await _harness.Receivables.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Overdue", _harness.Receivables.UserId, CancellationToken.None);

        var dto = await ReleaseHandler().Handle(new ReleaseSalesOrderCreditCommand(order.Id, "Paid in advance"), CancellationToken.None);

        Assert.Equal((SalesOrderStatus.Confirmed, CreditStatuses.OrderApproved), (dto.Status, dto.CreditStatus));
        Assert.All(new[] { first, second }, hold => Assert.Equal(("Paid in advance", _harness.Receivables.UserId, false), (hold.ReleaseNotes, hold.ReleasedBy, hold.IsActive)));
    }

    [Fact]
    public async Task CreditRelease_OfAnOrderThatIsNotOnHold_IsAValidationError()
    {
        _harness.GiveRole(TenantRoles.Owner);
        var order = _harness.Sales.AddOrder();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReleaseHandler().Handle(new ReleaseSalesOrderCreditCommand(order.Id, "Approved"), CancellationToken.None));

        Assert.Equal([("status", ReleaseSalesOrderCreditCommandHandler.NotCreditBlockedMessage)], error.Errors.Select(e => (e.Key, e.Value.Single())));
    }

    [Fact]
    public async Task CreditRelease_OfAnOrderOnHoldWithoutAnActiveCreditHold_IsAValidationError()
    {
        _harness.GiveRole(TenantRoles.Owner);
        var order = _harness.Sales.AddOrder();
        var hold = await _harness.Receivables.Holds.PlaceAsync(order, "manual", "Reviewing", userId: null, CancellationToken.None);
        var released = await _harness.Receivables.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over the limit", userId: null, CancellationToken.None);
        released.Release(DateTime.UtcNow, by: null, notes: null);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => ReleaseHandler().Handle(new ReleaseSalesOrderCreditCommand(order.Id, "Approved"), CancellationToken.None));

        Assert.True(hold.IsActive);
    }

    [Fact]
    public async Task CreditRelease_ByAUserThatIsNotACreditManager_IsForbiddenAndKeepsTheHold()
    {
        var order = _harness.Sales.AddOrder();
        var hold = await _harness.Receivables.Holds.PlaceAsync(order, CreditStatuses.HoldTypeCreditLimit, "Over the limit", userId: null, CancellationToken.None);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => ReleaseHandler().Handle(new ReleaseSalesOrderCreditCommand(order.Id, "Approved"), CancellationToken.None));

        Assert.True(hold.IsActive);
        Assert.Equal(SalesOrderStatus.OnHold, order.Status);
    }

    [Fact]
    public async Task CreditRelease_OfAnUnknownOrderIsNotFound_AndRequiresARequest()
    {
        _harness.GiveRole(TenantRoles.Owner);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => ReleaseHandler().Handle(new ReleaseSalesOrderCreditCommand(Guid.NewGuid(), "Approved"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ReleaseHandler().Handle(null!, CancellationToken.None));
    }

    [Theory]
    [InlineData(null, "The notes field is required.")]
    [InlineData("", "The notes field is required.")]
    [InlineData("abcd", "The notes field must be at least 5 characters.")]
    public void CreditReleaseValidator_RefusesMissingAndShortNotes(string? notes, string message)
    {
        var result = new ReleaseSalesOrderCreditCommandValidator().Validate(new ReleaseSalesOrderCreditCommand(Guid.NewGuid(), notes));

        Assert.Equal([("notes", message)], result.Errors.Select(e => (e.PropertyName, e.ErrorMessage)));
    }

    [Fact]
    public void CreditReleaseValidator_BoundsTheNotes()
    {
        var validator = new ReleaseSalesOrderCreditCommandValidator();

        var minimum = validator.Validate(new ReleaseSalesOrderCreditCommand(Guid.NewGuid(), new string('n', ReleaseSalesOrderCreditCommandValidator.NotesMinLength)));
        var maximum = validator.Validate(new ReleaseSalesOrderCreditCommand(Guid.NewGuid(), new string('n', ReleaseSalesOrderCreditCommandValidator.NotesMaxLength)));
        var tooLong = validator.Validate(new ReleaseSalesOrderCreditCommand(Guid.NewGuid(), new string('n', ReleaseSalesOrderCreditCommandValidator.NotesMaxLength + 1)));

        Assert.True(minimum.IsValid);
        Assert.True(maximum.IsValid);
        Assert.Equal(["The notes field must not be greater than 2000 characters."], tooLong.Errors.Select(e => e.ErrorMessage));
    }

    [Fact]
    public void ResidualModes_ListTheLaravelModes() =>
        Assert.Equal(["keep_open", "backorder", "cancel_residual"], ShipmentResidualModes.All);

    private CheckSalesOrderAtpQueryHandler AtpHandler() => new(_harness.Sales.Clock.Object);

    private CheckSalesOrderAtpQueryValidator AtpValidator() => new(_products.Object, _harness.Sales.Warehouses);

    private ReleaseSalesOrderCreditCommandHandler ReleaseHandler() => new(
        _harness.Receivables.Guard,
        _harness.Sales.Orders,
        _harness.Receivables.HoldRepository,
        _harness.Receivables.Holds,
        _harness.Receivables.CurrentUser.Object,
        _harness.Sales.Assembler);
}
