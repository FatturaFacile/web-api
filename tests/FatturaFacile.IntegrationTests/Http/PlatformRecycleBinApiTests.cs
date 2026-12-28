// <copyright file="PlatformRecycleBinApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The recycle bin over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class PlatformRecycleBinApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/platform/recycle-bin";

    /// <summary>Deleted records are listed, restored and destroyed by administrators of their company only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DeletedRecords_AreRestoredAndPurged()
    {
        var world = await factory.SeedCatalogWorldAsync("Recycle");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "recycle-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var anonymous = factory.CreateClient();
        var (loose, billed, invoice) = await factory.InGlobalScopeAsync(async context =>
        {
            var free = Contact(world.Tenant, "Loose AG");
            var used = Contact(world.Tenant, "Billed AG");
            var bill = new Invoice(used.Id, "RB-1", InvoiceTypes.Standard, new DateOnly(2026, 1, 1), "CHF");
            bill.AssignTenant(world.Tenant);
            context.AddRange(free, used, bill);
            _ = await context.SaveChangesAsync();
            context.RemoveRange(free, used, bill);
            _ = await context.SaveChangesAsync();
            return (free.Id, used.Id, bill.Id);
        });

        using var unauthenticated = await anonymous.GetAsync(new Uri($"{Root}/types", UriKind.Relative));
        using var forbidden = await reader.GetAtAsync($"{Root}/types");
        using var types = await owner.GetAtAsync($"{Root}/types");
        using var unknownType = await owner.GetAtAsync($"{Root}?type=users");
        using var listed = await owner.GetAtAsync($"{Root}?type=contacts&per_page=1");
        using var elsewhere = await foreign.GetAtAsync($"{Root}?type=contacts");
        using var foreignRestore = await foreign.PostJsonAsync($"{Root}/contacts/{loose}/restore", new { });
        using var foreignPurge = await foreign.DeleteAtAsync($"{Root}/contacts/{loose}");
        using var unknownRecord = await owner.DeleteAtAsync($"{Root}/users/{loose}");
        using var inUse = await owner.DeleteAtAsync($"{Root}/contacts/{billed}");
        using var retained = await owner.DeleteAtAsync($"{Root}/invoices/{invoice}");
        using var purged = await owner.DeleteAtAsync($"{Root}/contacts/{loose}");
        using var again = await owner.DeleteAtAsync($"{Root}/contacts/{loose}");
        using var restored = await owner.PostJsonAsync($"{Root}/contacts/{billed}/restore", new { });
        using var notDeleted = await owner.PostJsonAsync($"{Root}/contacts/{billed}/restore", new { });
        var left = await factory.InGlobalScopeAsync(context => context.Set<Contact>().IgnoreQueryFilters().Where(c => c.TenantId == world.Tenant).Select(c => c.Id).ToListAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(2, (await types.DataAsync()).EnumerateArray().First(t => string.Equals(t.GetProperty("type").GetString(), "contacts", StringComparison.Ordinal)).GetProperty("count").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await elsewhere.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignRestore.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPurge.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownRecord.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inUse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, retained.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, purged.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notDeleted.StatusCode);
        Assert.Equal(billed, Assert.Single(left));
    }

    private static Contact Contact(Guid tenant, string name)
    {
        var row = new Contact(ContactTypes.Customer, "CH");
        row.SetLegalProfile(legalType: null, name, firstName: null, lastName: null);
        row.AssignTenant(tenant);
        return row;
    }
}
