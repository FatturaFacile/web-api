// <copyright file="ConvertPurchaseSuggestionsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ConvertPurchaseSuggestionsCommandHandlerTests : IDisposable
{
    private const string Field = "suggestion_ids";
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CreatesOneOrderPerSupplierAndSaves()
    {
        var supplier = _harness.AddOrderableSupplier("A");
        var first = _harness.AddSuggestion("Bolts", 4m, supplier.Id, null, null, 2m);
        var second = _harness.AddSuggestion("Nuts", 6m, supplier.Id, null, null, 1m);

        var orders = await _harness.Send(new ConvertPurchaseSuggestionsCommand([first.Id, second.Id, first.Id]));

        var order = Assert.Single(orders);
        Assert.Equal(2, order.Lines.Count);
        Assert.Equal((PurchaseSuggestionStatuses.Converted, (Guid?)order.Id), (first.Status, second.PurchaseOrderId));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AnUnknownSuggestionIsARuleViolation()
    {
        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ConvertPurchaseSuggestionsCommand([Guid.NewGuid()])));

        Assert.Equal("A suggestion does not exist in the active company.", Assert.Single(exception.Errors[Field]));
    }

    [Fact]
    public async Task Handle_ASuggestionWithoutASupplierIsARuleViolation()
    {
        var suggestion = _harness.AddSuggestion();

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ConvertPurchaseSuggestionsCommand([suggestion.Id])));

        Assert.Equal("Only open suggestions with a supplier offer can be ordered.", Assert.Single(exception.Errors[Field]));
    }

    [Fact]
    public async Task Handle_AClosedSuggestionIsARuleViolation()
    {
        var supplier = _harness.AddOrderableSupplier("A");
        var suggestion = _harness.AddSuggestion("Bolts", 1m, supplier.Id);
        suggestion.Dismiss();

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ConvertPurchaseSuggestionsCommand([suggestion.Id])));

        Assert.Contains(Field, exception.Errors.Keys);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ConvertPurchaseSuggestionsCommand, IReadOnlyList<PurchaseOrderDto>>().Handle(null!, CancellationToken.None));
}
