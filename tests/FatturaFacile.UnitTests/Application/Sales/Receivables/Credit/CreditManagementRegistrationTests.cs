// <copyright file="CreditManagementRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Credit;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Credit;

public sealed class CreditManagementRegistrationTests
{
    [Fact]
    public void AddCreditManagement_RegistersTheServicesAsScoped()
    {
        var services = new ServiceCollection();

        var returned = services.AddCreditManagement();

        Assert.Same(services, returned);
        foreach (var type in new[] { typeof(CreditCustomerLookup), typeof(CreditLimitService), typeof(CreditRiskAssessor) })
        {
            var descriptor = Assert.Single(services, d => d.ServiceType == type);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }
    }

    [Fact]
    public void AddCreditManagement_WithoutServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => CreditManagementRegistration.AddCreditManagement(null!));

    [Fact]
    public void WireValues_ListTheAcceptedValues()
    {
        Assert.Equal(["warning", "block_order", "block_delivery_note", "credit_hold"], CreditWireValues.Reactions);
        Assert.Equal(["all", "order", "delivery_note"], CreditWireValues.OverrideScopes);
        Assert.Equal(["order", "delivery_note"], CreditWireValues.CheckScopes);
    }
}
