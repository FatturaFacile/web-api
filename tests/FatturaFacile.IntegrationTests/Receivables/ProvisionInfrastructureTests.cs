// <copyright file="ProvisionInfrastructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Infrastructure.Receivables;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Receivables;

public sealed class ProvisionInfrastructureTests
{
    [Fact]
    public async Task TheDefaultPoster_BooksNothingInTheLedger()
    {
        var poster = new UnpostedProvisionJournalPoster();

        var entry = await poster.PostAsync(new ProvisionJournalRequest(Guid.NewGuid(), new DateOnly(2026, 6, 30), "EUR", 10m), CancellationToken.None);

        Assert.Null(entry);
    }

    [Fact]
    public Task TheDefaultPoster_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new UnpostedProvisionJournalPoster().PostAsync(null!, CancellationToken.None));

    [Fact]
    public void AddProvisionInfrastructure_RegistersTheDefaultPoster()
    {
        var services = new ServiceCollection();

        var returned = services.AddProvisionInfrastructure();

        Assert.Same(services, returned);
        var poster = Assert.Single(services, d => d.ServiceType == typeof(IProvisionJournalPoster));
        Assert.Equal((typeof(UnpostedProvisionJournalPoster), ServiceLifetime.Scoped), (poster.ImplementationType, poster.Lifetime));
    }

    [Fact]
    public void AddProvisionInfrastructure_KeepsAnExistingPoster()
    {
        var services = new ServiceCollection();
        _ = services.AddSingleton<IProvisionJournalPoster>(new CustomPoster());

        _ = services.AddProvisionInfrastructure();

        Assert.IsType<CustomPoster>(Assert.Single(services, d => d.ServiceType == typeof(IProvisionJournalPoster)).ImplementationInstance);
    }

    [Fact]
    public void AddProvisionInfrastructure_RejectsANullCollection() =>
        Assert.Throws<ArgumentNullException>(() => ProvisionInfrastructureRegistration.AddProvisionInfrastructure(null!));

    private sealed class CustomPoster : IProvisionJournalPoster
    {
        public Task<Guid?> PostAsync(ProvisionJournalRequest request, CancellationToken cancellationToken) =>
            Task.FromResult<Guid?>(Guid.NewGuid());
    }
}
