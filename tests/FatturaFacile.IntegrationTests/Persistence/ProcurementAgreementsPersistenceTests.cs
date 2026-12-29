// <copyright file="ProcurementAgreementsPersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class ProcurementAgreementsPersistenceTests
{
    [Fact]
    public async Task Entities_MapToTheExpectedTables()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            Assert.Equal("supplier_catalogs", ctx.Model.FindEntityType(typeof(SupplierCatalog))!.GetTableName());
            Assert.Equal("supplier_price_lists", ctx.Model.FindEntityType(typeof(SupplierPriceList))!.GetTableName());
            Assert.Equal("supplier_contracts", ctx.Model.FindEntityType(typeof(SupplierContract))!.GetTableName());
            Assert.Equal("supplier_contract_lines", ctx.Model.FindEntityType(typeof(SupplierContractLine))!.GetTableName());
            Assert.Equal("approval_matrixes", ctx.Model.FindEntityType(typeof(ApprovalMatrix))!.GetTableName());
            Assert.Equal("approval_matrix_rules", ctx.Model.FindEntityType(typeof(ApprovalMatrixRule))!.GetTableName());
            Assert.Equal("approval_matrix_tiers", ctx.Model.FindEntityType(typeof(ApprovalMatrixTier))!.GetTableName());
            Assert.Null(ctx.Model.FindEntityType(typeof(SupplierContractLine))!.FindProperty(nameof(SupplierContractLine.RemainingQuantity)));
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Catalogs_AndPrices_RoundTripWithTheirDefaults()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, supplier) = await SeedSupplierAsync(db);
        var catalogId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var catalog = new SupplierCatalog(supplier, "PN-1", "Bolt");
            catalog.AssignTenant(tenant);
            ctx.Set<SupplierCatalog>().Add(catalog);
            var price = new SupplierPriceList(catalog.Id, "EUR", 10m, 1.2345m, new DateOnly(2026, 1, 1), null);
            price.AssignTenant(tenant);
            ctx.Set<SupplierPriceList>().Add(price);
            await ctx.SaveChangesAsync();
            catalogId = catalog.Id;
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var catalog = await ctx.Set<SupplierCatalog>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(c => c.Id == catalogId);
            var price = await ctx.Set<SupplierPriceList>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(p => p.SupplierCatalogId == catalogId);

            Assert.Equal(("PCE", 7, true, tenant), (catalog.Uom, catalog.LeadTimeDays, catalog.IsActive, catalog.TenantId));
            Assert.Equal((1.2345m, 10m, null), (price.UnitPrice, price.MinQuantity, price.ValidTo));
        });
    }

    [Fact]
    public async Task Contracts_AndLines_RoundTripAndComputeTheRemainingQuantity()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, supplier) = await SeedSupplierAsync(db);
        var contractId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var contract = new SupplierContract(supplier, "C-1", "Master", SupplierContractTypes.Framework, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
            contract.AssignTenant(tenant);
            contract.SetAmounts(1000m, 10.5m, 100m);
            ctx.Set<SupplierContract>().Add(contract);
            var line = new SupplierContractLine(contract.Id, "Bolts", 1.5m, new DateOnly(2026, 1, 1));
            line.AssignTenant(tenant);
            line.SetCommittedQuantity(100m);
            line.Release(30m);
            ctx.Set<SupplierContractLine>().Add(line);
            await ctx.SaveChangesAsync();
            contractId = contract.Id;
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var contract = await ctx.Set<SupplierContract>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(c => c.Id == contractId);
            var line = await ctx.Set<SupplierContractLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(l => l.SupplierContractId == contractId);

            Assert.Equal((1000m, 10.5m, 100m, "draft", false), (contract.TotalCommittedAmount, contract.ConsumedAmount, contract.MinimumSpendAmount, contract.Status, contract.IsLocked));
            Assert.Equal((100m, 30m, 70m), (line.CommittedQuantity, line.ReleasedQuantity, line.RemainingQuantity));
        });
    }

    [Fact]
    public async Task Matrices_KeepTheirRulesAndTiersAndAreSoftDeleted()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, _) = await SeedSupplierAsync(db);
        var costCenter = Guid.CreateVersion7();
        var matrixId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var matrix = new ApprovalMatrix("PO-1", "Spend", ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PurchaseOrder));
            matrix.AssignTenant(tenant);
            ctx.Set<ApprovalMatrix>().Add(matrix);
            var rule = ApprovalMatrixRule.ForCostCenter(matrix.Id, costCenter);
            rule.AssignTenant(tenant);
            ctx.Set<ApprovalMatrixRule>().Add(rule);
            var tier = new ApprovalMatrixTier(matrix.Id, 1, ApproverTypes.Role, "admin");
            tier.AssignTenant(tenant);
            tier.SetThresholds(0m, 1000.5m, "chf");
            ctx.Set<ApprovalMatrixTier>().Add(tier);
            await ctx.SaveChangesAsync();
            matrixId = matrix.Id;
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var rule = await ctx.Set<ApprovalMatrixRule>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(r => r.ApprovalMatrixId == matrixId);
            var tier = await ctx.Set<ApprovalMatrixTier>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(t => t.ApprovalMatrixId == matrixId);
            Assert.Equal((costCenter, "cost_center_id", "="), (rule.CostCenterId, rule.FieldName, rule.Operator));
            Assert.Equal((1000.5m, "CHF", "and_parallel", true), (tier.ThresholdMax, tier.Currency, tier.ApprovalType, tier.ThresholdMinInclusive));

            var matrix = await ctx.Set<ApprovalMatrix>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(m => m.Id == matrixId);
            Assert.Equal((100, true), (matrix.Priority, matrix.IsActive));
            ctx.Set<ApprovalMatrix>().Remove(matrix);
            await ctx.SaveChangesAsync();
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            Assert.False(await ctx.Set<ApprovalMatrix>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AnyAsync(m => m.Id == matrixId));
            Assert.True(await ctx.Set<ApprovalMatrix>().IgnoreQueryFilters().AnyAsync(m => m.Id == matrixId && m.DeletedAt != null));
        });
    }

    private static async Task<(Guid Tenant, Guid Supplier)> SeedSupplierAsync(SqliteTestDatabase db)
    {
        var tenant = Guid.Empty;
        var supplier = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx)).Id;
            var contact = new Contact(ContactTypes.Supplier, "CH");
            contact.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
            contact.AssignTenant(tenant);
            ctx.Contacts.Add(contact);
            var row = new Supplier(contact.Id, "S-1", "Acme");
            row.AssignTenant(tenant);
            ctx.Set<Supplier>().Add(row);
            await ctx.SaveChangesAsync();
            supplier = row.Id;
        });
        return (tenant, supplier);
    }
}
