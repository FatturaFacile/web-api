// <copyright file="LedgerUsTaxExemptionCertificatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.UsTaxTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUsTaxExemptionCertificatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_Returns201WithTheDefaults()
    {
        using var world = await factory.SeedVatWorldAsync("UtCertCreate");
        var contact = await factory.AddContactAsync(world.World.Tenant, "Reseller");
        var jurisdiction = await world.Client.CreateJurisdictionAsync(JurisdictionBody("CERT-CA"));

        using var minimal = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, CertificateBody(contact, "ca"));
        var json = await minimal.ReadJsonAsync();
        using var full = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, new { contact_id = contact, state = "TX", jurisdiction_id = jurisdiction.Id(), certificate_number = "C-2", reason = "government", issued_on = "2025-01-01", expires_on = "2026-01-01", is_active = false, notes = "Note" });
        var fullData = (await full.ReadJsonAsync()).GetProperty("data");

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, minimal.StatusCode);
        Assert.Equal("Exemption certificate created successfully", json.GetProperty("message").GetString());
        Assert.Equal((contact.ToString(), "CA", "CERT-1", "resale", "2025-01-01", true, JsonValueKind.Null), (data.GetProperty("contact_id").GetString(), data.GetProperty("state").GetString(), data.GetProperty("certificate_number").GetString(), data.GetProperty("reason").GetString(), data.GetProperty("issued_on").GetString(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("expires_on").ValueKind));
        Assert.Equal(HttpStatusCode.Created, full.StatusCode);
        Assert.Equal(("government", "2026-01-01", false, "Note", jurisdiction.Id()), (fullData.GetProperty("reason").GetString(), fullData.GetProperty("expires_on").GetString(), fullData.GetProperty("is_active").GetBoolean(), fullData.GetProperty("notes").GetString(), fullData.GetProperty("jurisdiction_id").GetString()));
    }

    [Fact]
    public async Task List_FiltersByContactAndState()
    {
        using var world = await factory.SeedVatWorldAsync("UtCertList");
        var first = await factory.AddContactAsync(world.World.Tenant, "First");
        var second = await factory.AddContactAsync(world.World.Tenant, "Second");
        _ = await world.Client.CreateCertificateAsync(CertificateBody(first, "TX"));
        _ = await world.Client.CreateCertificateAsync(CertificateBody(first, "CA"));
        _ = await world.Client.CreateCertificateAsync(CertificateBody(second, "CA"));

        var all = await world.Client.ReadDataAsync(UsTaxCertificatesRoot);
        var ofFirst = await world.Client.ReadDataAsync($"{UsTaxCertificatesRoot}?contact_id={first}");
        var inCalifornia = await world.Client.ReadDataAsync($"{UsTaxCertificatesRoot}?state=ca");
        var both = await world.Client.ReadDataAsync($"{UsTaxCertificatesRoot}?contact_id={second}&state=TX");
        using var invalid = await world.Client.GetAtAsync($"{UsTaxCertificatesRoot}?contact_id=nope");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal(["CA", "TX"], ofFirst.EnumerateArray().Select(c => c.GetProperty("state").GetString()));
        Assert.Equal(2, inCalifornia.GetArrayLength());
        Assert.Equal(0, both.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(["contact_id"], await UsTaxErrorKeysAsync(invalid));
    }

    [Fact]
    public async Task Update_ChangesTheSuppliedFieldsAndDeleteRemovesTheCertificate()
    {
        using var world = await factory.SeedVatWorldAsync("UtCertUpdate");
        var contact = await factory.AddContactAsync(world.World.Tenant, "Updated");
        var other = await factory.AddContactAsync(world.World.Tenant, "Other");
        var jurisdiction = await world.Client.CreateJurisdictionAsync(JurisdictionBody("CERT-UP"));
        var certificate = await world.Client.CreateCertificateAsync(CertificateBody(contact));
        var path = $"{UsTaxCertificatesRoot}/{certificate.Id()}";

        using var updated = await world.Client.PutAsJsonAsync(path, new { contact_id = other, state = "NY", jurisdiction_id = jurisdiction.Id(), certificate_number = "C-9", reason = "nonprofit", expires_on = "2030-01-01", is_active = false, notes = "n" });
        var json = await updated.ReadJsonAsync();
        using var cleared = await world.Client.PutAsJsonAsync(path, new { jurisdiction_id = (string?)null, expires_on = (string?)null, notes = (string?)null });
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");
        using var deleted = await world.Client.DeleteAtAsync(path);
        var deletedJson = await deleted.ReadJsonAsync();
        using var again = await world.Client.DeleteAtAsync(path);

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Exemption certificate updated successfully", json.GetProperty("message").GetString());
        Assert.Equal((contact.ToString(), "CA", "C-9", "nonprofit", "2030-01-01", false), (data.GetProperty("contact_id").GetString(), data.GetProperty("state").GetString(), data.GetProperty("certificate_number").GetString(), data.GetProperty("reason").GetString(), data.GetProperty("expires_on").GetString(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (clearedData.GetProperty("jurisdiction_id").ValueKind, clearedData.GetProperty("expires_on").ValueKind, clearedData.GetProperty("notes").ValueKind));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Exemption certificate deleted successfully", deletedJson.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task Create_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("UtCertInvalid");
        using var other = await factory.SeedVatWorldAsync("UtCertInvalidOther");
        var contact = await factory.AddContactAsync(world.World.Tenant, "Valid");
        var foreignContact = await factory.AddContactAsync(other.World.Tenant, "Foreign");
        var foreignJurisdiction = await other.Client.CreateJurisdictionAsync(JurisdictionBody("FOREIGN"));

        using var empty = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, new { });
        using var unknownContact = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, CertificateBody(Guid.NewGuid()));
        using var otherTenantContact = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, CertificateBody(foreignContact));
        using var unknownJurisdiction = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, CertificateBody(contact, jurisdiction: Guid.NewGuid().ToString()));
        using var otherTenantJurisdiction = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, CertificateBody(contact, jurisdiction: foreignJurisdiction.Id()));
        using var reversed = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, new { contact_id = contact, state = "CA", certificate_number = "C", issued_on = "2026-02-01", expires_on = "2026-01-01" });
        using var badValues = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, new { contact_id = contact, state = "C", certificate_number = new string('n', 61), reason = "bad", issued_on = "2026-01-01", is_active = (bool?)null, notes = new string('x', 256) });
        using var types = await world.Client.PostAsJsonAsync(UsTaxCertificatesRoot, new { contact_id = "x", state = 1, certificate_number = 2, issued_on = "y" });

        Assert.All(new[] { empty, unknownContact, otherTenantContact, unknownJurisdiction, otherTenantJurisdiction, reversed, badValues, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["certificate_number", "contact_id", "issued_on", "state"], await UsTaxErrorKeysAsync(empty));
        Assert.Equal(["contact_id"], await UsTaxErrorKeysAsync(unknownContact));
        Assert.Equal(["contact_id"], await UsTaxErrorKeysAsync(otherTenantContact));
        Assert.Equal(["jurisdiction_id"], await UsTaxErrorKeysAsync(unknownJurisdiction));
        Assert.Equal(["jurisdiction_id"], await UsTaxErrorKeysAsync(otherTenantJurisdiction));
        Assert.Equal(["expires_on"], await UsTaxErrorKeysAsync(reversed));
        Assert.Equal(["certificate_number", "is_active", "notes", "reason", "state"], await UsTaxErrorKeysAsync(badValues));
        Assert.Contains("contact_id", await UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Update_RejectsInvalidBodiesAndUnknownIds()
    {
        using var world = await factory.SeedVatWorldAsync("UtCertUpdateInvalid");
        var contact = await factory.AddContactAsync(world.World.Tenant, "Customer");
        var certificate = await world.Client.CreateCertificateAsync(CertificateBody(contact));
        var path = $"{UsTaxCertificatesRoot}/{certificate.Id()}";

        using var reversed = await world.Client.PutAsJsonAsync(path, new { expires_on = "2024-12-31" });
        using var blank = await world.Client.PutAsJsonAsync(path, new { certificate_number = string.Empty, issued_on = (string?)null, reason = "bad" });
        using var unknownJurisdiction = await world.Client.PutAsJsonAsync(path, new { jurisdiction_id = Guid.NewGuid() });
        using var missing = await world.Client.PutAsJsonAsync($"{UsTaxCertificatesRoot}/{Guid.NewGuid()}", new { notes = "x" });
        using var missingDelete = await world.Client.DeleteAtAsync($"{UsTaxCertificatesRoot}/{Guid.NewGuid()}");

        Assert.Equal(["expires_on"], await UsTaxErrorKeysAsync(reversed));
        Assert.Equal(["certificate_number", "issued_on", "reason"], await UsTaxErrorKeysAsync(blank));
        Assert.Equal(["jurisdiction_id"], await UsTaxErrorKeysAsync(unknownJurisdiction));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingDelete.StatusCode);
    }

    [Fact]
    public async Task Certificates_OfAnotherTenantAreInvisible()
    {
        using var world = await factory.SeedVatWorldAsync("UtCertIsolation");
        using var other = await factory.SeedVatWorldAsync("UtCertIsolationOther");
        var theirContact = await factory.AddContactAsync(other.World.Tenant, "Their customer");
        var theirs = await other.Client.CreateCertificateAsync(CertificateBody(theirContact));

        var own = await world.Client.ReadDataAsync(UsTaxCertificatesRoot);
        using var update = await world.Client.PutAsJsonAsync($"{UsTaxCertificatesRoot}/{theirs.Id()}", new { notes = "x" });
        using var delete = await world.Client.DeleteAtAsync($"{UsTaxCertificatesRoot}/{theirs.Id()}");

        Assert.Equal(0, own.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
