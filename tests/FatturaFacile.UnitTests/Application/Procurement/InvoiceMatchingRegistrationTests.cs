// <copyright file="InvoiceMatchingRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Procurement.Performance;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchingRegistrationTests
{
    [Fact]
    public void AddInvoiceMatching_WiresTheGrIrAndRatingSources()
    {
        var services = new ServiceCollection().AddInvoiceMatching();

        Assert.Contains(services, d => d.ServiceType == typeof(IGrIrInvoicedQuantityReader) && d.ImplementationType == typeof(InvoiceMatchGrIrInvoicedQuantities));
        Assert.Contains(services, d => d.ServiceType == typeof(ISupplierInvoiceMatchSource) && d.ImplementationType == typeof(InvoiceMatchSupplierSummarySource));
        Assert.Contains(services, d => d.ServiceType == typeof(IInvoiceHoldGateway) && d.ImplementationType == typeof(NoInvoiceHoldGateway));
        Assert.Contains(services, d => d.ServiceType == typeof(InvoiceMatchRunner));
    }

    [Fact]
    public void AddInvoiceMatchingPayablesBridge_ReplacesTheDefaultGateway()
    {
        var services = new ServiceCollection().AddInvoiceMatching().AddInvoiceMatchingPayablesBridge();

        var gateway = Assert.Single(services, d => d.ServiceType == typeof(IInvoiceHoldGateway));
        Assert.Equal(typeof(PayablesInvoiceHoldGateway), gateway.ImplementationType);
    }

    [Fact]
    public void Registrations_RejectANullCollection()
    {
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchingRegistration.AddInvoiceMatching(null!));
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchingRegistration.AddInvoiceMatchingPayablesBridge(null!));
    }
}
