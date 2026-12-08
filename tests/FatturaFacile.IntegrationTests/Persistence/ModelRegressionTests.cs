// <copyright file="ModelRegressionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// Guards the EF Core model: it must build, create its schema on both providers, map every stored property and
/// materialize the entities that have validating constructors. The solution compiles cleanly when any of these fail.
/// </summary>
public sealed class ModelRegressionTests
{
    [Fact]
    public async Task Model_BuildsAndCreatesTheSqliteSchema()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);

        await db.InGlobalScopeAsync(async ctx =>
        {
            Assert.NotEmpty(ctx.Model.GetEntityTypes());
            Assert.True(await ctx.Database.EnsureCreatedAsync());
        });
    }

    [Fact]
    public async Task Model_GeneratesThePostgreSqlSchema()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);
        await using var scope = db.CreateScope();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=unused")
            .UseApplicationServiceProvider(scope.ServiceProvider)
            .Options;
        await using var context = new ApplicationDbContext(
            options,
            scope.ServiceProvider.GetRequiredService<ITenantProvider>(),
            scope.ServiceProvider.GetRequiredService<ICompanyBranchProvider>());

        var script = context.Database.GenerateCreateScript();

        Assert.Contains("CREATE TABLE", script, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Model_MapsEveryStoredPropertyOfTheEntities()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);

        await db.InGlobalScopeAsync(ctx =>
        {
            // A get-only auto property is not mapped by convention: without explicit configuration it is silently lost.
            var unmapped = ctx.Model.GetEntityTypes()
                .Where(e => e.ClrType.Namespace?.StartsWith("FatturaFacile.", StringComparison.Ordinal) == true)
                .SelectMany(UnmappedAutoProperties)
                .ToList();
            Assert.Empty(unmapped);
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Entities_WithValidatingConstructors_RoundTrip()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var entities = Samples();

        var tenantId = Guid.CreateVersion7();
        _ = await db.InTenantAsync(tenantId, async (ctx, _) =>
        {
            // The relationships are not under test here.
            await ctx.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = OFF");
            ctx.AddRange(entities);
            return await ctx.SaveChangesAsync();
        });

        _ = await db.InTenantAsync(tenantId, async (ctx, _) =>
        {
            foreach (var expected in entities)
            {
                var type = ctx.Model.FindEntityType(expected.GetType())!;
                var key = type.FindPrimaryKey()!.Properties.Select(p => p.PropertyInfo!.GetValue(expected)).ToArray();

                var actual = await ctx.FindAsync(expected.GetType(), key);

                Assert.NotNull(actual);
                Assert.NotSame(expected, actual);
                foreach (var property in type.GetProperties().Where(p => p.PropertyInfo is not null))
                {
                    Assert.Equal(property.PropertyInfo!.GetValue(expected), property.PropertyInfo.GetValue(actual));
                }
            }

            return entities.Count;
        });
    }

    private static IEnumerable<string> UnmappedAutoProperties(IEntityType entity)
    {
        var mapped = entity.GetProperties().Select(p => p.Name)
            .Concat(entity.GetNavigations().Select(n => n.Name))
            .Concat(entity.GetSkipNavigations().Select(n => n.Name))
            .Concat(entity.GetComplexProperties().Select(p => p.Name))
            .Concat(entity.GetServiceProperties().Select(p => p.Name))
            .ToHashSet(StringComparer.Ordinal);
        return entity.ClrType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => !mapped.Contains(p.Name)
                && p.DeclaringType!.GetField($"<{p.Name}>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic) is not null)
            .Select(p => $"{entity.ClrType.Name}.{p.Name}");
    }

    private static List<object> Samples()
    {
        var at = new DateTime(2026, 7, 1, 8, 0, 0, DateTimeKind.Utc);
        var day = new DateOnly(2026, 7, 1);
        var id = Guid.CreateVersion7();
        return
        [
            new PurchaseRequisition("PR-1", id),
            new PurchaseRequisitionLine(id, 2, "Paper", 3m),
            new RequisitionApprovalLog(id, 2, RequisitionApprovalLog.Approved, "web", at),
            new RequisitionDocumentLink(id, id, RequisitionDocumentLink.RfqTarget, id, "RFQ-1", 1m),
            new Rfq("RFQ-1", "Paper"),
            new RfqAttachment(id, "a.pdf", "application/pdf", 42L, "rfq/a.pdf", new string('a', 64)),
            new RfqBid(id, id, id),
            new RfqBidLine(id, id, true, 3m, 5m, 1m),
            new RfqInvitation(id, id),
            new RfqLine(id, 2, "Paper", 3m),
            new LedgerAccountMapping(new LedgerAccountMappingValues(id, null, "OIC", "IFRS", "100", "Cash", MappingTypes.Direct, false, 100m, null, true)),
            ApprovalMatrixRule.ForCostCenter(id, id),
            new InvoiceMatchToleranceRule(new ToleranceRuleSettings("Default", ToleranceScopes.Tenant, null, null, null, 10, 1m, 2m, 3m, 4m, "EUR", true, null)),
            new LandedCost("LC-1", "freight", "value", 12.5m, "EUR", day),
            new Supplier(id, "S-1", "Acme"),
            new SupplierEvaluation(id, id, day, day.AddDays(30)),
        ];
    }
}
