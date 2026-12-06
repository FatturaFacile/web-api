// <copyright file="DeclarationsOfIntentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DeclarationsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DeclarationsOfIntentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Crud_StoresReadsUpdatesAndDeletesADeclaration()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiCrud");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var store = await client.PostAsJsonAsync(Root, Body(contact));
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        using var show = await client.GetAtAsync($"{Root}/{created.Id()}");
        using var list = await client.GetAtAsync(Root);
        using var put = await client.PutAsJsonAsync($"{Root}/{created.Id()}", Body(contact, direction: "issued", plafond: 20000m));
        var updated = (await put.ReadJsonAsync()).GetProperty("data");
        using var delete = await client.DeleteAtAsync($"{Root}/{created.Id()}");
        using var gone = await client.GetAtAsync($"{Root}/{created.Id()}");

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.Equal(("received", "12345678901234567-000001", 2026), (created.GetProperty("direction").GetString(), created.GetProperty("protocol_number").GetString(), created.GetProperty("year").GetInt32()));
        Assert.Equal(("10000.00", "0.00", "10000.00"), (created.GetProperty("plafond_amount").GetString(), created.GetProperty("consumed_amount").GetString(), created.GetProperty("residual_amount").GetString()));
        Assert.Equal("2026-01-10", created.GetProperty("receipt_date").GetString());
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal([created.Id()], (await list.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(("issued", "20000.00"), (updated.GetProperty("direction").GetString(), updated.GetProperty("plafond_amount").GetString()));
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersByContactDirectionAndYear()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiFilters");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateAsync(Root, Body(acme, "12345678901234567-000001"));
        var second = await client.CreateAsync(Root, Body(beta, "12345678901234567-000002", "issued", 2027));

        using var byContact = await client.GetAtAsync($"{Root}?contact_id={acme}");
        using var byDirection = await client.GetAtAsync($"{Root}?direction=issued");
        using var byYear = await client.GetAtAsync($"{Root}?year=2026");
        using var badDirection = await client.GetAtAsync($"{Root}?direction=x");
        using var badYear = await client.GetAtAsync($"{Root}?year=abc");
        using var values = await client.GetAtAsync($"{Root}?grid_values=direction");

        Assert.Equal([first.Id()], (await byContact.ReadJsonAsync()).Strings("id"));
        Assert.Equal([second.Id()], (await byDirection.ReadJsonAsync()).Strings("id"));
        Assert.Equal([first.Id()], (await byYear.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDirection.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Summary_TotalsTheYearPerDirection()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiSummary");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var consumed = await client.CreateAsync(Root, Body(contact, "12345678901234567-000001", plafond: 5000m));
        _ = await client.CreateAsync(Root, Body(contact, "12345678901234567-000002", "issued", plafond: 700m));
        _ = await client.CreateAsync(Root, Body(contact, "12345678901234567-000003", year: 2025));
        await factory.ConsumeAsync(consumed.Id(), 1250m);

        using var summary = await client.GetAtAsync($"{Root}/summary?year=2026");
        var data = (await summary.ReadJsonAsync()).GetProperty("data");
        using var missing = await client.GetAtAsync($"{Root}/summary");
        using var invalid = await client.GetAtAsync($"{Root}/summary?year=1999");

        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
        var received = data.GetProperty("received");
        Assert.Equal((1, "5000.00", "1250.00", "3750.00"), (received.GetProperty("count").GetInt32(), received.GetProperty("plafond_amount").GetString(), received.GetProperty("consumed_amount").GetString(), received.GetProperty("residual_amount").GetString()));
        Assert.Equal(1, data.GetProperty("issued").GetProperty("count").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Root, Body(contact));

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var duplicate = await client.PostAsJsonAsync(Root, Body(contact));
        using var protocol = await client.PostAsJsonAsync(Root, Body(contact, "not-a-protocol"));
        using var direction = await client.PostAsJsonAsync(Root, Body(contact, "12345678901234567-000002", "sideways"));
        using var unknownContact = await client.PostAsJsonAsync(Root, Body(Guid.CreateVersion7(), "12345678901234567-000003"));
        using var plafond = await client.PostAsJsonAsync(Root, Body(contact, "12345678901234567-000004", plafond: 0m));
        using var year = await client.PostAsJsonAsync(Root, Body(contact, "12345678901234567-000005", year: 1999));
        using var period = await client.PostAsJsonAsync(Root, new { contact_id = contact, protocol_number = "12345678901234567-000006", receipt_date = "2026-01-10", year = 2026, plafond_amount = 10, valid_from = "2026-06-01", valid_to = "2026-05-01" });
        using var malformed = await client.PostAsJsonAsync(Root, new { contact_id = contact, protocol_number = "12345678901234567-000007", receipt_date = "not a date", year = "abc", plafond_amount = "abc", valid_from = "2026-01-01", valid_to = "2026-12-31" });

        foreach (var response in new[] { empty, duplicate, protocol, direction, unknownContact, plafond, year, period, malformed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyBody = await empty.ReadJsonAsync();
        foreach (var field in new[] { "contact_id", "protocol_number", "receipt_date", "year", "plafond_amount", "valid_from", "valid_to" })
        {
            Assert.True(emptyBody.HasError(field), field);
        }

        Assert.True((await duplicate.ReadJsonAsync()).HasError("protocol_number"));
        Assert.True((await protocol.ReadJsonAsync()).HasError("protocol_number"));
        Assert.True((await direction.ReadJsonAsync()).HasError("direction"));
        Assert.True((await unknownContact.ReadJsonAsync()).HasError("contact_id"));
        Assert.True((await plafond.ReadJsonAsync()).HasError("plafond_amount"));
        Assert.True((await year.ReadJsonAsync()).HasError("year"));
        Assert.True((await period.ReadJsonAsync()).HasError("valid_to"));
        var malformedBody = await malformed.ReadJsonAsync();
        Assert.True(malformedBody.HasError("receipt_date") && malformedBody.HasError("year") && malformedBody.HasError("plafond_amount"));
    }

    [Fact]
    public async Task ConsumedDeclaration_CannotBeDeletedNorLoweredBelowItsConsumption()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiConsumed");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(Root, Body(contact, plafond: 1000m));
        await factory.ConsumeAsync(declaration.Id(), 600m);

        using var lower = await client.PutAsJsonAsync($"{Root}/{declaration.Id()}", Body(contact, plafond: 500m));
        using var delete = await client.DeleteAtAsync($"{Root}/{declaration.Id()}");
        using var raise = await client.PutAsJsonAsync($"{Root}/{declaration.Id()}", Body(contact, plafond: 2000m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, lower.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, delete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, raise.StatusCode);
        Assert.Equal("1400.00", (await raise.ReadJsonAsync()).GetProperty("data").GetProperty("residual_amount").GetString());
    }

    [Fact]
    public async Task UnknownDeclaration_IsNotFound_AndAnotherTenantsDeclarationIsHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("DoiTenancy");
        var other = await factory.SeedCatalogWorldAsync("DoiTenancyOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherClient.CreateAsync(Root, Body(foreignContact));
        var unknown = Guid.CreateVersion7();

        using var show = await client.GetAtAsync($"{Root}/{foreign.Id()}");
        using var put = await client.PutAsJsonAsync($"{Root}/{foreign.Id()}", Body(contact));
        using var delete = await client.DeleteAtAsync($"{Root}/{foreign.Id()}");
        using var showUnknown = await client.GetAtAsync($"{Root}/{unknown}");
        using var putUnknown = await client.PutAsJsonAsync($"{Root}/{unknown}", Body(contact));
        using var deleteUnknown = await client.DeleteAtAsync($"{Root}/{unknown}");
        using var list = await client.GetAtAsync(Root);
        using var sameProtocol = await client.PostAsJsonAsync(Root, Body(contact));

        foreach (var response in new[] { show, put, delete, showUnknown, putUnknown, deleteUnknown })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Empty((await list.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.Created, sameProtocol.StatusCode);
    }
}
