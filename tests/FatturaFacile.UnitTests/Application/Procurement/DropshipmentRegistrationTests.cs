// <copyright file="DropshipmentRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipmentRegistrationTests
{
    [Fact]
    public void AddDropshipments_RegistersTheServicesOfTheDropshipments()
    {
        var services = new ServiceCollection();

        var returned = services.AddDropshipments();

        Assert.Same(services, returned);
        foreach (var type in new[] { typeof(DropshipmentAccess), typeof(DropshipmentLoader), typeof(DropshipVatContext), typeof(DropshipDdtIssuer), typeof(DropshipDeliveryRecorder), typeof(DropshipmentStore), typeof(DropshipOrderWriter), typeof(DropshipmentCreator) })
        {
            var registration = Assert.Single(services, d => d.ServiceType == type);
            Assert.Equal(ServiceLifetime.Scoped, registration.Lifetime);
        }
    }

    [Fact]
    public void AddDropshipments_RefusesAMissingCollection() =>
        Assert.Throws<ArgumentNullException>(() => DropshipmentRegistration.AddDropshipments(null!));
}
