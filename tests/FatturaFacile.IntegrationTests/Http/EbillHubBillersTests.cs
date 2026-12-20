// <copyright file="EbillHubBillersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The biller profiles of the eBill hub, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EbillHubBillersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Billers = EbillHubTestSupport.Root + "/billers";

    /// <summary>A profile is created, shown, changed, listed and deleted; its secrets are never returned.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Biller_IsCreatedChangedAndDeletedWithoutExposingSecrets()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubBillerCrud");
        var company = await factory.AddCompanyRowAsync(world.Tenant, "Hub Company AG");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(Billers, new
        {
            company_id = company,
            biller_id = EbillHubTestSupport.BillerId,
            biller_name = "Swiss Biller AG",
            uid_che = "CHE-109.322.551",
            vat_number_che = "CHE-109.322.551 MWST",
            api_base_url = "https://api.example.ch/ebill",
            client_id = "client-1",
            client_secret = "very-secret-value",
            private_key_pem = "private-key-material",
            default_iban = "CH93 0076 2011 6238 5295 7",
            default_qr_iban = "LI21 0881 0000 2324 013A A",
            standing_approval_enabled = true,
            fallback_channel = "both",
            fallback_delay_hours = 48,
            attach_courtesy_pdf = false,
            webhook_secret = "0123456789abcdef-webhook",
        });
        var raw = await created.Content.ReadAsStringAsync();
        using var parsed = JsonDocument.Parse(raw);
        var biller = parsed.RootElement.GetProperty("data");
        var id = biller.Id();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Hub Company AG", biller.GetProperty("company_name").GetString());
        Assert.Equal("six_paynet", biller.GetProperty("network_partner").GetString());
        Assert.Equal("sandbox_simulator", biller.GetProperty("provider").GetString());
        Assert.False(biller.GetProperty("has_certificate").GetBoolean());
        Assert.True(biller.GetProperty("has_private_key").GetBoolean());
        Assert.Equal("both", biller.GetProperty("fallback_channel").GetString());
        Assert.Equal(48, biller.GetProperty("fallback_delay_hours").GetInt32());
        Assert.False(biller.GetProperty("attach_courtesy_pdf").GetBoolean());
        Assert.True(biller.GetProperty("active").GetBoolean());
        Assert.StartsWith("/api/v1/webhooks/ebill-hub/", biller.GetProperty("webhook_path").GetString(), StringComparison.Ordinal);
        Assert.DoesNotContain("very-secret-value", raw, StringComparison.Ordinal);
        Assert.DoesNotContain("private-key-material", raw, StringComparison.Ordinal);
        Assert.DoesNotContain("0123456789abcdef-webhook", raw, StringComparison.Ordinal);

        var stored = (await factory.ReadBillerRowsAsync(world.Tenant)).Single();
        Assert.NotEqual("very-secret-value", stored.ClientSecret);
        Assert.NotNull(stored.WebhookSecret);

        using var changed = await client.PutJsonAsync($"{Billers}/{id}", new { biller_name = "Renamed AG", active = false, client_secret = (string?)null, company_id = (Guid?)null });
        using var shown = await client.GetAtAsync($"{Billers}/{id}");
        using var listed = await client.GetAtAsync(Billers);
        using var tested = await client.PostJsonAsync($"{Billers}/{id}/test-connection", new { });
        using var deleted = await client.DeleteAtAsync($"{Billers}/{id}");
        using var gone = await client.GetAtAsync($"{Billers}/{id}");
        using var deletedAgain = await client.DeleteAtAsync($"{Billers}/{id}");

        var updated = await changed.HubDataAsync();
        Assert.Equal("Renamed AG", updated.GetProperty("biller_name").GetString());
        Assert.False(updated.GetProperty("active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("company_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("company_name").ValueKind);
        Assert.Equal(EbillHubTestSupport.BillerId, updated.GetProperty("biller_id").GetString());
        Assert.Equal(48, updated.GetProperty("fallback_delay_hours").GetInt32());
        Assert.Equal(id, (await shown.HubDataAsync()).Id());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, tested.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("ebill_hub_biller_not_found", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await factory.ReadBillerRowsAsync(world.Tenant)).Single().IsDeleted);
    }

    /// <summary>The expiry of the signing certificate is read from the certificate, and a certificate that cannot be read leaves it empty.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Biller_ReadsTheExpiryOfTheCertificate()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubBillerCertificate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=hub-test", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), new DateTimeOffset(2031, 5, 17, 10, 0, 0, TimeSpan.Zero));
        var pem = certificate.ExportCertificatePem();

        var id = await client.CreateBillerAsync(body => body["signing_certificate_pem"] = pem);
        using var shown = await client.GetAtAsync($"{Billers}/{id}");
        using var broken = await client.PutJsonAsync($"{Billers}/{id}", new { signing_certificate_pem = "not a certificate" });
        using var erased = await client.PutJsonAsync($"{Billers}/{id}", new { signing_certificate_pem = (string?)null });

        var withCertificate = await shown.HubDataAsync();
        Assert.True(withCertificate.GetProperty("has_certificate").GetBoolean());
        Assert.Equal(2031, withCertificate.GetProperty("certificate_expires_at").GetDateTime().Year);
        var unreadable = await broken.HubDataAsync();
        Assert.True(unreadable.GetProperty("has_certificate").GetBoolean());
        Assert.Equal(JsonValueKind.Null, unreadable.GetProperty("certificate_expires_at").ValueKind);
        var cleared = await erased.HubDataAsync();
        Assert.False(cleared.GetProperty("has_certificate").GetBoolean());
    }

    /// <summary>The company of a profile has to exist in the tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Biller_RefusesACompanyOfAnotherTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubBillerCompany");
        var foreignCompany = await factory.AddCompanyRowAsync(world.Foreign, "Foreign AG");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Billers, new { company_id = foreignCompany, biller_id = EbillHubTestSupport.BillerId, biller_name = "X" });

        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(body.HasError("company_id"));
    }

    /// <summary>The fields of a profile are validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Biller_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubBillerInvalid");
        var existing = await factory.AddBillerRowAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostJsonAsync(Billers, new { });
        using var nulls = await client.PostJsonAsync(Billers, new { biller_id = (string?)null, biller_name = (string?)null });
        using var invalid = await client.PostJsonAsync(Billers, new
        {
            biller_id = new string('1', 21),
            biller_name = new string('n', 161),
            uid_che = new string('u', 21),
            vat_number_che = new string('v', 21),
            network_partner = "unknown",
            provider = "unknown",
            api_base_url = "http://insecure.example.ch",
            client_id = new string('c', 191),
            client_secret = new string('s', 501),
            signing_certificate_pem = new string('p', 20001),
            private_key_pem = new string('k', 20001),
            default_iban = "DE89370400440532013000",
            default_qr_iban = "FR7630006000011234567890189",
            standing_approval_enabled = "maybe",
            fallback_channel = "pigeon",
            fallback_delay_hours = 721,
            attach_courtesy_pdf = "maybe",
            webhook_secret = "short",
            active = "maybe",
        });
        using var longUrl = await client.PostJsonAsync(Billers, new { biller_id = "1", biller_name = "X", api_base_url = "https://" + new string('a', 250) + ".ch", webhook_secret = new string('w', 201) });
        using var notAUrl = await client.PostJsonAsync(Billers, new { biller_id = "1", biller_name = "X", api_base_url = "not a url", fallback_delay_hours = -1 });
        using var nullFields = await client.PutJsonAsync($"{Billers}/{existing}", new
        {
            biller_id = (string?)null,
            network_partner = (string?)null,
            standing_approval_enabled = (bool?)null,
            fallback_delay_hours = (int?)null,
        });
        using var typed = await client.PutJsonAsync($"{Billers}/{existing}", new { fallback_delay_hours = "many", active = new { } });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("biller_id") && emptyBody.HasError("biller_name"));
        var nullBody = await nulls.ReadJsonAsync();
        Assert.True(nullBody.HasError("biller_id") && nullBody.HasError("biller_name"));
        var invalidBody = await invalid.ReadJsonAsync();
        foreach (var field in new[]
        {
            "biller_id", "biller_name", "uid_che", "vat_number_che", "network_partner", "provider", "api_base_url", "client_id", "client_secret",
            "signing_certificate_pem", "private_key_pem", "default_iban", "default_qr_iban", "standing_approval_enabled", "fallback_channel",
            "fallback_delay_hours", "attach_courtesy_pdf", "webhook_secret", "active",
        })
        {
            Assert.True(invalidBody.HasError(field), field);
        }

        var longBody = await longUrl.ReadJsonAsync();
        Assert.True(longBody.HasError("api_base_url") && longBody.HasError("webhook_secret"));
        var notUrlBody = await notAUrl.ReadJsonAsync();
        Assert.True(notUrlBody.HasError("api_base_url") && notUrlBody.HasError("fallback_delay_hours"));
        var nullFieldsBody = await nullFields.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullFields.StatusCode);
        Assert.True(nullFieldsBody.HasError("biller_id") && nullFieldsBody.HasError("network_partner") && nullFieldsBody.HasError("standing_approval_enabled") && nullFieldsBody.HasError("fallback_delay_hours"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("fallback_delay_hours") && typedBody.HasError("active"));
    }

    /// <summary>The connection of a profile is tested through its gateway, and an unknown profile is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Biller_TestsItsConnection()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubBillerConnection");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateBillerAsync();

        using var tested = await client.PostJsonAsync($"{Billers}/{id}/test-connection", new { });
        using var unknown = await client.PostJsonAsync($"{Billers}/{Guid.NewGuid()}/test-connection", new { });

        var result = await tested.HubDataAsync();
        Assert.True(result.GetProperty("connected").GetBoolean());
        Assert.True(result.GetProperty("reachable").GetBoolean());
        Assert.True(result.GetProperty("authenticated").GetBoolean());
        Assert.Equal("sandbox", result.GetProperty("environment").GetString());
        Assert.Equal("Sandbox simulator ready", result.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>The dictionary lists the values of the screens and the active companies.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dictionary_ListsTheValuesAndTheCompanies()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubDictionary");
        _ = await factory.AddCompanyRowAsync(world.Tenant, "Dictionary AG");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(EbillHubTestSupport.Root + "/dictionary");

        var data = await response.HubDataAsync();
        Assert.Equal(new[] { "six_paynet", "postfinance" }, data.GetProperty("networks").EnumerateArray().Select(v => v.GetString()).ToArray());
        Assert.Equal(new[] { "email_qr_bill", "postal_mod190", "both" }, data.GetProperty("fallback_channels").EnumerateArray().Select(v => v.GetString()).ToArray());
        Assert.Contains("pending_consent", data.GetProperty("subscription_statuses").EnumerateArray().Select(v => v.GetString()));
        Assert.Contains("fallback_triggered", data.GetProperty("transmission_statuses").EnumerateArray().Select(v => v.GetString()));
        Assert.Contains("sandbox_simulator", data.GetProperty("providers").EnumerateArray().Select(v => v.GetString()));
        Assert.Contains("Dictionary AG", data.GetProperty("companies").EnumerateArray().Select(v => v.GetProperty("legal_name").GetString()));
    }

    /// <summary>The routes need a session and the module, writes need write access, and another company's profiles are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Billers_AreProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubBillerAccess");
        var foreign = await factory.AddBillerRowAsync(world.Foreign);
        var deniedEmail = await factory.AddHubDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Billers);
        using var forbidden = await denied.GetAtAsync(Billers);
        using var forbiddenDictionary = await denied.GetAtAsync(EbillHubTestSupport.Root + "/dictionary");
        using var forbiddenWrite = await denied.PostJsonAsync(Billers, new { biller_id = EbillHubTestSupport.BillerId, biller_name = "X" });
        using var readOnly = await reader.PostJsonAsync(Billers, new { biller_id = EbillHubTestSupport.BillerId, biller_name = "X" });
        using var readOnlyDelete = await reader.DeleteAtAsync($"{Billers}/{foreign}");
        using var read = await reader.GetAtAsync(Billers);
        using var otherShow = await owner.GetAtAsync($"{Billers}/{foreign}");
        using var otherUpdate = await owner.PutJsonAsync($"{Billers}/{foreign}", new { biller_name = "Hijack" });
        using var otherDelete = await owner.DeleteAtAsync($"{Billers}/{foreign}");
        using var otherTest = await owner.PostJsonAsync($"{Billers}/{foreign}/test-connection", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDictionary.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherTest.StatusCode);
    }
}
