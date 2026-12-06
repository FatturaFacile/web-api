// <copyright file="ContactFiscalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ContactFiscalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string ValidItalianVat = "00743110157";
    private const string ValidSwissUid = "CHE-116.281.710";
    private const string Lookup = CrmTestSupport.Root + "/fiscal/lookup";

    [Fact]
    public async Task Verify_ItalianContactWithAValidVat_StampsTheVerification()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Italian", country: "IT", configure: c => c.SetFiscalIdentifiers("IT " + ValidItalianVat, null, null, null));

        using var response = await http.PostAsJsonAsync(VerifyPath(contact), new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var shown = await http.GetAtAsync($"{CrmApiExtensions.Contacts}/{contact}");
        var stored = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(contact.ToString(), data.GetProperty("contact_id").GetString());
        var lookup = data.GetProperty("lookup");
        Assert.Equal("IT", lookup.GetProperty("country").GetString());
        Assert.Equal("vat", lookup.GetProperty("identifier_type").GetString());
        Assert.Equal("IT" + ValidItalianVat, lookup.GetProperty("identifier").GetString());
        Assert.True(lookup.GetProperty("valid_format").GetBoolean());
        Assert.True(lookup.GetProperty("verified").GetBoolean());
        Assert.Equal("format_check", lookup.GetProperty("source").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("fiscal_verified_at").ValueKind);
        Assert.Equal("format_check", data.GetProperty("fiscal_verification_source").GetString());
        Assert.NotEqual(JsonValueKind.Null, stored.GetProperty("fiscal_verified_at").ValueKind);
        Assert.Equal("format_check", stored.GetProperty("fiscal_verification_source").GetString());
    }

    [Fact]
    public async Task Verify_WithAnInvalidFormat_ReturnsTheResultWithoutStamping()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Bad VAT", country: "IT", configure: c => c.SetFiscalIdentifiers("12345678901", null, null, null));

        using var response = await http.PostAsJsonAsync(VerifyPath(contact), new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(data.GetProperty("lookup").GetProperty("valid_format").GetBoolean());
        Assert.False(data.GetProperty("lookup").GetProperty("verified").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("fiscal_verified_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("fiscal_verification_source").ValueKind);
    }

    [Fact]
    public async Task Verify_SwissContact_PrefersTheUidAndFallsBackToTheVat()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var withUid = await factory.AddContactAsync(world.Tenant, "Uid", country: "CH", configure: c => c.SetFiscalIdentifiers("bad", null, ValidSwissUid, null));
        var withVat = await factory.AddContactAsync(world.Tenant, "Vat", country: "CH", configure: c => c.SetFiscalIdentifiers("CHE-116.281.710 MWST", null, null, null));

        using var uid = await http.PostAsJsonAsync(VerifyPath(withUid), new { });
        using var vat = await http.PostAsJsonAsync(VerifyPath(withVat), new { });
        var uidLookup = (await uid.ReadJsonAsync()).GetProperty("data").GetProperty("lookup");
        var vatLookup = (await vat.ReadJsonAsync()).GetProperty("data").GetProperty("lookup");

        Assert.Equal("uid", uidLookup.GetProperty("identifier_type").GetString());
        Assert.Equal("CHE116281710", uidLookup.GetProperty("identifier").GetString());
        Assert.True(uidLookup.GetProperty("valid_format").GetBoolean());
        Assert.Equal("vat", vatLookup.GetProperty("identifier_type").GetString());
        Assert.Equal("CHE116281710MWST", vatLookup.GetProperty("identifier").GetString());
        Assert.True(vatLookup.GetProperty("valid_format").GetBoolean());
    }

    [Fact]
    public async Task Verify_RejectsUnsupportedCountriesAndMissingIdentifiers()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var german = await factory.AddContactAsync(world.Tenant, "German", country: "DE", configure: c => c.SetFiscalIdentifiers("DE123456789", null, null, null));
        var empty = await factory.AddContactAsync(world.Tenant, "Empty", country: "IT");
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign", country: "IT", configure: c => c.SetFiscalIdentifiers(ValidItalianVat, null, null, null));

        using var unsupported = await http.PostAsJsonAsync(VerifyPath(german), new { });
        using var missing = await http.PostAsJsonAsync(VerifyPath(empty), new { });
        using var unknown = await http.PostAsJsonAsync(VerifyPath(Guid.CreateVersion7()), new { });
        using var otherTenant = await http.PostAsJsonAsync(VerifyPath(foreign), new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsupported.StatusCode);
        Assert.Equal("fiscal_country_unsupported", (await unsupported.ReadJsonAsync()).Code());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal("fiscal_identifier_missing", (await missing.ReadJsonAsync()).Code());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherTenant.StatusCode);
    }

    [Fact]
    public async Task Lookup_ChecksTheFormatOfTheIdentifier()
    {
        var (client, _) = await SeedAsync();
        using var http = client;

        using var italian = await http.PostAsJsonAsync(Lookup, new { country = "it", vat_number = " 007.431.10157 " });
        using var swiss = await http.PostAsJsonAsync(Lookup, new { country = "CH", uid_number = ValidSwissUid });
        using var both = await http.PostAsJsonAsync(Lookup, new { country = "IT", vat_number = ValidItalianVat, uid_number = "ignored" });
        using var invalid = await http.PostAsJsonAsync(Lookup, new { country = "IT", vat_number = "1" });
        using var badSwiss = await http.PostAsJsonAsync(Lookup, new { country = "CH", uid_number = "CHE-116.281.711" });
        var italianData = (await italian.ReadJsonAsync()).GetProperty("data");
        var swissData = (await swiss.ReadJsonAsync()).GetProperty("data");
        var bothData = (await both.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, italian.StatusCode);
        Assert.Equal("IT", italianData.GetProperty("country").GetString());
        Assert.Equal("vat", italianData.GetProperty("identifier_type").GetString());
        Assert.Equal(ValidItalianVat, italianData.GetProperty("identifier").GetString());
        Assert.True(italianData.GetProperty("valid_format").GetBoolean());
        Assert.Equal("uid", swissData.GetProperty("identifier_type").GetString());
        Assert.Equal("CHE116281710", swissData.GetProperty("identifier").GetString());
        Assert.True(swissData.GetProperty("valid_format").GetBoolean());
        Assert.Equal("vat", bothData.GetProperty("identifier_type").GetString());
        Assert.Equal(HttpStatusCode.OK, invalid.StatusCode);
        Assert.False((await invalid.ReadJsonAsync()).GetProperty("data").GetProperty("valid_format").GetBoolean());
        Assert.False((await badSwiss.ReadJsonAsync()).GetProperty("data").GetProperty("valid_format").GetBoolean());
    }

    [Fact]
    public async Task Lookup_InvalidPayloads_AreValidationProblems()
    {
        var (client, _) = await SeedAsync();
        using var http = client;

        using var missing = await http.PostAsJsonAsync(Lookup, new { });
        using var unsupported = await http.PostAsJsonAsync(Lookup, new { country = "DE", vat_number = "1" });
        using var tooLong = await http.PostAsJsonAsync(Lookup, new { country = "IT", vat_number = new string('1', 31), uid_number = new string('2', 31) });
        using var types = await http.PostAsJsonAsync(Lookup, new { country = 5, vat_number = 7 });
        using var onlyCountry = await http.PostAsJsonAsync(Lookup, new { country = "IT", uid_number = ValidSwissUid });

        var missingBody = await missing.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        foreach (var field in new[] { "country", "vat_number", "uid_number" })
        {
            Assert.True(missingBody.HasError(field), field);
        }

        Assert.True((await unsupported.ReadJsonAsync()).HasError("country"));
        var longBody = await tooLong.ReadJsonAsync();
        Assert.True(longBody.HasError("vat_number"));
        Assert.True(longBody.HasError("uid_number"));
        var typeBody = await types.ReadJsonAsync();
        Assert.True(typeBody.HasError("country"));
        Assert.True(typeBody.HasError("vat_number"));
        Assert.Equal(HttpStatusCode.OK, onlyCountry.StatusCode);
    }

    private static string VerifyPath(Guid contact) => $"{CrmApiExtensions.Contacts}/{contact}/fiscal/verify";

    private async Task<(HttpClient Client, CatalogWorld World)> SeedAsync()
    {
        var world = await factory.SeedCrmWorldAsync("Fiscal");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world);
    }
}
