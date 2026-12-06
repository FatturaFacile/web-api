// <copyright file="CommissionInfrastructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Infrastructure.Commissions;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Receivables;

public sealed class CommissionInfrastructureTests
{
    [Fact]
    public async Task TheDefaultPoster_RefusesWithoutTheExpenseAccount()
    {
        var result = await new UnpostedCommissionJournalPoster().PostAsync(Request(null, Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsRefused);
        Assert.Equal(UnpostedCommissionJournalPoster.MissingExpenseAccountReason, result.RefusalReason);
        Assert.Contains("configure the commission expense account", result.RefusalReason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheDefaultPoster_RefusesWithoutThePayableAccount()
    {
        var result = await new UnpostedCommissionJournalPoster().PostAsync(Request(Guid.NewGuid(), null), CancellationToken.None);

        Assert.Equal(UnpostedCommissionJournalPoster.MissingPayableAccountReason, result.RefusalReason);
    }

    [Fact]
    public async Task TheDefaultPoster_BooksNothingInTheLedgerWhenTheAccountsAreSet()
    {
        var result = await new UnpostedCommissionJournalPoster().PostAsync(Request(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        Assert.False(result.IsRefused);
        Assert.Null(result.JournalEntryId);
    }

    [Fact]
    public Task TheDefaultPoster_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new UnpostedCommissionJournalPoster().PostAsync(null!, CancellationToken.None));

    [Fact]
    public void AddCommissionInfrastructure_RegistersTheDefaultPoster()
    {
        var services = new ServiceCollection();

        var returned = services.AddCommissionInfrastructure();

        Assert.Same(services, returned);
        var poster = Assert.Single(services, d => d.ServiceType == typeof(ICommissionJournalPoster));
        Assert.Equal((typeof(UnpostedCommissionJournalPoster), ServiceLifetime.Scoped), (poster.ImplementationType, poster.Lifetime));
    }

    [Fact]
    public void AddCommissionInfrastructure_KeepsAnExistingPoster()
    {
        var services = new ServiceCollection();
        _ = services.AddSingleton<ICommissionJournalPoster>(new CustomPoster());

        _ = services.AddCommissionInfrastructure();

        Assert.IsType<CustomPoster>(Assert.Single(services, d => d.ServiceType == typeof(ICommissionJournalPoster)).ImplementationInstance);
    }

    [Fact]
    public void AddCommissionInfrastructure_RejectsANullCollection() =>
        Assert.Throws<ArgumentNullException>(() => CommissionInfrastructureRegistration.AddCommissionInfrastructure(null!));

    private static CommissionJournalRequest Request(Guid? expense, Guid? payable) =>
        new(Guid.NewGuid(), new DateOnly(2026, 1, 31), new DateOnly(2026, 1, 1), "EUR", 100m, expense, payable);

    private sealed class CustomPoster : ICommissionJournalPoster
    {
        public Task<CommissionPostingResult> PostAsync(CommissionJournalRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(CommissionPostingResult.Booked(Guid.NewGuid()));
    }
}
