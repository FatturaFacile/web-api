// <copyright file="CrmRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Crm.Fiscal;
using FatturaFacile.Application.Crm.Insights;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Crm;

public sealed class CrmRegistrationTests
{
    [Fact]
    public void AddCrm_RegistersTheScopedServicesAndTheDefaultFiscalLookup()
    {
        var services = new ServiceCollection();

        var returned = services.AddCrm();

        Assert.Same(services, returned);
        Assert.Contains(services, d => d.ServiceType == typeof(ContactLoopGuard) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(ContactHierarchyWalker) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(ContactStatementBuilder) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IFiscalRegistryLookup) && d.ImplementationType == typeof(FormatFiscalRegistryLookup));
    }

    [Fact]
    public void AddCrm_KeepsAnExistingFiscalLookup()
    {
        var services = new ServiceCollection();
        _ = services.AddScoped<IFiscalRegistryLookup>(_ => new CustomLookup());

        _ = services.AddCrm();

        var lookup = Assert.Single(services, d => d.ServiceType == typeof(IFiscalRegistryLookup));
        Assert.IsType<CustomLookup>(lookup.ImplementationFactory!(null!));
    }

    [Fact]
    public void AddCrm_WithoutServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => CrmRegistration.AddCrm(null!));

    private sealed class CustomLookup : IFiscalRegistryLookup
    {
        public Task<FiscalLookupResult> LookupAsync(string country, string identifierType, string identifier, CancellationToken cancellationToken) =>
            Task.FromResult(new FiscalLookupResult(country, identifierType, identifier, ValidFormat: true, Verified: false, "custom"));
    }
}
