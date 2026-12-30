// <copyright file="AuditLedgerTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the audit ledger of a company and its members, and reads the endpoints of the ledger.
/// </summary>
public static class AuditLedgerTestSupport
{
    public const string Root = "/api/v1/settings/audit-logs";

    public const string History = "/api/v1/audit/history";

    /// <summary>Creates two companies and the members of the first one that exercise the permissions of the ledger.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">A label for the names.</param>
    /// <returns>The world.</returns>
    public static Task<AuditWorld> SeedAuditWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedAsync(factory, label);
    }

    /// <summary>Appends entries to the ledger of a company, as the system.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="count">The number of entries.</param>
    /// <param name="resourceType">The resource type.</param>
    /// <param name="resourceId">The resource id.</param>
    /// <returns>A task that completes when the entries are stored.</returns>
    public static Task SeedAuditEntriesAsync(this ApiFactory factory, Guid tenantId, int count, string resourceType = "Invoice", string resourceId = "inv-1")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedAuditEntriesCoreAsync(factory, tenantId, count, resourceType, resourceId);
    }

    /// <summary>Edits an entry of the ledger behind the application, as an attacker with database access would.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="sequence">The sequence of the entry.</param>
    /// <returns>A task that completes when the entry is changed.</returns>
    public static Task TamperWithAuditEntryAsync(this ApiFactory factory, Guid tenantId, long sequence)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var entry = await context.Set<AuditLedgerEntry>().IgnoreQueryFilters().SingleAsync(e => e.TenantId == tenantId && e.Sequence == sequence);
            typeof(AuditLedgerEntry).GetProperty(nameof(AuditLedgerEntry.Action))!.SetValue(entry, "FORGED");
            _ = await context.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>Archives the entries of a company as if a backup had been restored.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The restore.</returns>
    public static Task<Guid> ArchiveAuditEntriesAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var restore = Guid.CreateVersion7();
            var entries = await context.Set<AuditLedgerEntry>().IgnoreQueryFilters().Where(e => e.TenantId == tenantId).OrderBy(e => e.Sequence).ToListAsync();
            foreach (var entry in entries)
            {
                _ = context.Add(AuditLedgerArchiveEntry.From(entry, restore, null, DateTime.UtcNow));
            }

            _ = await context.SaveChangesAsync();
            return restore;
        });
    }

    /// <summary>Stores a verification run that is still running.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>A task that completes when the run is stored.</returns>
    public static Task AddRunningAuditRunAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var run = AuditIntegrityRun.Queue(tenantId, AuditIntegrityRun.TriggerScheduled, null, DateTime.UtcNow);
            run.Start(DateTime.UtcNow);
            run.AssignTenant(tenantId);
            _ = context.Add(run);
            _ = await context.SaveChangesAsync();
            return true;
        });
    }

    private static async Task SeedAuditEntriesCoreAsync(ApiFactory factory, Guid tenantId, int count, string resourceType, string resourceId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
        var ledger = scope.ServiceProvider.GetRequiredService<IAuditLedger>();
        for (var i = 0; i < count; i++)
        {
            await ledger.AppendAsync(
                new AppendAuditEntry(
                    "INVOICING",
                    i == 0 ? "CREATED" : "UPDATED",
                    resourceType,
                    resourceId,
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["total"] = i },
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["total"] = i + 1, ["status"] = "draft" }),
                CancellationToken.None);
        }

        _ = await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
    }

    private static async Task<AuditWorld> SeedAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var (tenantId, foreignId, owner, foreignOwner) = await factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await TestData.AddTenantAsync(context, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(context, $"Foreign {label} {suffix}");
            var ownerUser = await TestData.AddUserAsync(context, $"owner-{suffix}@audit.test", activeTenantId: tenant.Id);
            _ = await TestData.AddMembershipAsync(context, tenant.Id, ownerUser.Id, TenantRoles.Owner);
            var other = await TestData.AddUserAsync(context, $"foreign-{suffix}@audit.test", activeTenantId: foreign.Id);
            _ = await TestData.AddMembershipAsync(context, foreign.Id, other.Id, TenantRoles.Owner);
            return (tenant.Id, foreign.Id, ownerUser.Email!, other.Email!);
        });
        var (_, auditor) = await factory.AddMemberAsync(tenantId, "auditor", TenantRoles.Member, "audit.view");
        var (_, exporter) = await factory.AddMemberAsync(tenantId, "exporter", TenantRoles.Member, "audit.view", "audit.export");
        var (_, verifier) = await factory.AddMemberAsync(tenantId, "verifier", TenantRoles.Member, "audit.view", "audit.verify");
        var (_, member) = await factory.AddMemberAsync(tenantId, "member", TenantRoles.Member);
        return new AuditWorld(tenantId, foreignId, owner, auditor, exporter, verifier, member, foreignOwner);
    }
}
