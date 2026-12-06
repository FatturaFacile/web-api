// <copyright file="InvoiceHoldGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceHoldGatewayTests
{
    [Fact]
    public async Task NoGateway_NeverHoldsOrReleases()
    {
        var gateway = new NoInvoiceHoldGateway();

        Assert.False(await gateway.HoldAsync(Guid.NewGuid(), dispute: true, "reason", CancellationToken.None));
        Assert.False(await gateway.ReleaseAsync(Guid.NewGuid(), "reason", CancellationToken.None));
    }

    [Fact]
    public void ReasonPrefix_IsTheOneOfTheMatching() => Assert.Equal("3-way match: ", IInvoiceHoldGateway.ReasonPrefix);
}
