// <copyright file="PrivacyGovernanceRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.Privacy.Governance;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class PrivacyGovernanceRegistrationTests
{
    [Fact]
    public void AddPrivacyGovernance_NullServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => PrivacyGovernanceRegistration.AddPrivacyGovernance(null!));

    [Fact]
    public void AddPrivacyGovernance_ReturnsSameCollection()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddPrivacyGovernance());
    }

    [Theory]
    [InlineData(typeof(IConsentIdentifierHasher), typeof(HmacConsentIdentifierHasher), ServiceLifetime.Singleton)]
    [InlineData(typeof(DsarRequestAssembler), typeof(DsarRequestAssembler), ServiceLifetime.Scoped)]
    [InlineData(typeof(DsarPackageBuilder), typeof(DsarPackageBuilder), ServiceLifetime.Scoped)]
    [InlineData(typeof(DefaultRopaCatalogue), typeof(DefaultRopaCatalogue), ServiceLifetime.Singleton)]
    public void AddPrivacyGovernance_RegistersTheServices(Type service, Type implementation, ServiceLifetime lifetime)
    {
        var services = new ServiceCollection().AddPrivacyGovernance();

        var descriptor = Assert.Single(services, d => d.ServiceType == service);
        Assert.Equal(implementation, descriptor.ImplementationType);
        Assert.Equal(lifetime, descriptor.Lifetime);
    }

    [Fact]
    public void AddPrivacyGovernance_DoesNotReplaceAHostHasher()
    {
        var services = new ServiceCollection();
        _ = services.AddSingleton<IConsentIdentifierHasher>(new FixedHasher());

        _ = services.AddPrivacyGovernance();

        var descriptor = Assert.Single(services, d => d.ServiceType == typeof(IConsentIdentifierHasher));
        Assert.IsType<FixedHasher>(descriptor.ImplementationInstance);
    }

    [Fact]
    public void TheGovernanceNamespace_IsRegisteredWithMediatR()
    {
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(SeedDefaultRopaTemplatesCommandHandler)));
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(GenerateDsarPackageCommandHandler)));
    }

    private sealed class FixedHasher : IConsentIdentifierHasher
    {
        public string Hash(Guid tenantId, string identifier) => "fixed";
    }
}
