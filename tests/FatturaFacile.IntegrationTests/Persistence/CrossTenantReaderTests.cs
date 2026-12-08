// <copyright file="CrossTenantReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The tenant filter against the explicit cross-tenant reader, over the database of the API host.
/// </summary>
/// <param name="factory">The host.</param>
public sealed class CrossTenantReaderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task GlobalScope_DoesNotLiftTheTenantFilterOfTheRepository()
    {
        var (tenantA, _) = await SeedTokensAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();

        var rows = await scope.ServiceProvider.GetRequiredService<IRepository<ScimToken>>().ListAsync(t => t.TenantId == tenantA.Id);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Reader_SeesEveryTenantButNoSoftDeletedRow()
    {
        var (tenantA, tenantB) = await SeedTokensAsync();
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            ctx.Remove(await ctx.Set<ScimToken>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(t => t.TenantId == tenantB.Id));
            return await ctx.SaveChangesAsync();
        });
        await using var scope = factory.Services.CreateAsyncScope();
        var reader = scope.ServiceProvider.GetRequiredService<ICrossTenantReader<ScimToken>>();

        var listed = await reader.ListAsync(t => t.TenantId == tenantA.Id);
        var deleted = await reader.ListAsync(t => t.TenantId == tenantB.Id);
        var count = await reader.CountAsync(t => t.TenantId == tenantA.Id || t.TenantId == tenantB.Id);

        Assert.Equal(tenantA.Id, Assert.Single(listed).TenantId);
        Assert.Empty(deleted);
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task Reader_LeavesTheRepositoryOfTheActiveTenantIsolated()
    {
        var (tenantA, tenantB) = await SeedTokensAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantA.Id);

        var across = await scope.ServiceProvider.GetRequiredService<ICrossTenantReader<ScimToken>>().ListAsync(t => t.TenantId == tenantB.Id);
        var own = await scope.ServiceProvider.GetRequiredService<IRepository<ScimToken>>().ListAsync();

        Assert.Single(across);
        Assert.Equal(tenantA.Id, Assert.Single(own).TenantId);
    }

    [Fact]
    public async Task Reader_RequiresAPredicate()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var reader = scope.ServiceProvider.GetRequiredService<ICrossTenantReader<ScimToken>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => reader.ListAsync(null!));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => reader.CountAsync(null!));
    }

    [Fact]
    public async Task AuditWriter_StoresATenantlessEventThatNoTenantCanSee()
    {
        var (tenantA, _) = await SeedTokensAsync();
        var type = "tenantless-" + Guid.NewGuid().ToString("N");

        await RecordAsync(new SecurityAuditRecord { EventType = type });
        await using var scope = factory.Services.CreateAsyncScope();
        var entries = scope.ServiceProvider.GetRequiredService<IRepository<SecurityAuditEntry>>();
        var visibleToNobody = await entries.CountAsync(e => e.EventType == type);
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantA.Id);
        var visibleToTenant = await entries.CountAsync(e => e.EventType == type);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<SecurityAuditEntry>().IgnoreQueryFilters().SingleAsync(e => e.EventType == type));

        Assert.Equal(0, visibleToNobody);
        Assert.Equal(0, visibleToTenant);
        Assert.Null(stored.TenantId);
    }

    [Fact]
    public async Task OtherTenantEntities_StillCannotBeCreatedWithoutATenant()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Add(new ScimToken(OpaqueToken.Hash(Guid.NewGuid().ToString()), "hint1234", null));

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task AuditWriter_ContinuesTheChainOfATenantThatIsNotTheActiveOne()
    {
        var (tenantA, _) = await SeedTokensAsync();

        await RecordAsync(new SecurityAuditRecord { EventType = "chain", TenantId = tenantA.Id });
        await RecordAsync(new SecurityAuditRecord { EventType = "chain", TenantId = tenantA.Id });
        var chain = await factory.InGlobalScopeAsync(ctx => ctx.Set<SecurityAuditEntry>()
            .IgnoreQueryFilters()
            .Where(e => e.TenantId == tenantA.Id)
            .OrderBy(e => e.Sequence)
            .ToListAsync());

        Assert.Equal([1L, 2L], chain.Select(e => e.Sequence));
        Assert.Equal(chain[0].CurrentHash, chain[1].PreviousHash);
    }

    private async Task RecordAsync(SecurityAuditRecord record)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ISecurityAuditWriter>().RecordAsync(record, CancellationToken.None);
        _ = await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
    }

    private async Task<(Tenant TenantA, Tenant TenantB)> SeedTokensAsync()
    {
        var first = new Tenant("Reader A", "Reader A SA");
        var second = new Tenant("Reader B", "Reader B SA");
        _ = await factory.InGlobalScopeAsync(ctx =>
        {
            ctx.Tenants.AddRange(first, second);
            foreach (var tenant in new[] { first, second })
            {
                var token = new ScimToken(OpaqueToken.Hash(Guid.NewGuid().ToString()), "hint1234", null);
                token.AssignTenant(tenant.Id);
                ctx.Add(token);
            }

            return ctx.SaveChangesAsync();
        });
        return (first, second);
    }
}
