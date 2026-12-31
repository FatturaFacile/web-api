// <copyright file="PublicApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The public API: keys, scopes, tenant isolation, drafts and their posting.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PublicApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = IntegrationsTestSupport.Public;

    /// <summary>A draft is created, read back only by its tenant and numbered when posted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Invoices_DraftIsIsolatedAndNumberedWhenPosted()
    {
        var world = await factory.SeedCatalogWorldAsync("PubInv");

        // The API bills in EUR when the body names no currency: without a rate it can only be posted by an EUR company
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var (_, strangerEmail) = await factory.AddMemberAsync(world.Foreign, "PubStranger", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(strangerEmail);
        var mine = (await owner.CreateKeyAsync(ApiKeyScopes.InvoicesWrite)).GetProperty("token").GetString();
        var theirs = (await stranger.CreateKeyAsync(ApiKeyScopes.InvoicesWrite)).GetProperty("token").GetString();
        var client = await factory.AddClientAsync(world.Tenant, "Mine Srl");
        var body = new { client_id = client, lines = new[] { new { description = "Service", quantity = 2m, unit_price = 50m, tax_rate = 22m } } };

        using var draftResponse = await factory.WithKeyAsync(mine, $"{Root}/invoices", body);
        var draft = await draftResponse.DataAsync(HttpStatusCode.Created);
        var id = draft.GetProperty("id").GetGuid();
        using var listedResponse = await factory.WithKeyAsync(mine, $"{Root}/invoices?status=draft&number=draft&client_id={client}");
        var listed = await listedResponse.DataAsync();
        using var shownResponse = await factory.WithKeyAsync(mine, $"{Root}/invoices/{id}");
        var shown = await shownResponse.DataAsync();
        using var foreignListResponse = await factory.WithKeyAsync(theirs, $"{Root}/invoices");
        var foreignList = await foreignListResponse.DataAsync();
        using var foreignShow = await factory.WithKeyAsync(theirs, $"{Root}/invoices/{id}");
        using var foreignClient = await factory.WithKeyAsync(theirs, $"{Root}/invoices", body);
        using var badFilter = await factory.WithKeyAsync(mine, $"{Root}/invoices?status=nope&per_page=500");
        using var noLines = await factory.WithKeyAsync(mine, $"{Root}/invoices", new { client_id = client });
        using var postedResponse = await owner.PostJsonAsync($"/api/v1/invoicing/invoices/{id}/post", new { });
        var posted = await postedResponse.DataAsync();
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<Invoice>().IgnoreQueryFilters().SingleAsync(i => i.Id == id));

        Assert.Equal("draft", draft.GetProperty("status").GetString());
        Assert.StartsWith(Invoice.DraftNumberPrefix, draft.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.Equal("122.00", draft.GetProperty("total_gross").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("Service", shown.GetProperty("lines")[0].GetProperty("description").GetString());
        Assert.Equal(JsonValueKind.Null, shown.GetProperty("sdi").ValueKind);
        Assert.Equal(0, foreignList.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignClient.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        Assert.DoesNotContain(Invoice.DraftNumberPrefix, posted.GetProperty("invoice_number").GetString(), StringComparison.Ordinal);
        Assert.NotNull(stored.SequentialNumber);
        Assert.Equal(world.Tenant, stored.TenantId);
    }

    /// <summary>Missing, wrong, expired keys and missing scopes are refused; maintenance refuses changes only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Keys_AuthenticationScopesAndMaintenance()
    {
        var world = await factory.SeedCatalogWorldAsync("PubKeys");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var reading = await owner.CreateKeyAsync(ApiKeyScopes.InvoicesRead);
        var token = reading.GetProperty("token").GetString();
        var writing = (await owner.CreateKeyAsync(ApiKeyScopes.InvoicesWrite)).GetProperty("token").GetString();
        var client = await factory.AddClientAsync(world.Tenant, "Maint Srl");
        var body = new { client_id = client, lines = new[] { new { description = "x", quantity = 1, unit_price = 1, tax_rate = 0 } } };

        using var missing = await factory.WithKeyAsync(null, $"{Root}/invoices");
        using var unknown = await factory.WithKeyAsync("ffk_unknown", $"{Root}/invoices");
        using var noScope = await factory.WithKeyAsync(token, $"{Root}/clients");
        using var readOnlyWrite = await factory.WithKeyAsync(token, $"{Root}/invoices", body);
        using var writeReads = await factory.WithKeyAsync(writing, $"{Root}/invoices");
        _ = await factory.InGlobalScopeAsync(ctx => ctx.Set<Tenant>().Where(t => t.Id == world.Tenant)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsMaintenance, true)));
        using var maintenanceWrite = await factory.WithKeyAsync(writing, $"{Root}/invoices", body);
        using var maintenanceRead = await factory.WithKeyAsync(writing, $"{Root}/invoices");
        var id = reading.GetProperty("id").GetGuid();
        _ = await factory.InGlobalScopeAsync(ctx => ctx.ApiKeys.IgnoreQueryFilters().Where(k => k.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(k => k.ExpiresAt, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc))));
        using var expired = await factory.WithKeyAsync(token, $"{Root}/invoices");

        Assert.Equal(HttpStatusCode.Unauthorized, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noScope.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyWrite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, writeReads.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, maintenanceWrite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, maintenanceRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, expired.StatusCode);
    }

    /// <summary>Clients and F24 deadlines are those of the tenant of the key.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ClientsAndDeadlines_AreThoseOfTheTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("PubData");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var token = (await owner.CreateKeyAsync(ApiKeyScopes.ClientsRead, ApiKeyScopes.F24Read)).GetProperty("token").GetString();
        _ = await factory.AddClientAsync(world.Tenant, "Alpha Srl");
        _ = await factory.AddClientAsync(world.Foreign, "Alpha Foreign");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.AddF24Async(world.Tenant, today.AddDays(-10), F24DelegationStatuses.Draft);
        _ = await factory.AddF24Async(world.Tenant, today.AddDays(10), F24DelegationStatuses.Validated);
        _ = await factory.AddF24Async(world.Tenant, today.AddDays(10), F24DelegationStatuses.Paid);
        _ = await factory.AddF24Async(world.Foreign, today.AddDays(10), F24DelegationStatuses.Draft);

        using var clientsResponse = await factory.WithKeyAsync(token, $"{Root}/clients?search=alpha");
        var clients = await clientsResponse.DataAsync();
        using var shortSearch = await factory.WithKeyAsync(token, $"{Root}/clients?search=a");
        using var all = await factory.WithKeyAsync(token, $"{Root}/f24/deadlines");
        var json = await all.ReadJsonAsync();
        using var futureResponse = await factory.WithKeyAsync(token, $"{Root}/f24/deadlines?include_overdue=0");
        var future = await futureResponse.DataAsync();
        using var badDays = await factory.WithKeyAsync(token, $"{Root}/f24/deadlines?days_ahead=400");
        using var badFlag = await factory.WithKeyAsync(token, $"{Root}/f24/deadlines?include_overdue=maybe");

        Assert.Equal("Alpha Srl", Assert.Single(clients.EnumerateArray()).GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortSearch.StatusCode);
        Assert.Equal(2, json.GetProperty("data").GetArrayLength());
        Assert.Equal("200.00", json.GetProperty("meta").GetProperty("total_payable").GetString());
        Assert.Equal(1, future.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDays.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
    }
}
