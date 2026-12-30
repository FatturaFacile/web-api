// <copyright file="TenantDataArchiveEdgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

using System.Text.Json;
using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.TenantBackups;
using FatturaFacile.IntegrationTests.Privacy;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.TenantBackups;

/// <summary>
/// Forged archives that only break late, a restore of a hierarchy inside the caller's transaction and the table
/// planning of unusual models.
/// </summary>
public sealed class TenantDataArchiveEdgeTests
{
    private static readonly DateTime Now = new(2026, 5, 6, 12, 0, 0, DateTimeKind.Utc);

    private static readonly DataProtectionBackupArchiveProtector Protector = new(new EphemeralDataProtectionProvider());

    [Theory]
    [InlineData("null")]
    [InlineData("""{"format_version":1,"tables":null,"data_sha256":"00"}""")]
    [InlineData("""{"format_version":1,"tables":{},"data_sha256":""}""")]
    public async Task AnIncompleteManifest_IsRefused(string manifest)
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var archive = BackupArchiveForge.Zip(Protector, manifest, "{}");

        var error = await InspectAsync(db, Guid.NewGuid(), archive);

        Assert.Equal(BackupErrors.InvalidManifest, error.Code);
    }

    [Theory]
    [InlineData("""{"tables":{"contacts":{"rows":[]}}}""")]
    [InlineData("""{"tables":{"contacts":{"columns":1,"rows":[]}}}""")]
    [InlineData("""{"tables":{"contacts":{"columns":["id"]}}}""")]
    public async Task ATableWithoutColumnsOrRows_IsRefused(string data)
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.NewGuid();
        var counts = new Dictionary<string, int>(StringComparer.Ordinal) { ["contacts"] = 0 };
        var archive = BackupArchiveForge.Zip(Protector, BackupArchiveForge.Manifest(tenant, data, counts), data);

        var error = await InspectAsync(db, tenant, archive);

        Assert.Equal(BackupErrors.InvalidData, error.Code);
    }

    [Fact]
    public async Task AHierarchy_IsRestoredInsideTheTransactionOfTheCaller()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        await db.InGlobalScopeAsync(async context => tenant = (await TestData.AddTenantAsync(context, "Backup")).Id);

        await db.InTenantAsync(tenant, async (context, _) =>
        {
            var parent = new ProductCategory("Parent");
            parent.AssignTenant(tenant);
            context.Add(parent);
            await context.SaveChangesAsync();
            var child = new ProductCategory("Child");
            child.MoveUnder(parent.Id);
            child.AssignTenant(tenant);
            context.Add(child);
            return await context.SaveChangesAsync();
        });

        await db.InTenantAsync(tenant, async (context, _) =>
        {
            var archive = new EfTenantDataArchive(context, Protector, new FixedDateTimeProvider(Now));
            await using var transaction = await context.Database.BeginTransactionAsync();
            var content = await archive.CreateAsync(tenant, default);
            Assert.Equal(1, await context.Set<ProductCategory>().Where(c => c.ParentId != null).ExecuteDeleteAsync());

            var summary = await archive.RestoreAsync(tenant, content, default);
            await transaction.CommitAsync();

            Assert.True(summary.Rows >= 2);
            return Assert.Single(await context.Set<ProductCategory>().AsNoTracking().Where(c => c.ParentId != null).ToListAsync());
        });
    }

    [Fact]
    public void ATaggedValueWithoutText_IsRefused()
    {
        using var document = JsonDocument.Parse("""{"g":null}""");

        _ = Assert.Throws<JsonException>(() => ArchiveValueCodec.Read(document.RootElement));
    }

    [Fact]
    public void ThePlanner_FollowsParents_QualifiesSchemas_AndSurvivesCycles()
    {
        using var context = new PlannerProbeContext();

        var plans = TenantTablePlanner.Build(context.Model.GetRelationalModel());

        Assert.Equal(["parents", "things", "children", "lefts", "rights"], [.. plans.Select(p => p.Name)]);
        var children = plans[2];
        Assert.Null(children.TenantColumn);
        Assert.Equal("\"ParentId\" IN (SELECT \"Id\" FROM \"parents\" WHERE \"TenantId\" = @tenant)", children.Predicate);
        Assert.Equal("\"extra\".\"things\"", plans[1].QualifiedName);
    }

    private static Task<BusinessRuleViolationException> InspectAsync(SqliteTestDatabase db, Guid tenant, byte[] archive) =>
        db.InTenantAsync(tenant, (context, _) => Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => new EfTenantDataArchive(context, Protector, new FixedDateTimeProvider(Now)).InspectAsync(tenant, archive, default)));
}
