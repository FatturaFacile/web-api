// <copyright file="AuditLedgerSeedingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class AuditLedgerSeedingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] Locales = ["it-CH", "de-CH", "fr-CH", "en", "it-IT"];

    [Fact]
    public void TheMessagesAndTheProblemsAreTranslatedInEveryLocale()
    {
        var seed = SeedData.ReadCoreTranslations();
        string[] keys =
        [
            "audit_ledger.messages.entries_loaded", "audit_ledger.messages.history_loaded", "audit_ledger.messages.integrity_loaded",
            "audit_ledger.messages.verification_done", "audit_ledger.messages.archive_restores_loaded", "audit_ledger.messages.archive_entries_loaded",
            "audit_ledger.messages.export_queued", "audit_ledger.messages.export_loaded", "http.status_405",
            "problems.audit_ledger_immutable", "problems.audit_export_not_found", "problems.audit_export_unavailable",
            "problems.audit_export_package_missing", "problems.audit_history_forbidden", "problems.audit_verification_running",
        ];

        foreach (var locale in Locales)
        {
            foreach (var key in keys)
            {
                Assert.True(seed[locale].TryGetValue(key, out var text) && !string.IsNullOrWhiteSpace(text), $"{locale}: {key}");
            }
        }
    }

    [Fact]
    public void TheLedgerServicesResolve()
    {
        using var scope = factory.Services.CreateScope();

        Assert.IsType<AuditLedgerWriter>(scope.ServiceProvider.GetRequiredService<IAuditLedger>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IAuditPackageStore>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<AuditChainVerifier>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<AuditChainReader>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<AuditEntryPresenter>());
        Assert.Equal(1, scope.ServiceProvider.GetRequiredService<IAuditKeyring>().ActiveVersion);
    }

    [Fact]
    public async Task TheLedgerSequenceIsUniquePerCompany()
    {
        var world = await factory.SeedAuditWorldAsync("Unique");
        await factory.SeedAuditEntriesAsync(world.Tenant, 2);
        await factory.SeedAuditEntriesAsync(world.Foreign, 2);

        var sequences = await factory.InGlobalScopeAsync(async context =>
            await context.Set<AuditLedgerEntry>().IgnoreQueryFilters().Where(e => e.TenantId == world.Tenant).OrderBy(e => e.Sequence).Select(e => e.Sequence).ToListAsync());
        var foreign = await factory.InGlobalScopeAsync(async context =>
            await context.Set<AuditLedgerEntry>().IgnoreQueryFilters().Where(e => e.TenantId == world.Foreign).OrderBy(e => e.Sequence).Select(e => e.Sequence).ToListAsync());

        Assert.Equal([1L, 2L], sequences);
        Assert.Equal([1L, 2L], foreign);
    }
}
