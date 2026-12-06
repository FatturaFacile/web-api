// <copyright file="CallOffBlanketAgreementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class CallOffBlanketAgreementCommandHandlerTests
{
    private readonly BlanketAgreementHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.CallOffHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task CallOff_AMissingAgreement_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.CallOffHandler().Handle(CallOff(Guid.NewGuid(), new CallOffLineInput(Guid.NewGuid(), 1m, null)), CancellationToken.None));

    [Fact]
    public async Task CallOff_WithinTheBalance_CreatesTheCallOffOrderAndConsumesTheBalance()
    {
        var contact = _harness.Sales.AddContact("Acme");
        var agreement = _harness.AddAgreement(status: "active", contact: contact.Id);
        var widget = _harness.AddLine(agreement, "Widget", 1, 100m, 10m);
        var gadget = _harness.AddLine(agreement, "Gadget", 2, 50m, 20m, 50m);
        var warehouse = Guid.NewGuid();
        var command = CallOff(agreement.Id, Release(widget, 40m), Release(gadget, 5m)) with
        {
            WarehouseId = Set<Guid?>(warehouse),
            RequestedDeliveryDate = Set<DateOnly?>(new DateOnly(2026, 7, 1)),
            Notes = Set<string?>("Urgent"),
        };

        var dto = await _harness.CallOffHandler().Handle(command, CancellationToken.None);

        var order = Assert.Single(_harness.Sales.Orders.Added);
        Assert.True(order.IsCallOff);
        Assert.Equal((order.Id, "call_off", agreement.Id, contact.Id), (dto.Id, dto.OrderType, dto.BlanketAgreementId, dto.ContactId));
        Assert.Equal((warehouse, new DateOnly(2026, 7, 1), "Urgent"), (dto.WarehouseId, dto.RequestedDeliveryDate, dto.Notes));
        Assert.Equal(("draft", "EUR", "30 days", SalesFixtures.Today.AddDays(30)), (dto.Status, dto.Currency, dto.PaymentTerms, dto.DueDate));
        Assert.Equal(450m, dto.TotalNet);
        Assert.Equal(2, dto.Items!.Count);
        Assert.Equal([widget.Id, gadget.Id], dto.Items.Select(i => i.BlanketAgreementLineId));
        var items = _harness.Sales.Items.Added;
        Assert.Equal([widget.Id, gadget.Id], items.Select(i => i.BlanketAgreementLineId));
        Assert.Equal([40m, 5m], items.Select(i => i.Quantity));
        Assert.Equal([10m, 20m], items.Select(i => i.UnitPrice));
        Assert.Equal((40m, 400m, 5m, 50m), (widget.CalledOffQuantity, widget.CalledOffAmount, gadget.CalledOffQuantity, gadget.CalledOffAmount));
        Assert.Equal((450m, "active"), (agreement.TotalCalledOffAmount, agreement.Status));
        _harness.Sales.Events.Verify(
            e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "call_off_created", It.Is<IReadOnlyDictionary<string, object?>?>(p => p != null && Equals(p["released_amount"], 450m) && Equals(p["blanket_agreement_id"], agreement.Id)), It.IsAny<CancellationToken>()),
            Times.Once);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CallOff_WithoutPaymentTermsWarehouseOrNotes_LeavesThemEmpty()
    {
        var agreement = _harness.AddAgreement(status: "active");
        agreement.SetTerms("EUR", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, null, null, null);
        var line = _harness.AddLine(agreement);

        var dto = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 1m)), CancellationToken.None);

        Assert.Equal((null, null, null, null), (dto.PaymentTerms, dto.WarehouseId, dto.RequestedDeliveryDate, dto.Notes));
    }

    [Fact]
    public async Task CallOff_ExceedingTheBalance_IsRefusedOnTheLineQuantity()
    {
        var agreement = _harness.AddAgreement(status: "active");
        var line = _harness.AddLine(agreement, target: 100m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 100.0001m)), CancellationToken.None));

        Assert.Contains("lines.0.quantity", error.Errors.Keys);
        Assert.Equal(0m, line.CalledOffQuantity);
        Assert.Equal(0m, agreement.TotalCalledOffAmount);
        Assert.Empty(_harness.Sales.Orders.Added);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CallOff_UpToTheToleranceIsAllowed()
    {
        var agreement = _harness.AddAgreement(status: "active", tolerance: 10m);
        var line = _harness.AddLine(agreement, target: 100m);

        var dto = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 110m)), CancellationToken.None);

        Assert.Equal(110m, line.CalledOffQuantity);
        Assert.Equal("call_off", dto.OrderType);
        Assert.Equal("exhausted", agreement.Status);
    }

    [Fact]
    public async Task CallOff_BeyondTheTolerance_IsRefused()
    {
        var agreement = _harness.AddAgreement(status: "active", tolerance: 10m);
        var line = _harness.AddLine(agreement, target: 100m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 110.0001m)), CancellationToken.None));

        Assert.Contains("lines.0.quantity", error.Errors.Keys);
    }

    [Fact]
    public async Task CallOff_CountsThePreviousCallOffsOfTheLine()
    {
        var agreement = _harness.AddAgreement(status: "active");
        var line = _harness.AddLine(agreement, target: 100m, calledOff: 90m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 10.5m)), CancellationToken.None));
        var dto = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 10m)), CancellationToken.None);

        Assert.Contains("lines.0.quantity", error.Errors.Keys);
        Assert.Equal(100m, line.CalledOffQuantity);
        _ = Assert.Single(dto.Items!);
    }

    [Fact]
    public async Task CallOff_ReleasingTheSameLineTwice_CountsBothReleases()
    {
        var agreement = _harness.AddAgreement(status: "active");
        var line = _harness.AddLine(agreement, target: 100m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 60m), Release(line, 60m)), CancellationToken.None));

        Assert.Contains("lines.1.quantity", error.Errors.Keys);
        Assert.DoesNotContain("lines.0.quantity", error.Errors.Keys);
    }

    [Fact]
    public async Task CallOff_ValueBased_ConvertsAnAmountIntoAQuantityAtTheNetPrice()
    {
        var agreement = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, "active", committed: 1000m);
        var plain = _harness.AddLine(agreement, "Plain", 1, 100m, 10m);
        var discounted = _harness.AddLine(agreement, "Discounted", 2, 100m, 20m, 50m);

        var dto = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(plain, amount: 500m), Release(discounted, amount: 250m)), CancellationToken.None);

        Assert.Equal((50m, 500m, 25m, 250m), (plain.CalledOffQuantity, plain.CalledOffAmount, discounted.CalledOffQuantity, discounted.CalledOffAmount));
        Assert.Equal([50m, 25m], _harness.Sales.Items.Added.Select(i => i.Quantity));
        Assert.Equal(750m, agreement.TotalCalledOffAmount);
        Assert.Equal("active", agreement.Status);
        Assert.Equal("call_off", dto.OrderType);
    }

    [Fact]
    public async Task CallOff_ValueBased_AQuantityWinsOverAnAmount()
    {
        var agreement = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, "active", committed: 1000m);
        var line = _harness.AddLine(agreement, price: 10m);

        _ = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 10m, 9999m)), CancellationToken.None);

        Assert.Equal((10m, 100m), (line.CalledOffQuantity, agreement.TotalCalledOffAmount));
    }

    [Fact]
    public async Task CallOff_ValueBased_ExceedingTheCommitment_IsRefusedOnTheLines()
    {
        var agreement = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, "active", committed: 1000m);
        agreement.AddCalledOff(800m);
        var line = _harness.AddLine(agreement, price: 10m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, amount: 300m)), CancellationToken.None));

        Assert.Contains("lines", error.Errors.Keys);
        Assert.Empty(_harness.Sales.Orders.Added);
    }

    [Fact]
    public async Task CallOff_ValueBased_UpToTheTolerance_IsAllowedAndExhaustsTheAgreement()
    {
        var agreement = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, "active", tolerance: 10m, committed: 1000m);
        agreement.AddCalledOff(800m);
        var line = _harness.AddLine(agreement, price: 10m);

        _ = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, amount: 300m)), CancellationToken.None);

        Assert.Equal(1100m, agreement.TotalCalledOffAmount);
        Assert.Equal("exhausted", agreement.Status);
    }

    [Fact]
    public async Task CallOff_ValueBased_ReachingTheCommitment_ExhaustsTheAgreement()
    {
        var agreement = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, "active", committed: 500m);
        var line = _harness.AddLine(agreement, price: 10m);

        _ = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, amount: 500m)), CancellationToken.None);

        Assert.Equal("exhausted", agreement.Status);
    }

    [Fact]
    public async Task CallOff_QuantityBased_CallingOffEveryLineExhaustsTheAgreement()
    {
        var agreement = _harness.AddAgreement(status: "active");
        var first = _harness.AddLine(agreement, "First", 1, 10m);
        var second = _harness.AddLine(agreement, "Second", 2, 5m);

        _ = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(first, 10m)), CancellationToken.None);
        Assert.Equal("active", agreement.Status);

        _ = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(second, 5m)), CancellationToken.None);
        Assert.Equal("exhausted", agreement.Status);
        Assert.Equal(2, _harness.Sales.Orders.Added.Count);
    }

    [Fact]
    public async Task CallOff_AFreePricedLine_NeedsAQuantity()
    {
        var agreement = _harness.AddAgreement(status: "active");
        var free = _harness.AddLine(agreement, price: 0m);

        var byAmount = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(free, amount: 50m)), CancellationToken.None));
        _ = await _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(free, 5m)), CancellationToken.None);

        Assert.Contains("lines.0.quantity", byAmount.Errors.Keys);
        Assert.Equal((5m, 0m), (free.CalledOffQuantity, free.CalledOffAmount));
    }

    [Fact]
    public async Task CallOff_ANonPositiveRelease_IsRefusedOnTheQuantity()
    {
        var agreement = _harness.AddAgreement(status: "active");
        var line = _harness.AddLine(agreement);

        var zero = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 0m)), CancellationToken.None));
        var empty = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line)), CancellationToken.None));
        var tiny = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 0.00001m)), CancellationToken.None));

        Assert.Contains("lines.0.quantity", zero.Errors.Keys);
        Assert.Contains("lines.0.quantity", empty.Errors.Keys);
        Assert.Contains("lines.0.quantity", tiny.Errors.Keys);
    }

    [Fact]
    public async Task CallOff_AnUnknownLine_IsRefusedOnTheLineIdentifier()
    {
        var agreement = _harness.AddAgreement(status: "active");
        _ = _harness.AddLine(agreement);
        var other = _harness.AddAgreement(status: "active", number: "BA-2026-0002");
        var foreign = _harness.AddLine(other);

        var unknown = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, new CallOffLineInput(Guid.NewGuid(), 1m, null)), CancellationToken.None));
        var fromAnotherAgreement = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(foreign, 1m)), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, new CallOffLineInput(null, 1m, null)), CancellationToken.None));

        Assert.Contains("lines.0.blanket_agreement_line_id", unknown.Errors.Keys);
        Assert.Contains("lines.0.blanket_agreement_line_id", fromAnotherAgreement.Errors.Keys);
        Assert.Contains("lines.0.blanket_agreement_line_id", missing.Errors.Keys);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("suspended")]
    [InlineData("exhausted")]
    [InlineData("expired")]
    [InlineData("closed")]
    public async Task CallOff_ANonActiveAgreement_IsRefusedOnTheStatus(string status)
    {
        var agreement = _harness.AddAgreement(status: status);
        var line = _harness.AddLine(agreement);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 1m)), CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
        Assert.Equal(0m, line.CalledOffQuantity);
        Assert.Empty(_harness.Sales.Orders.Added);
    }

    [Fact]
    public async Task CallOff_BeforeTheValidity_IsRefusedOnTheStatus()
    {
        var agreement = _harness.AddAgreement(status: "active", validFrom: SalesFixtures.Today.AddDays(1), validTo: SalesFixtures.Today.AddDays(100));
        var line = _harness.AddLine(agreement);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 1m)), CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
    }

    [Fact]
    public async Task CallOff_AfterTheValidity_IsRefusedOnTheStatus()
    {
        var agreement = _harness.AddAgreement(status: "active", validFrom: SalesFixtures.Today.AddDays(-100), validTo: SalesFixtures.Today.AddDays(-1));
        var line = _harness.AddLine(agreement);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.CallOffHandler().Handle(CallOff(agreement.Id, Release(line, 1m)), CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
    }

    [Fact]
    public async Task CallOff_OnTheFirstAndTheLastDayOfTheValidity_IsAllowed()
    {
        var first = _harness.AddAgreement(status: "active", validFrom: SalesFixtures.Today, validTo: SalesFixtures.Today.AddDays(10));
        var last = _harness.AddAgreement(status: "active", validFrom: SalesFixtures.Today.AddDays(-10), validTo: SalesFixtures.Today, number: "BA-2026-0002");
        var firstLine = _harness.AddLine(first);
        var lastLine = _harness.AddLine(last);

        var onFirst = await _harness.CallOffHandler().Handle(CallOff(first.Id, Release(firstLine, 1m)), CancellationToken.None);
        var onLast = await _harness.CallOffHandler().Handle(CallOff(last.Id, Release(lastLine, 1m)), CancellationToken.None);

        Assert.Equal(first.Id, onFirst.BlanketAgreementId);
        Assert.Equal(last.Id, onLast.BlanketAgreementId);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static CallOffLineInput Release(BlanketAgreementLine line, decimal? quantity = null, decimal? amount = null) => new(line.Id, quantity, amount);

    private static CallOffBlanketAgreementCommand CallOff(Guid id, params CallOffLineInput[] lines) =>
        new(id) { Lines = Set<IReadOnlyList<CallOffLineInput>?>(lines) };
}
