// <copyright file="LedgerStandInsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Settings.TenantSettings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Infrastructure.Ledger;
using FatturaFacile.Infrastructure.Settings;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class LedgerStandInsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task EfAccountPostingChecker_KnowsNoPostingsAndNoDefaultPostingAccountsOfAnUnknownAccount()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var checker = scope.ServiceProvider.GetRequiredService<IAccountPostingChecker>();
        var id = Guid.CreateVersion7();

        Assert.IsType<EfAccountPostingChecker>(checker);
        Assert.False(await checker.HasPostingsAsync(id, CancellationToken.None));
        Assert.False(await checker.IsDefaultPostingAccountAsync(id, CancellationToken.None));
        Assert.Empty(await checker.AccountsWithPostingsAsync([id], CancellationToken.None));
    }

    [Fact]
    public async Task LedgerReferenceLookup_KnowsNoFiscalPeriodOfAnUnknownIdentifierAndAcceptsEveryNonEmptyVatCode()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var lookup = scope.ServiceProvider.GetRequiredService<ILedgerReferenceLookup>();

        Assert.IsType<LedgerReferenceLookup>(lookup);
        Assert.False(await lookup.FiscalPeriodExistsAsync(Guid.CreateVersion7(), CancellationToken.None));
        Assert.False(await lookup.FiscalPeriodExistsAsync(Guid.Empty, CancellationToken.None));
        Assert.True(await lookup.VatCodeExistsAsync(Guid.CreateVersion7(), CancellationToken.None));
        Assert.False(await lookup.VatCodeExistsAsync(Guid.Empty, CancellationToken.None));
    }

    [Fact]
    public async Task LedgerReferenceLookup_KnowsNoCostCenterOfAnUnknownIdentifier()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var lookup = scope.ServiceProvider.GetRequiredService<ILedgerReferenceLookup>();

        Assert.False(await lookup.CostCenterExistsAsync(Guid.CreateVersion7(), CancellationToken.None));
        Assert.False(await lookup.CostCenterExistsAsync(Guid.Empty, CancellationToken.None));
        Assert.Same(LedgerReferenceCodes.Empty, await lookup.CodesAsync([Guid.CreateVersion7()], [], CancellationToken.None));
        var codes = await lookup.CodesAsync([Guid.CreateVersion7()], [Guid.CreateVersion7()], CancellationToken.None);
        Assert.Empty(codes.CostCenters);
        Assert.Empty(codes.VatCodes);
    }

    [Fact]
    public void TheJournalServices_ReplaceTheClosingAndTemplateStandIns()
    {
        using var scope = factory.Services.CreateScope();

        Assert.IsType<JournalPeriodCloseReader>(scope.ServiceProvider.GetRequiredService<IPeriodCloseLedgerReader>());
        Assert.IsType<JournalYearEndGateway>(scope.ServiceProvider.GetRequiredService<IYearEndJournalGateway>());
        Assert.IsType<AccountingTemplateJournalPoster>(scope.ServiceProvider.GetRequiredService<IAccountingTemplateJournalPoster>());
        Assert.IsType<EfPostedAccountingChecker>(scope.ServiceProvider.GetRequiredService<IPostedAccountingChecker>());
    }

    [Fact]
    public async Task LedgerReferenceLookup_KnowsAFiscalPeriodOfTheTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("LedgerPeriod");
        await using var scope = factory.Services.CreateAsyncScope();
        // Reads are limited to the active tenant, in the global scope too
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(world.Tenant);
        var years = scope.ServiceProvider.GetRequiredService<Domain.Repositories.IRepository<FiscalYear>>();
        var periods = scope.ServiceProvider.GetRequiredService<Domain.Repositories.IRepository<FiscalPeriod>>();
        var unit = scope.ServiceProvider.GetRequiredService<Domain.Repositories.IUnitOfWork>();
        var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        year.AssignTenant(world.Tenant);
        await years.AddAsync(year, CancellationToken.None);
        var period = new FiscalPeriod(year.Id, 1, "January", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        period.AssignTenant(world.Tenant);
        await periods.AddAsync(period, CancellationToken.None);
        _ = await unit.SaveChangesAsync(CancellationToken.None);
        var lookup = scope.ServiceProvider.GetRequiredService<ILedgerReferenceLookup>();

        Assert.True(await lookup.FiscalPeriodExistsAsync(period.Id, CancellationToken.None));
    }
}
