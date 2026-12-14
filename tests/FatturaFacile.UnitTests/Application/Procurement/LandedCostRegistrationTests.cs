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
        Assert.Equal(2, services.Count);
        var access = Assert.Single(services, d => d.ServiceType == typeof(LandedCostAccess));
        Assert.Equal((typeof(LandedCostAccess), ServiceLifetime.Scoped), (access.ImplementationType, access.Lifetime));
        var poster = Assert.Single(services, d => d.ServiceType == typeof(ILandedCostJournalPoster));
        Assert.Equal((typeof(LandedCostJournalPoster), ServiceLifetime.Scoped), (poster.ImplementationType, poster.Lifetime));
    }

    [Fact]
    public void AddLandedCosts_CalledTwiceKeepsTheServiceResolvable()
    {
        var services = new ServiceCollection();

        _ = services.AddLandedCosts();
        _ = services.AddLandedCosts();

        Assert.Equal(2, services.Count);
        var access = Assert.Single(services, d => d.ServiceType == typeof(LandedCostAccess));
        Assert.Equal((typeof(LandedCostAccess), ServiceLifetime.Scoped), (access.ImplementationType, access.Lifetime));
        var poster = Assert.Single(services, d => d.ServiceType == typeof(ILandedCostJournalPoster));
        Assert.Equal((typeof(LandedCostJournalPoster), ServiceLifetime.Scoped), (poster.ImplementationType, poster.Lifetime));
    }

    [Fact]
    public void AddLandedCosts_RefusesAMissingCollection() =>
        _ = Assert.Throws<ArgumentNullException>(() => LandedCostRegistration.AddLandedCosts(null!));
}
