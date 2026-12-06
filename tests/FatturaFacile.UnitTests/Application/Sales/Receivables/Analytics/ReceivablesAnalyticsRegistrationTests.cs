// <copyright file="ReceivablesAnalyticsRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Analytics;

public sealed class ReceivablesAnalyticsRegistrationTests
{
    [Fact]
    public void AddReceivablesAnalytics_RegistersTheScopedServices()
    {
        var services = new ServiceCollection();

        var returned = services.AddReceivablesAnalytics();

        Assert.Same(services, returned);
        Type[] expected =
        [
            typeof(BadDebtProvisionReader),
            typeof(BadDebtProvisionPoster),
            typeof(BlockedCustomerFinder),
            typeof(ReceivablesDashboardBuilder),
            typeof(ReceivablesAgingReportBuilder),
            typeof(SalesRegisterBuilder),
        ];
        foreach (var type in expected)
        {
            Assert.Contains(services, d => d.ServiceType == type && d.Lifetime == ServiceLifetime.Scoped);
        }
    }

    [Fact]
    public void AddReceivablesAnalytics_RejectsANullCollection() =>
        Assert.Throws<ArgumentNullException>(() => ReceivablesAnalyticsRegistration.AddReceivablesAnalytics(null!));

    [Fact]
    public void TheAnalyticsNamespaceIsScannedByTheApplicationRegistration() =>
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(GetSalesRegisterQueryHandler)));
}
