// <copyright file="LandedCostRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.LandedCosts;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class LandedCostRegistrationTests
{
    [Fact]
    public void AddLandedCosts_RegistersTheAccessServiceOnceAsScoped()
    {
        var services = new ServiceCollection();

        var returned = services.AddLandedCosts();

        Assert.Same(services, returned);
        var registration = Assert.Single(services);
        Assert.Equal((typeof(LandedCostAccess), ServiceLifetime.Scoped), (registration.ServiceType, registration.Lifetime));
    }

    [Fact]
    public void AddLandedCosts_CalledTwiceKeepsTheServiceResolvable()
    {
        var services = new ServiceCollection();

        _ = services.AddLandedCosts();
        _ = services.AddLandedCosts();

        Assert.All(services, d => Assert.Equal(typeof(LandedCostAccess), d.ServiceType));
    }

    [Fact]
    public void AddLandedCosts_RefusesAMissingCollection() =>
        _ = Assert.Throws<ArgumentNullException>(() => LandedCostRegistration.AddLandedCosts(null!));
}
