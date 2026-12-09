// <copyright file="TenantSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class TenantSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = "/api/v1/settings/tenant";
    private const string QrIban = "CH4431999123000889012";

    [Fact]
    public async Task Get_ReturnsTheActiveTenantWithoutSecrets()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.GetAsync(new Uri(Path, UriKind.Relative));
        var body = await response.ReadJsonAsync();
        var data = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("id").GetString());
        Assert.StartsWith("Settings ", data.GetProperty("name").GetString(), StringComparison.Ordinal);
        Assert.Equal("CH", data.GetProperty("country").GetString());
        Assert.Equal("CHF", data.GetProperty("default_currency").GetString());
        Assert.Equal("QRR", data.GetProperty("default_reference_type").GetString());
        Assert.Equal("DASHED_LINE_WITH_SCISSORS", data.GetProperty("qr_bill_perforation").GetString());
        Assert.Equal("active", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("settings").ValueKind);
        Assert.False(data.TryGetProperty("sdi_pec_password", out _));
    }

    [Fact]
    public async Task Put_UpdatesTheSuppliedFieldsAndKeepsTheOthers()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var first = await client.PutAsJsonAsync(Path, new
        {
            name = "Renamed",
            legal_name = "Renamed SA",
            fiscal_code = "RSSMRA80A01H501U",
            vat_number = "CHE-123.456.788 MWST",
            uid_number = "CHE-123.456.788",
            default_currency = "EUR",
            iban = "CH9300762011623852957",
            qr_iban = QrIban,
            qrr_prefix = "123456",
            default_reference_type = "SCOR",
            qr_bill_perforation = "NONE",
            sdi_code = "ABCDEFG",
            pec_email = "acme@pec.it",
            customs_approved_exporter_number = "CUS-1",
            rex_exporter_number = "REX-1",
            eori_number = "IT12345678901",
        });
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        using var second = await client.PutAsJsonAsync(Path, new { iban = (string?)null, name = "Renamed again", qrr_prefix = (string?)null, name_unknown = 1 });
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("Renamed", firstData.GetProperty("name").GetString());
        Assert.Equal("Renamed SA", firstData.GetProperty("legal_name").GetString());
        Assert.Equal("EUR", firstData.GetProperty("default_currency").GetString());
        Assert.Equal(QrIban, firstData.GetProperty("qr_iban").GetString());
        Assert.Equal("SCOR", firstData.GetProperty("default_reference_type").GetString());
        Assert.Equal("NONE", firstData.GetProperty("qr_bill_perforation").GetString());
        Assert.Equal("ABCDEFG", firstData.GetProperty("sdi_code").GetString());
        Assert.Equal("IT12345678901", firstData.GetProperty("eori_number").GetString());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("Renamed again", secondData.GetProperty("name").GetString());
        Assert.Equal("Renamed SA", secondData.GetProperty("legal_name").GetString());
        Assert.Equal(JsonValueKind.Null, secondData.GetProperty("iban").ValueKind);
        Assert.Equal(JsonValueKind.Null, secondData.GetProperty("qrr_prefix").ValueKind);
        Assert.Equal(QrIban, secondData.GetProperty("qr_iban").GetString());
    }

    [Fact]
    public async Task Put_MergesTheSettingsAndProtectsTheReservedSubtrees()
    {
        var world = await SeedAsync();
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == world.Tenant);
            tenant.MergeSettings(JsonElement.Parse("""{ "branding": { "default_theme": "dark" } }""").Deserialize<Dictionary<string, JsonElement>>()!);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var first = await client.PutAsJsonAsync(Path, new { settings = new { regime_fiscale = "RF01", preferences = new { hacked = true }, security = new { two_factor = false } } });
        using var second = await client.PutAsJsonAsync(Path, new { settings = new { enasarco_agent_type = "single_mandate", regime_fiscale = (string?)null } });
        using var untouched = await client.PutAsJsonAsync(Path, new { name = "Only name" });
        var settings = (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("settings");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("dark", settings.GetProperty("branding").GetProperty("default_theme").GetString());
        Assert.Equal("single_mandate", settings.GetProperty("enasarco_agent_type").GetString());
        Assert.Equal(JsonValueKind.Null, settings.GetProperty("regime_fiscale").ValueKind);
        Assert.False(settings.TryGetProperty("preferences", out _));
        Assert.False(settings.TryGetProperty("security", out _));
    }

    [Fact]
    public async Task Put_InvalidPayload_ReturnsEveryFieldErrorInOneProblem()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.PutAsJsonAsync(Path, new
        {
            name = 5,
            country = "ZZ",
            default_currency = "EURO",
            qr_iban = "CH9300762011623852957",
            qrr_prefix = "1234567",
            default_reference_type = "ABC",
            qr_bill_perforation = "X",
            sdi_code = "X",
            pec_email = "nope",
            eori_number = "XX",
            settings = new { regime_fiscale = "RF03", enasarco_agent_type = "x" },
        });
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "name", "country", "default_currency", "qr_iban", "qrr_prefix", "default_reference_type", "qr_bill_perforation", "sdi_code", "pec_email", "eori_number", "settings.regime_fiscale", "settings.enasarco_agent_type" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "settings": "text" }""", "settings")]
    [InlineData(/*lang=json,strict*/ """{ "country": null }""", "country")]
    [InlineData(/*lang=json,strict*/ """{ "pec_email": 7 }""", "pec_email")]
    [InlineData(/*lang=json,strict*/ """{ "vat_number": 7 }""", "vat_number")]
    public async Task Put_WrongShapes_AreValidationProblems(string json, string field)
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.PutAsync(new Uri(Path, UriKind.Relative), new StringContent(json, Encoding.UTF8, "application/json"));
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(errors.TryGetProperty(field, out _));
    }

    [Fact]
    public async Task Put_MalformedJson_IsValidationFailed()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.PutAsync(new Uri(Path, UriKind.Relative), new StringContent("{ nope", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("validation_failed", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Put_QrIban_AcceptsOnlyAQrIban()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var valid = await client.PutAsJsonAsync(Path, new { qr_iban = "ch44 3199 9123 0008 8901 2" });
        using var ordinaryIban = await client.PutAsJsonAsync(Path, new { qr_iban = "CH9300762011623852957" });
        using var badChecksum = await client.PutAsJsonAsync(Path, new { qr_iban = "CH4431999123000889013" });
        using var german = await client.PutAsJsonAsync(Path, new { qr_iban = "DE89370400440532013000" });

        Assert.Equal(HttpStatusCode.OK, valid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ordinaryIban.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badChecksum.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, german.StatusCode);
        Assert.Contains("QR-IBAN", (await ordinaryIban.ReadJsonAsync()).GetProperty("errors").GetProperty("qr_iban")[0].GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Put_VatNumber_MustBeUniqueAcrossTenantsButNotAgainstItself()
    {
        var world = await SeedAsync();
        var vat = "0" + System.Security.Cryptography.RandomNumberGenerator.GetInt32(100_000_000, 999_999_999).ToString(System.Globalization.CultureInfo.InvariantCulture);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var foreign = await ctx.Tenants.SingleAsync(t => t.Id == world.Foreign);
            foreign.SetFiscalIdentifiers(null, "IT " + vat[..5] + "." + vat[5..], null);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var taken = await client.PutAsJsonAsync(Path, new { vat_number = vat });
        using var takenWithPrefix = await client.PutAsJsonAsync(Path, new { vat_number = "IT" + vat });
        using var free = await client.PutAsJsonAsync(Path, new { vat_number = "IT" + vat[..^1] + "X" });
        using var again = await client.PutAsJsonAsync(Path, new { vat_number = "IT" + vat[..^1] + "X", name = "Same VAT" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).GetProperty("errors").TryGetProperty("vat_number", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, takenWithPrefix.StatusCode);
        Assert.Equal(HttpStatusCode.OK, free.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
    }

    [Fact]
    public async Task Country_CanChangeWhileNoAccountingDataExists()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var changed = await client.PutAsJsonAsync(Path, new { country = "DE", default_currency = "EUR" });
        var data = (await changed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("DE", data.GetProperty("country").GetString());
        Assert.Equal("EUR", data.GetProperty("default_currency").GetString());
    }

    [Fact]
    public async Task Tenants_AreIsolated()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var update = await client.PutAsJsonAsync(Path, new { name = "Only mine", iban = "CH9300762011623852957" });
        using var show = await client.GetAsync(new Uri(Path, UriKind.Relative));
        var foreign = await factory.InGlobalScopeAsync(ctx => ctx.Tenants.SingleAsync(t => t.Id == world.Foreign));

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal(world.Tenant.ToString(), (await show.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
        Assert.StartsWith("Foreign settings", foreign.Name, StringComparison.Ordinal);
        Assert.Null(foreign.Iban);
    }

    [Fact]
    public async Task Authorization_RequiresAuthenticationAndWriteAccessToTheSystemModule()
    {
        var world = await SeedAsync();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.DeniedEmail);
        using var reader = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.ReaderEmail);

        using var unauthenticatedGet = await anonymous.GetAsync(new Uri(Path, UriKind.Relative));
        using var unauthenticatedPut = await anonymous.PutAsJsonAsync(Path, new { name = "x" });
        using var deniedGet = await denied.GetAsync(new Uri(Path, UriKind.Relative));
        using var deniedPut = await denied.PutAsJsonAsync(Path, new { name = "x" });
        using var readerGet = await reader.GetAsync(new Uri(Path, UriKind.Relative));
        using var readerPut = await reader.PutAsJsonAsync(Path, new { name = "x" });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticatedGet.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticatedPut.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deniedGet.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPut.StatusCode);
        Assert.Equal("module_access_denied", (await deniedPut.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, readerGet.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPut.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PutAsJsonAsync(Path, new { name = "Cookie Co" });
        using var request = new HttpRequestMessage(HttpMethod.Put, Path) { Content = JsonContent.Create(new { name = "Cookie Co" }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withToken.StatusCode);
    }

    private Task<World> SeedAsync()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Settings " + suffix);
            var foreign = await TestData.AddTenantAsync(ctx, "Foreign settings " + suffix);
            var owner = await TestData.AddUserAsync(ctx, $"settings-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"settings-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"settings-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:system");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new World(tenant.Id, foreign.Id, owner.Email!, denied.Email!, reader.Email!);
        });
    }

    private sealed record World(Guid Tenant, Guid Foreign, string OwnerEmail, string DeniedEmail, string ReaderEmail);
}
