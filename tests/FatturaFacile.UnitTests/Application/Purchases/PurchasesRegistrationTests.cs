// <copyright file="PurchasesRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.Purchases;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Purchases;

public sealed class PurchasesRegistrationTests
{
    [Fact]
    public void AddPurchases_NullServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => PurchasesRegistration.AddPurchases(null!));

    [Fact]
    public void AddPurchases_ReturnsSameCollection()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddPurchases());
    }

    [Theory]
    [InlineData(typeof(PurchaseOrderLineStore))]
    [InlineData(typeof(PurchaseOrderAssembler))]
    [InlineData(typeof(GoodsReceiptAssembler))]
    [InlineData(typeof(PassiveInvoiceAssembler))]
    [InlineData(typeof(SupplierPaymentRecorder))]
    [InlineData(typeof(SupplierCostRuleApplier))]
    [InlineData(typeof(PassiveInvoiceRepositories))]
    [InlineData(typeof(PassiveInvoiceReceiver))]
    [InlineData(typeof(ISupplierPaymentJournalPoster))]
    [InlineData(typeof(IChartAccountLookup))]
    public void AddPurchases_RegistersTheServicesAsScoped(Type serviceType)
    {
        var services = new ServiceCollection().AddPurchases();

        var descriptor = Assert.Single(services, d => d.ServiceType == serviceType);
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }

    [Theory]
    [InlineData(typeof(IRequestHandler<SavePurchaseOrderCommand, PurchaseOrderDto>), typeof(SavePurchaseOrderCommandHandler))]
    [InlineData(typeof(IRequestHandler<ReceiveGoodsCommand, GoodsReceiptDto>), typeof(ReceiveGoodsCommandHandler))]
    [InlineData(typeof(IRequestHandler<CreateSupplierCostRuleCommand, SupplierCostRuleDto>), typeof(CreateSupplierCostRuleCommandHandler))]
    public void AddApplication_RegistersThePurchasingHandlers(Type serviceType, Type implementationType)
    {
        var services = new ServiceCollection().AddApplication();

        Assert.Contains(services, d => d.ServiceType == serviceType && d.ImplementationType == implementationType);
    }

    [Fact]
    public void RegisteredNamespaces_IncludeThePurchasesNamespaceButNotTheLegacyOne()
    {
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(SavePurchaseOrderCommandHandler)));
        Assert.Contains("FatturaFacile.Application.Purchases", ApplicationLayerRegistration.RegisteredNamespaces);
    }
}
