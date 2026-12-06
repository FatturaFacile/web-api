// <copyright file="OrderConfirmationAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OrderConfirmationAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequirePendingAsync_ReturnsAPendingConfirmationOfTheOrder()
    {
        var order = _harness.AddFulfilmentOrder();
        var confirmation = _harness.AddConfirmation(order);

        var found = await _harness.Service<OrderConfirmationAccess>().RequirePendingAsync(order, confirmation.Id, CancellationToken.None);

        Assert.Same(confirmation, found);
    }

    [Fact]
    public async Task RequirePendingAsync_RejectsAnUnknownConfirmation()
    {
        var order = _harness.AddFulfilmentOrder();

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service<OrderConfirmationAccess>().RequirePendingAsync(order, Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(ProcurementErrors.PurchaseOrderConfirmationNotFound, error.Code);
    }

    [Fact]
    public async Task RequirePendingAsync_RejectsTheConfirmationOfAnotherOrder()
    {
        var order = _harness.AddFulfilmentOrder();
        var other = _harness.AddFulfilmentOrder();
        var foreign = _harness.AddConfirmation(other);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service<OrderConfirmationAccess>().RequirePendingAsync(order, foreign.Id, CancellationToken.None));

        Assert.Equal(ProcurementErrors.PurchaseOrderConfirmationNotFound, error.Code);
    }

    [Theory]
    [InlineData(ConfirmationReviewStatuses.Rejected)]
    [InlineData(ConfirmationReviewStatuses.AutoAccepted)]
    public async Task RequirePendingAsync_RejectsAConfirmationThatWaitsForNoReview(string status)
    {
        var order = _harness.AddFulfilmentOrder();
        var confirmation = _harness.AddConfirmation(order, reviewStatus: status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service<OrderConfirmationAccess>().RequirePendingAsync(order, confirmation.Id, CancellationToken.None));

        Assert.Equal([OrderConfirmationAccess.NotPendingMessage], error.Errors["review_status"]);
    }

    [Fact]
    public Task RequirePendingAsync_RejectsAMissingOrder() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<OrderConfirmationAccess>().RequirePendingAsync(null!, Guid.NewGuid(), CancellationToken.None));
}
