// <copyright file="DocumentTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DocumentTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = "/api/v1/settings/document-templates";
    private static readonly string PngBase64 = Convert.ToBase64String([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00]);

    [Fact]
    public async Task Save_CreatesThenUpdatesPartiallyThenRemoves()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var created = await client.PutAsJsonAsync($"{Path}/invoice", new { logo_base64 = PngBase64, primary_color = "#112233", secondary_color = "#445566", footer_text = "<b>Thanks</b>" });
        var createdData = (await created.ReadJsonAsync()).GetProperty("data");
        using var updated = await client.PutAsJsonAsync($"{Path}/invoice", new { primary_color = "#abcdef", footer_text = (string?)null });
        var updatedData = (await updated.ReadJsonAsync()).GetProperty("data");
        using var listed = await client.GetAsync(new Uri(Path, UriKind.Relative));
        using var removed = await client.DeleteAsync(new Uri($"{Path}/invoice", UriKind.Relative));
        var removedBody = await removed.ReadJsonAsync();
        using var removedAgain = await client.DeleteAsync(new Uri($"{Path}/invoice", UriKind.Relative));
        using var afterRemoval = await client.GetAsync(new Uri(Path, UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal("invoice", createdData.GetProperty("document_type").GetString());
        Assert.Equal("Thanks", createdData.GetProperty("footer_text").GetString());
        Assert.StartsWith("data:image/png;base64,", createdData.GetProperty("logo_data_uri").GetString(), StringComparison.Ordinal);
        Assert.Equal(world.Tenant.ToString(), createdData.GetProperty("tenant_id").GetString());
        Assert.Equal(createdData.GetProperty("id").GetString(), updatedData.GetProperty("id").GetString());
        Assert.Equal("#abcdef", updatedData.GetProperty("primary_color").GetString());
        Assert.Equal("#445566", updatedData.GetProperty("secondary_color").GetString());
        Assert.Equal(JsonValueKind.Null, updatedData.GetProperty("footer_text").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, updatedData.GetProperty("logo_data_uri").ValueKind);
        Assert.Equal(["invoice"], Types(await listed.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(JsonValueKind.Null, removedBody.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.OK, removedAgain.StatusCode);
        Assert.Empty(Types(await afterRemoval.ReadJsonAsync()));
    }

    [Fact]
    public async Task Save_AfterRemoval_RecreatesTheTemplateDespiteTheUniqueIndex()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var first = await client.PutAsJsonAsync($"{Path}/quote", new { primary_color = "#000001" });
        using var removed = await client.DeleteAsync(new Uri($"{Path}/quote", UriKind.Relative));
        using var second = await client.PutAsJsonAsync($"{Path}/quote", new { primary_color = "#000002" });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("#000002", (await second.ReadJsonAsync()).GetProperty("data").GetProperty("primary_color").GetString());
    }

    [Fact]
    public async Task Index_IsOrderedByType()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        foreach (var type in new[] { "quote", "default", "invoice" })
        {
            using var response = await client.PutAsJsonAsync($"{Path}/{type}", new { primary_color = "#000000" });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        using var listed = await client.GetAsync(new Uri(Path, UriKind.Relative));

        Assert.Equal(["default", "invoice", "quote"], Types(await listed.ReadJsonAsync()));
    }

    [Fact]
    public async Task Save_InvalidPayloads_AreValidationProblems()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var unknownType = await client.PutAsJsonAsync($"{Path}/receipt", new { primary_color = "#112233" });
        using var invalidValues = await client.PutAsJsonAsync($"{Path}/invoice", new { primary_color = "red", secondary_color = "#12", footer_text = new string('f', 501), logo_base64 = "PHN2Zz48L3N2Zz4=" });
        using var wrongTypes = await client.PutAsJsonAsync($"{Path}/invoice", new { primary_color = 5, logo_base64 = true, footer_text = "ok" });
        var unknownErrors = (await unknownType.ReadJsonAsync()).GetProperty("errors");
        var invalidErrors = (await invalidValues.ReadJsonAsync()).GetProperty("errors");
        var typeErrors = (await wrongTypes.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
        Assert.True(unknownErrors.TryGetProperty("type", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidValues.StatusCode);
        foreach (var field in new[] { "primary_color", "secondary_color", "footer_text", "logo_base64" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.True(typeErrors.TryGetProperty("primary_color", out _));
        Assert.True(typeErrors.TryGetProperty("logo_base64", out _));
        Assert.False(typeErrors.TryGetProperty("footer_text", out _));
    }

    [Fact]
    public async Task Templates_AreIsolatedPerTenant()
    {
        var world = await SeedAsync();
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var foreign = new DocumentTemplate("invoice");
            foreign.AssignTenant(world.Foreign);
            foreign.ChangePrimaryColor("#ff0000");
            ctx.DocumentTemplates.Add(foreign);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var before = await client.GetAsync(new Uri(Path, UriKind.Relative));
        using var saved = await client.PutAsJsonAsync($"{Path}/invoice", new { primary_color = "#00ff00" });
        using var removed = await client.DeleteAsync(new Uri($"{Path}/invoice", UriKind.Relative));
        var foreignColor = await factory.InGlobalScopeAsync(ctx => Task.FromResult(
            ctx.DocumentTemplates.IgnoreQueryFilters().Single(t => t.TenantId == world.Foreign).PrimaryColor));
        var foreignDeleted = await factory.InGlobalScopeAsync(ctx => Task.FromResult(
            ctx.DocumentTemplates.IgnoreQueryFilters().Single(t => t.TenantId == world.Foreign).IsDeleted));

        Assert.Empty(Types(await before.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal("#ff0000", foreignColor);
        Assert.False(foreignDeleted);
    }

    [Fact]
    public async Task Authorization_RequiresAuthenticationAndTheIntegrationsModule()
    {
        var world = await SeedAsync();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.DeniedEmail);
        using var reader = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAsync(new Uri(Path, UriKind.Relative));
        using var deniedRead = await denied.GetAsync(new Uri(Path, UriKind.Relative));
        using var readerRead = await reader.GetAsync(new Uri(Path, UriKind.Relative));
        using var readerWrite = await reader.PutAsJsonAsync($"{Path}/invoice", new { primary_color = "#112233" });
        using var readerDelete = await reader.DeleteAsync(new Uri($"{Path}/invoice", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal("module_access_denied", (await deniedRead.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PutAsJsonAsync($"{Path}/default", new { primary_color = "#112233" });
        using var request = new HttpRequestMessage(HttpMethod.Put, $"{Path}/default") { Content = JsonContent.Create(new { primary_color = "#112233" }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withToken.StatusCode);
    }

    private static string[] Types(JsonElement body) =>
        [.. body.GetProperty("data").EnumerateArray().Select(t => t.GetProperty("document_type").GetString() ?? string.Empty)];

    private Task<World> SeedAsync()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Templates " + suffix);
            var foreign = await TestData.AddTenantAsync(ctx, "Foreign templates " + suffix);
            var owner = await TestData.AddUserAsync(ctx, $"templates-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"templates-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"templates-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:integrations");
            // The settings are for the managers: the grant lets this user read them without changing them
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.Member, "integrations.read");
            return new World(tenant.Id, foreign.Id, owner.Email!, denied.Email!, reader.Email!);
        });
    }

    private sealed record World(Guid Tenant, Guid Foreign, string OwnerEmail, string DeniedEmail, string ReaderEmail);
}
