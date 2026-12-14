// <copyright file="CrmEntityConfigurationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class CrmEntityConfigurationTests
{
    [Fact]
    public async Task Entities_MapToTheExpectedTablesAndColumns()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            Assert.Equal("contacts", Entity<Contact>(ctx).GetTableName());
            Assert.Equal("contact_addresses", Entity<ContactAddress>(ctx).GetTableName());
            Assert.Equal("contact_persons", Entity<ContactPerson>(ctx).GetTableName());
            Assert.Equal("portal_settings", Entity<PortalSetting>(ctx).GetTableName());
            Assert.Equal("vat_number", Entity<Contact>(ctx).FindProperty(nameof(Contact.VatNumber))!.GetColumnName());
            Assert.Equal("portal_slug", Entity<PortalSetting>(ctx).FindProperty(nameof(PortalSetting.PortalSlug))!.GetColumnName());
            Assert.Equal(2, Entity<Contact>(ctx).FindProperty(nameof(Contact.Country))!.GetMaxLength());
            Assert.False(Entity<Contact>(ctx).FindProperty(nameof(Contact.Type))!.IsNullable);
            Assert.Equal(Contact.CompanyNameMaxLength, Entity<Contact>(ctx).FindProperty(nameof(Contact.CompanyName))!.GetMaxLength());
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task ForeignKeys_FollowTheLaravelDeleteRules()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            Assert.Equal(DeleteBehavior.Cascade, Fk<Contact, Tenant>(ctx, nameof(Contact.TenantId)));
            Assert.Equal(DeleteBehavior.SetNull, Fk<Contact, PriceList>(ctx, nameof(Contact.PriceListId)));
            Assert.Equal(DeleteBehavior.SetNull, Fk<Contact, PaymentTerm>(ctx, nameof(Contact.PaymentTermId)));
            Assert.Equal(DeleteBehavior.Cascade, Fk<ContactAddress, Tenant>(ctx, nameof(ContactAddress.TenantId)));
            Assert.Equal(DeleteBehavior.Cascade, Fk<ContactAddress, Contact>(ctx, nameof(ContactAddress.ContactId)));
            Assert.Equal(DeleteBehavior.Cascade, Fk<ContactPerson, Tenant>(ctx, nameof(ContactPerson.TenantId)));
            Assert.Equal(DeleteBehavior.Cascade, Fk<ContactPerson, Contact>(ctx, nameof(ContactPerson.ContactId)));
            Assert.Equal(DeleteBehavior.Cascade, Fk<PortalSetting, Tenant>(ctx, nameof(PortalSetting.TenantId)));
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Indexes_CoverTheLookupColumns()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            string[][] contactIndexes =
            [
                [nameof(Contact.Country)],
                [nameof(Contact.Email)],
                [nameof(Contact.FiscalCode)],
                [nameof(Contact.Type)],
                [nameof(Contact.UidNumber)],
                [nameof(Contact.VatNumber)],
                [nameof(Contact.ParentId)],
                [nameof(Contact.TenantId), nameof(Contact.VatNumber)],
                [nameof(Contact.TenantId), nameof(Contact.UidNumber)],
                [nameof(Contact.TenantId), nameof(Contact.LastName)],
                [nameof(Contact.TenantId), nameof(Contact.CreatedAt)],
            ];
            foreach (var columns in contactIndexes)
            {
                Assert.NotNull(Index<Contact>(ctx, columns));
            }

            Assert.NotNull(Index<ContactAddress>(ctx, nameof(ContactAddress.ContactId), nameof(ContactAddress.Type)));
            Assert.NotNull(Index<ContactPerson>(ctx, nameof(ContactPerson.ContactId), nameof(ContactPerson.IsPrimary)));
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task PortalSettings_HaveFilteredUniqueIndexes()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            var tenant = Index<PortalSetting>(ctx, nameof(PortalSetting.TenantId))!;
            var slug = Index<PortalSetting>(ctx, nameof(PortalSetting.PortalSlug))!;
            var domain = Index<PortalSetting>(ctx, nameof(PortalSetting.CustomDomain))!;

            Assert.True(tenant.IsUnique);
            Assert.Equal("deleted_at IS NULL", tenant.GetFilter());
            Assert.True(slug.IsUnique);
            Assert.Equal("deleted_at IS NULL AND portal_slug IS NOT NULL", slug.GetFilter());
            Assert.True(domain.IsUnique);
            Assert.Equal("deleted_at IS NULL AND custom_domain IS NOT NULL", domain.GetFilter());
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task PortalSettings_AreOneRowPerTenant_AndAddressesAreGloballyUnique()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PortalSettings.Add(Portal(tenantA, "acme", "acme.example.com"));
            await ctx.SaveChangesAsync();
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PortalSettings.Add(Portal(tenantA, null, null));
            await ctx.SaveChangesAsync();
        }));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PortalSettings.Add(Portal(tenantB, "acme", null));
            await ctx.SaveChangesAsync();
        }));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PortalSettings.Add(Portal(tenantB, null, "acme.example.com"));
            await ctx.SaveChangesAsync();
        }));
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PortalSettings.Add(Portal(tenantB, null, null));
            await ctx.SaveChangesAsync();
        });
        var count = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.PortalSettings.IgnoreQueryFilters().CountAsync());

        Assert.Equal(2, count);
    }

    [Fact]
    public async Task PortalSettings_ASoftDeletedRowFreesItsAddress()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PortalSettings.Add(Portal(tenantA, "reusable", "reusable.example.com"));
            await ctx.SaveChangesAsync();
        });
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PortalSettings.Remove(await ctx.PortalSettings.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync());
            await ctx.SaveChangesAsync();
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.PortalSettings.Add(Portal(tenantB, "reusable", "reusable.example.com"));
            ctx.PortalSettings.Add(Portal(tenantA, null, null));
            await ctx.SaveChangesAsync();
        });
        var live = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.PortalSettings.IgnoreQueryFilters([QueryFilterNames.Tenant]).CountAsync());
        var all = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.PortalSettings.IgnoreQueryFilters().CountAsync());

        Assert.Equal(2, live);
        Assert.Equal(3, all);
    }

    [Fact]
    public async Task Contacts_AreFilteredByTenantAndSoftDeletion()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.Contacts.AddRange(NewContact(tenantA, "A one"), NewContact(tenantA, "A two"), NewContact(tenantB, "B one"));
            await ctx.SaveChangesAsync();
        });
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.Contacts.Remove(await ctx.Contacts.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(c => c.CompanyName == "A two"));
            await ctx.SaveChangesAsync();
        });

        var visibleA = await db.InTenantAsync(tenantA, (ctx, _) => ctx.Contacts.Select(c => c.CompanyName).ToListAsync());
        var visibleB = await db.InTenantAsync(tenantB, (ctx, _) => ctx.Contacts.Select(c => c.CompanyName).ToListAsync());
        var everything = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.Contacts.IgnoreQueryFilters().CountAsync());
        var deleted = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.Contacts.IgnoreQueryFilters().Where(c => c.DeletedAt != null).CountAsync());

        Assert.Equal(["A one"], visibleA);
        Assert.Equal(["B one"], visibleB);
        Assert.Equal(3, everything);
        Assert.Equal(1, deleted);
    }

    [Fact]
    public async Task Contacts_RoundTripTheirChildrenAndHierarchy()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, _) = await SeedTenantsAsync(db);
        var parentId = Guid.Empty;
        var childId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var parent = NewContact(tenantA, "Parent");
            ctx.Contacts.Add(parent);
            await ctx.SaveChangesAsync();
            parentId = parent.Id;
            var child = NewContact(tenantA, "Child");
            child.SetParent(parentId, "branch");
            ctx.Contacts.Add(child);
            await ctx.SaveChangesAsync();
            childId = child.Id;
            var address = new ContactAddress(childId, "Via Roma", "6900", "Lugano", "CH");
            address.AssignTenant(tenantA);
            var person = new ContactPerson(childId, "Rossi");
            person.AssignTenant(tenantA);
            ctx.ContactAddresses.Add(address);
            ctx.ContactPersons.Add(person);
            await ctx.SaveChangesAsync();
        });

        var result = await db.InTenantAsync(tenantA, async (ctx, _) => new
        {
            Parent = await ctx.Contacts.Where(c => c.Id == childId).Select(c => c.ParentId).SingleAsync(),
            Addresses = await ctx.ContactAddresses.CountAsync(a => a.ContactId == childId),
            Persons = await ctx.ContactPersons.CountAsync(p => p.ContactId == childId),
        });

        Assert.Equal(parentId, result.Parent);
        Assert.Equal(1, result.Addresses);
        Assert.Equal(1, result.Persons);
    }

    private static IEntityType Entity<T>(DbContext context) => context.Model.FindEntityType(typeof(T))!;

    private static DeleteBehavior Fk<TDependent, TPrincipal>(DbContext context, string property) =>
        Entity<TDependent>(context).GetForeignKeys()
            .Single(k => k.PrincipalEntityType.ClrType == typeof(TPrincipal) && string.Equals(k.Properties.Single().Name, property, StringComparison.Ordinal))
            .DeleteBehavior;

    private static IIndex? Index<T>(DbContext context, params string[] properties) =>
        Entity<T>(context).GetIndexes().SingleOrDefault(i => i.Properties.Select(p => p.Name).SequenceEqual(properties, StringComparer.Ordinal));

    private static PortalSetting Portal(Guid tenant, string? slug, string? domain)
    {
        var setting = new PortalSetting();
        setting.AssignTenant(tenant);
        setting.SetAddress(slug, domain);
        return setting;
    }

    private static Contact NewContact(Guid tenant, string name)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, name, null, null);
        contact.AssignTenant(tenant);
        return contact;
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
}
