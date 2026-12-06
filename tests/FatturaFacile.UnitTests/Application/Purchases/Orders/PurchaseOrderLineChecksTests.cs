// <copyright file="PurchaseOrderLineChecksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Purchases.Orders;

public sealed class PurchaseOrderLineChecksTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public void Validate_NullArguments_Throw()
    {
        var context = new ValidationContext<object>(new object());
        IReadOnlyList<PurchaseOrderLineInput> items = [];

        Assert.Throws<ArgumentNullException>(() => PurchaseOrderLineChecks.ValidateAsync(null!, context, _purchases.Products.Object, CancellationToken.None).IsCompleted);
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderLineChecks.ValidateAsync<object>(items, null!, _purchases.Products.Object, CancellationToken.None).IsCompleted);
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderLineChecks.ValidateAsync(items, context, null!, CancellationToken.None).IsCompleted);
    }

    [Fact]
    public async Task Validate_ValidLines_CheckTheProductOnce()
    {
        var context = new ValidationContext<object>(new object());
        var product = Guid.NewGuid();

        await PurchaseOrderLineChecks.ValidateAsync([PurchasesHarness.Line(product: product)], context, _purchases.Products.Object, CancellationToken.None);

        _purchases.Products.Verify(p => p.ExistsAsync(product, It.IsAny<CancellationToken>()), Times.Once);
    }
}
