// <copyright file="AlertContactTargetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AlertContactTargetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = "/api/v1/alerts";

    [Fact]
    public async Task ExistingContact_CanBeTargeted()
    {
        var world = await factory.SeedCatalogWorldAsync("AlertContact");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contact = await factory.AddContactAsync(world.Tenant, "Target");

        using var response = await http.PostAsJsonAsync(Path, new { title = "Call back", alertable_type = "contact", alertable_id = contact });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(contact.ToString(), (await response.DataAsync()).GetProperty("alertable_id").GetString());
    }

    [Fact]
    public async Task UnknownOrForeignContact_IsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("AlertContactBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign target");

        using var unknown = await http.PostAsJsonAsync(Path, new { title = "Ghost", alertable_type = "contact", alertable_id = Guid.CreateVersion7() });
        using var other = await http.PostAsJsonAsync(Path, new { title = "Other tenant", alertable_type = "contact", alertable_id = foreign });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task NonContactAlias_IsAcceptedWithoutALookup()
    {
        var world = await factory.SeedCatalogWorldAsync("AlertAlias");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Path, new { title = "Invoice note", alertable_type = "invoice", alertable_id = Guid.CreateVersion7() });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
