// <copyright file="CatalogEntityConfigurationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class CatalogEntityConfigurationTests
{
    [Fact]
    public async Task Brands_AreUniquePerTenant_AndTheNameIsReusableAfterASoftDelete()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.ProductBrands.Add(Brand("Acme", tenantA));
            ctx.ProductBrands.Add(Brand("Acme", tenantB));
            await ctx.SaveChangesAsync();
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.ProductBrands.Add(Brand("Acme", tenantA));
            await ctx.SaveChangesAsync();
        }));
        await db.InGlobalScopeAsync(async ctx =>
        {
            var existing = await ctx.ProductBrands.IgnoreQueryFilters().SingleAsync(b => b.TenantId == tenantA && b.Name == "Acme");
            ctx.ProductBrands.Remove(existing);
            await ctx.SaveChangesAsync();
            ctx.ProductBrands.Add(Brand("Acme", tenantA));
            await ctx.SaveChangesAsync();
        });
        var all = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.ProductBrands.IgnoreQueryFilters().CountAsync(b => b.Name == "Acme"));

        Assert.Equal(3, all);
    }

    [Fact]
    public async Task Categories_AreUniquePerTenant_AndKeepTheirParent()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);
        var parentId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var parent = Category("Parent", tenantA);
            ctx.ProductCategories.AddRange(parent, Category("Parent", tenantB));
            await ctx.SaveChangesAsync();
            parentId = parent.Id;
            var child = Category("Child", tenantA);
            child.MoveUnder(parentId);
            ctx.ProductCategories.Add(child);
            await ctx.SaveChangesAsync();
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.ProductCategories.Add(Category("Child", tenantA));
            await ctx.SaveChangesAsync();
        }));
        var childParent = await db.InTenantAsync.IgnoreQueryFilters()(tenantA, (ctx, _) => ctx.ProductCategories.Where(c => c.Name == "Child").Select(c => c.ParentId).SingleAsync());

        Assert.Equal(parentId, childParent);
    }

    [Fact]
    public async Task Units_AndPaymentTerms_HaveUniqueCodesPerTenant()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.UnitsOfMeasure.AddRange(Unit("KG", tenantA), Unit("KG", tenantB));
            ctx.PaymentTerms.AddRange(Term("NET30", tenantA), Term("NET30", tenantB));
            await ctx.SaveChangesAsync();
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.UnitsOfMeasure.Add(Unit("KG", tenantA));
            await ctx.SaveChangesAsync();
        }));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PaymentTerms.Add(Term("NET30", tenantA));
            await ctx.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task PriceLists_HaveUniqueNamesAndCodesPerTenant_AndCodelessListsDoNotCollide()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PriceLists.AddRange(List("Retail", tenantA, "RT"), List("Retail", tenantB, "RT"), List("No code 1", tenantA, code: null), List("No code 2", tenantA, code: null));
            await ctx.SaveChangesAsync();
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PriceLists.Add(List("Retail", tenantA, "OTHER"));
            await ctx.SaveChangesAsync();
        }));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PriceLists.Add(List("Different", tenantA, "RT"));
            await ctx.SaveChangesAsync();
        }));
        var count = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.PriceLists.IgnoreQueryFilters().CountAsync());

        Assert.Equal(4, count);
    }

    [Fact]
    public async Task SharedReferenceData_HasUniqueCodesAmongAllRows_AndFreesThemOnDelete()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.CustomsTaricCodes.Add(new CustomsTaricCode("850440"));
            ctx.FreeTradeAgreements.Add(new FreeTradeAgreement("EU-CH"));
            await ctx.SaveChangesAsync();
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.CustomsTaricCodes.Add(new CustomsTaricCode("850440"));
            await ctx.SaveChangesAsync();
        }));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.FreeTradeAgreements.Add(new FreeTradeAgreement("EU-CH"));
            await ctx.SaveChangesAsync();
        }));
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.CustomsTaricCodes.Remove(await ctx.CustomsTaricCodes.SingleAsync(c => c.Code == "850440"));
            ctx.FreeTradeAgreements.Remove(await ctx.FreeTradeAgreements.SingleAsync(a => a.Code == "EU-CH"));
            await ctx.SaveChangesAsync();
            ctx.CustomsTaricCodes.Add(new CustomsTaricCode("850440"));
            ctx.FreeTradeAgreements.Add(new FreeTradeAgreement("EU-CH"));
            await ctx.SaveChangesAsync();
        });
    }

    [Fact]
    public async Task TheLocaleMapsAndListsOfAnAgreement_RoundTripAndAreChangeTracked()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var id = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var agreement = new FreeTradeAgreement("EU-CH");
            agreement.Rename(new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = "Accordo", ["en"] = "Agreement", ["de"] = null });
            agreement.SetPartnerCountries(["CH", "IT", "DE"]);
            agreement.SetProofTypes(["EUR.1", "Origin declaration"]);
            agreement.SetThresholds(6000.5m, 6500m);
            agreement.SetExporterSupport(approvedExporter: true, rex: false);
            agreement.SetDeclarationTemplates(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Origin" });
            agreement.SetDeclarationTemplatesNoAuth(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "No auth" });
            agreement.SetNotes("  notes ");
            ctx.FreeTradeAgreements.Add(agreement);
            await ctx.SaveChangesAsync();
            id = agreement.Id;
        });

        var loaded = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.FreeTradeAgreements.SingleAsync(a => a.Id == id));
        await db.InGlobalScopeAsync(async ctx =>
        {
            var agreement = await ctx.FreeTradeAgreements.SingleAsync(a => a.Id == id);
            agreement.SetPartnerCountries(["CH", "FR"]);
            agreement.Rename(new Dictionary<string, string?>(StringComparer.Ordinal) { ["fr"] = "Accord" });
            Assert.Equal(1, await ctx.SaveChangesAsync());
        });
        var changed = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.FreeTradeAgreements.SingleAsync(a => a.Id == id));

        Assert.Equal(["en", "it"], loaded.Name.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("Accordo", loaded.Name["IT"]);
        Assert.Equal(["CH", "IT", "DE"], loaded.PartnerCountries);
        Assert.Equal(["EUR.1", "Origin declaration"], loaded.ProofTypes);
        Assert.Equal(6000.5m, loaded.ValueThresholdEur);
        Assert.Equal(6500m, loaded.ValueThresholdChf);
        Assert.True(loaded.SupportsApprovedExporter);
        Assert.False(loaded.SupportsRex);
        Assert.Equal("Origin", loaded.DeclarationTemplates["EN"]);
        Assert.Equal("No auth", loaded.DeclarationTemplatesNoAuth["en"]);
        Assert.Equal("notes", loaded.Notes);
        Assert.Equal(["CH", "FR"], changed.PartnerCountries);
        Assert.Equal(["fr"], changed.Name.Keys);
    }

    [Fact]
    public async Task PaymentTermsAndPriceLists_RoundTripTheirDecimalsAndDates()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, _) = await SeedTenantsAsync(db);
        var termId = Guid.Empty;
        var listId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var term = Term("NET60", tenant);
            term.ChangeDays(60);
            term.SetEndOfMonth(endOfMonth: true);
            term.SetDiscount(2.5m, 10);
            term.SetSdiTermsCode("TP01");
            var list = List("Seasonal", tenant, "SEA");
            var parent = List("Base", tenant, code: null);
            list.SetValidity(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31));
            list.SetParent(parent.Id, 12.345m);
            list.SetChannel(PriceListChannels.Ecommerce);
            list.SetRoundingMode(PriceRoundingModes.Swiss005);
            list.SetPriority(-7);
            ctx.PaymentTerms.Add(term);
            ctx.PaymentTermInstallments.Add(new PaymentTermInstallment(term.Id, tenant, 1, 33.33m, 30));
            ctx.PriceLists.AddRange(parent, list);
            var item = new PriceListItem(list.Id, tenant, Guid.CreateVersion7(), 12.3456m);
            item.SetQuantityRange(2.5m, 9.75m);
            item.SetDiscount("10+5", DiscountModes.Additive);
            item.SetValidity(new DateOnly(2026, 3, 5), new DateOnly(2026, 3, 6));
            ctx.PriceListItems.Add(item);
            await ctx.SaveChangesAsync();
            termId = term.Id;
            listId = list.Id;
        });

        var term = await db.InTenantAsync(tenant, (ctx, _) => ctx.PaymentTerms.SingleAsync(t => t.Id == termId));
        var installment = await db.InTenantAsync(tenant, (ctx, _) => ctx.PaymentTermInstallments.SingleAsync(i => i.PaymentTermId == termId));
        var list = await db.InTenantAsync(tenant, (ctx, _) => ctx.PriceLists.SingleAsync(l => l.Id == listId));
        var item = await db.InTenantAsync(tenant, (ctx, _) => ctx.PriceListItems.SingleAsync(i => i.PriceListId == listId));

        Assert.Equal(60, term.Days);
        Assert.True(term.EndOfMonth);
        Assert.Equal(2.5m, term.DiscountPercent);
        Assert.Equal(10, term.DiscountDays);
        Assert.Equal("TP01", term.SdiTermsCode);
        Assert.Equal(1, installment.Sequence);
        Assert.Equal(33.33m, installment.Percent);
        Assert.Equal(30, installment.Days);
        Assert.Equal(new DateOnly(2026, 3, 1), list.ValidFrom);
        Assert.Equal(new DateOnly(2026, 3, 31), list.ValidTo);
        Assert.Equal(12.345m, list.PriceAdjustmentPercent);
        Assert.Equal("ECOMMERCE", list.Channel);
        Assert.Equal("SWISS_005", list.RoundingMode);
        Assert.Equal(-7, list.Priority);
        Assert.Equal("SEA", list.Code);
        Assert.Equal(12.3456m, item.Price);
        Assert.Equal(2.5m, item.MinQuantity);
        Assert.Equal(9.75m, item.MaxQuantity);
        Assert.Equal("10+5", item.DiscountCascade);
        Assert.Equal("ADDITIVE", item.DiscountMode);
        Assert.Equal(new DateOnly(2026, 3, 5), item.ValidFrom);
        Assert.Equal(new DateOnly(2026, 3, 6), item.ValidTo);
    }

    [Fact]
    public async Task TenantFilters_ShowSharedUnitsAndTermsToEveryTenant_ButBrandsOnlyToTheirOwner()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.UnitsOfMeasure.AddRange(Unit("PCS", tenant: null), Unit("OWN", tenantA), Unit("FOREIGN", tenantB));
            ctx.PaymentTerms.AddRange(Term("SHARED", tenant: null), Term("MINE", tenantA));
            ctx.ProductBrands.AddRange(Brand("Mine", tenantA), Brand("Theirs", tenantB));
            ctx.CustomsTaricCodes.Add(new CustomsTaricCode("850440"));
            ctx.FreeTradeAgreements.Add(new FreeTradeAgreement("EU-CH"));
            await ctx.SaveChangesAsync();
        });

        var unitsA = await db.InTenantAsync.IgnoreQueryFilters()(tenantA, (ctx, _) => ctx.UnitsOfMeasure.OrderBy(u => u.Code).Select(u => u.Code).ToListAsync());
        var unitsNone = await db.InTenantAsync.IgnoreQueryFilters()(tenantId: null, (ctx, _) => ctx.UnitsOfMeasure.Select(u => u.Code).ToListAsync());
        var termsB = await db.InTenantAsync.IgnoreQueryFilters()(tenantB, (ctx, _) => ctx.PaymentTerms.Select(t => t.Code).ToListAsync());
        var brandsA = await db.InTenantAsync(tenantA, (ctx, _) => ctx.ProductBrands.Select(b => b.Name).ToListAsync());
        var brandsNone = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.ProductBrands.CountAsync());
        var taricB = await db.InTenantAsync(tenantB, (ctx, _) => ctx.CustomsTaricCodes.CountAsync(c => c.Code == "850440"));
        var ftaNone = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.FreeTradeAgreements.CountAsync(a => a.Code == "EU-CH"));

        Assert.Equal(["OWN", "PCS"], unitsA);
        Assert.Equal(["PCS"], unitsNone);
        Assert.Equal(["SHARED"], termsB);
        Assert.Equal(["Mine"], brandsA);
        Assert.Equal(0, brandsNone);
        Assert.Equal(1, taricB);
        Assert.Equal(1, ftaNone);
    }

    [Fact]
    public async Task TenantStamping_StampsNewTenantRows_RejectsEditsOfSharedUnits_AndLeavesReferenceDataOpen()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, _) = await SeedTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.UnitsOfMeasure.Add(Unit("PCS", tenant: null));
            ctx.CustomsTaricCodes.Add(new CustomsTaricCode("850440"));
            await ctx.SaveChangesAsync();
        });

        var stamped = await db.InTenantAsync(tenant, async (ctx, _) =>
        {
            var brand = new ProductBrand("Stamped");
            var unit = new UnitOfMeasure("OWN", "Own unit");
            ctx.ProductBrands.Add(brand);
            ctx.UnitsOfMeasure.Add(unit);
            await ctx.SaveChangesAsync();
            return (brand.TenantId, unit.TenantId);
        });
        var rejected = await Assert.ThrowsAsync<ForbiddenAccessException>(() => db.InTenantAsync(tenant, async (ctx, _) =>
        {
            var shared = await ctx.UnitsOfMeasure.SingleAsync(u => u.Code == "PCS");
            shared.Rename("Changed");
            return await ctx.SaveChangesAsync();
        }));
        var edited = await db.InTenantAsync(tenant, async (ctx, _) =>
        {
            var code = await ctx.CustomsTaricCodes.SingleAsync(c => c.Code == "850440");
            code.SetDutyRateNotes("edited by a tenant user");
            return await ctx.SaveChangesAsync();
        });

        Assert.Equal(tenant, stamped.Item1);
        Assert.Equal(tenant, stamped.Item2);
        Assert.Equal("global_record_read_only", rejected.Code);
        Assert.Equal(1, edited);
    }

    private static async Task<(Guid TenantA, Guid TenantB)> SeedTenantsAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
        });
        return (tenantA, tenantB);
    }

    private static ProductBrand Brand(string name, Guid tenant)
    {
        var brand = new ProductBrand(name);
        brand.AssignTenant(tenant);
        return brand;
    }

    private static ProductCategory Category(string name, Guid tenant)
    {
        var category = new ProductCategory(name);
        category.AssignTenant(tenant);
        return category;
    }

    private static UnitOfMeasure Unit(string code, Guid? tenant)
    {
        var unit = new UnitOfMeasure(code, code + " unit");
        unit.AssignTenant(tenant);
        return unit;
    }

    private static PaymentTerm Term(string code, Guid? tenant)
    {
        var term = new PaymentTerm(code, code + " term");
        term.AssignTenant(tenant);
        return term;
    }

    private static PriceList List(string name, Guid tenant, string? code)
    {
        var list = new PriceList(name, "CHF");
        list.AssignTenant(tenant);
        list.SetCode(code);
        return list;
    }
}
