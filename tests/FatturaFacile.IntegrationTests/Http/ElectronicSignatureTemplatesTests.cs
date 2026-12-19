// <copyright file="ElectronicSignatureTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SignatureTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The signature templates of the electronic signature module: their CRUD, the policy of a document, the lookups of the forms and the
/// envelopes that are made from a template.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ElectronicSignatureTemplatesTests(SignatureFactory factory) : IClassFixture<SignatureFactory>
{
    private const string Templates = Root + "/templates";

    [Fact]
    public async Task Template_IsCreatedListedReplacedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigTplCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Templates, Body("Orders", "purchase_order", "FEA", ("reminder_days", (IReadOnlyList<int>)[5, 2, 5]), ("min_amount", 1000.456m), ("amount_currency", "CHF")));
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetString()!;
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("purchase_order", data.GetProperty("document_type").GetString());
        Assert.Equal("FEA", data.GetProperty("required_level").GetString());
        Assert.Equal([2, 5], data.GetProperty("reminder_days").EnumerateArray().Select(n => n.GetInt32()));
        Assert.Equal(1000.46m, data.GetProperty("min_amount").GetDecimal());
        Assert.Equal("CHF", data.GetProperty("amount_currency").GetString());
        Assert.True(data.GetProperty("is_active").GetBoolean());

        using var replaced = await client.PutAsJsonAsync($"{Templates}/{id}", Body("Orders v2", "quote", "FES", ("routing_mode", "parallel"), ("expiration_days", 30), ("is_active", false)));
        var replacedData = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal("Orders v2", replacedData.GetProperty("name").GetString());
        Assert.Equal("parallel", replacedData.GetProperty("routing_mode").GetString());
        Assert.Equal(30, replacedData.GetProperty("expiration_days").GetInt32());
        Assert.Empty(replacedData.GetProperty("reminder_days").EnumerateArray());
        Assert.False(replacedData.GetProperty("is_active").GetBoolean());

        using var list = await client.GetAtAsync(Templates);
        Assert.Contains((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));

        using var deleted = await client.DeleteAtAsync($"{Templates}/{id}");
        using var gone = await client.DeleteAtAsync($"{Templates}/{id}");
        using var missing = await client.PutAsJsonAsync($"{Templates}/{id}", Body("Back", "quote", "FES"));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("signature_template_not_found", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Template_RefusesInvalidBodies_AndProvidersThatDoNotExist()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigTplInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Templates, new { });
        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var key in new[] { "name", "document_type", "required_level", "jurisdiction", "routing_mode", "expiration_days", "is_active" })
        {
            Assert.True(emptyBody.HasError(key), key);
        }

        using var bad = await client.PostAsJsonAsync(Templates, new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = new string('n', 161),
            ["document_type"] = "memo",
            ["required_level"] = "FEX",
            ["jurisdiction"] = "mars",
            ["routing_mode"] = "diagonal",
            ["expiration_days"] = 91,
            ["reminder_days"] = new[] { 1, 2, 3, 4, 5, 99 },
            ["min_amount"] = -5,
            ["amount_currency"] = "USD",
            ["is_active"] = true,
            ["provider_config_id"] = "not-a-uuid",
        });
        var badBody = await bad.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var key in new[] { "name", "document_type", "required_level", "jurisdiction", "routing_mode", "expiration_days", "reminder_days", "min_amount", "amount_currency", "provider_config_id" })
        {
            Assert.True(badBody.HasError(key), key);
        }

        using var ghost = await client.PostAsJsonAsync(Templates, Body("Ghost", "quote", "FES", ("provider_config_id", Guid.NewGuid().ToString())));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ghost.StatusCode);
        Assert.Equal("signature_provider_not_found", (await ghost.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Template_PointsToAProvider_UntilTheProviderIsDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigTplProvider");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var provider = await client.PostAsJsonAsync(Root + "/providers", new { provider = "native", jurisdiction = "BOTH", name = "Main", is_sandbox = true, is_active = true, is_default = false });
        var providerId = (await provider.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;

        using var created = await client.PostAsJsonAsync(Templates, Body("Linked", "quote", "FES", ("provider_config_id", providerId)));
        var createdData = (await created.ReadJsonAsync()).GetProperty("data");
        var templateId = createdData.GetProperty("id").GetString()!;
        Assert.Equal(providerId, createdData.GetProperty("provider_config_id").GetString());

        using var deleted = await client.DeleteAtAsync($"{Root}/providers/{providerId}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        using var list = await client.GetAtAsync(Templates);
        var row = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(r.Id(), templateId, StringComparison.Ordinal));
        Assert.True(!row.TryGetProperty("provider_config_id", out var link) || link.ValueKind == JsonValueKind.Null);
    }

    [Fact]
    public async Task Policy_TightensTheStatutoryFloor_WithTheTemplateThatApplies()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigPolicy2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var template = await client.PostAsJsonAsync(Templates, Body("Strict orders", "purchase_order", "FEQ", ("min_amount", 1000m)));
        Assert.Equal(HttpStatusCode.Created, template.StatusCode);
        using var weak = await client.PostAsJsonAsync(Templates, Body("Weak contracts", "employment_contract", "FES"));
        Assert.Equal(HttpStatusCode.Created, weak.StatusCode);

        (string Type, string? Amount, string Level, string? Name)[] cases =
        [
            ("purchase_order", "1500", "FEQ", "Strict orders"),
            ("purchase_order", "500", "FES", null),
            ("purchase_order", "6000", "FEQ", "Strict orders"),
            ("purchase_order", null, "FES", null),
            ("employment_contract", null, "FEQ", "Weak contracts"),
            ("quote", "100000", "FES", null),
        ];
        foreach (var (type, amount, level, name) in cases)
        {
            using var response = await client.GetAtAsync($"{Root}/policy?document_type={type}" + (amount is null ? string.Empty : $"&amount={amount}"));
            var body = await response.ReadJsonAsync();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(level, body.GetProperty("meta").GetProperty("minimum_level").GetString());
            if (name is null)
            {
                Assert.True(!body.TryGetProperty("data", out var data) || data.ValueKind == JsonValueKind.Null);
            }
            else
            {
                Assert.Equal(name, body.GetProperty("data").GetProperty("name").GetString());
            }
        }

        foreach (var query in new[] { "amount=10", "document_type=memo", "document_type=quote&amount=abc", "document_type=quote&amount=-1", "document_type=quote&amount=1000000000000" })
        {
            using var response = await client.GetAtAsync($"{Root}/policy?{query}");
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }

    [Fact]
    public async Task Policy_IsEnforcedOnEveryEnvelope_EvenWithoutNamingTheTemplate()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigPolicyEnforced");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var template = await client.PostAsJsonAsync(Templates, Body("Small orders", "purchase_order", "FEA", ("min_amount", 100m)));
        Assert.Equal(HttpStatusCode.Created, template.StatusCode);
        object[] simple = [new { full_name = "Buyer", email = Mail("buyer") }];

        using var tooWeak = await client.PostAsJsonAsync($"{Root}/envelopes", new { signable_type = "purchase_order", signable_id = FakeSignableDocumentSource.SmallOrder, required_level = "FES", jurisdiction = "eIDAS", recipients = simple });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooWeak.StatusCode);
        Assert.Equal("signature_level_below_policy", (await tooWeak.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Envelope_FromATemplate_TakesItsDefaults_AndRefusesAWrongOne()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigTplEnvelope");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await CreateTemplateAsync(client, Body("Uploads", "upload", "FEA", ("routing_mode", "parallel"), ("expiration_days", 30), ("reminder_days", (IReadOnlyList<int>)[2, 5])));
        var quote = await CreateTemplateAsync(client, Body("Quotes", "quote", "FES"));
        var off = await CreateTemplateAsync(client, Body("Off", "upload", "FES", ("is_active", false)));
        var first = Mail("first");
        var second = Mail("second");
        const string phone = "+41791230003";

        using var created = await client.PostEnvelopeAsync(UploadFields(
            [.. Recipient(0, "First", first, phone: phone, method: "sms_otp"), .. Recipient(1, "Second", second, phone: phone, method: "sms_otp")],
            send: true,
            level: "FEA",
            extra: ("template_id", template)));
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("parallel", data.GetProperty("routing_mode").GetString());
        Assert.Equal("pending", data.RecipientOf(first).GetProperty("status").GetString());
        Assert.Equal("pending", data.RecipientOf(second).GetProperty("status").GetString());
        var days = (DateTime.Parse(data.GetProperty("expires_at").GetString()!, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal) - DateTime.UtcNow).TotalDays;
        Assert.InRange(days, 29d, 30.1d);

        using var weaker = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Weak", Mail("weak")), send: false, level: "FES", extra: ("template_id", template)));
        Assert.Equal("signature_level_below_policy", (await weaker.ReadJsonAsync()).GetProperty("code").GetString());

        using var otherKind = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Kind", Mail("kind")), send: false, extra: ("template_id", quote)));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherKind.StatusCode);
        Assert.Equal("signature_template_type_mismatch", (await otherKind.ReadJsonAsync()).GetProperty("code").GetString());

        using var inactive = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Off", Mail("off")), send: false, extra: ("template_id", off)));
        Assert.Equal("signature_template_inactive", (await inactive.ReadJsonAsync()).GetProperty("code").GetString());

        using var explicitRouting = await client.PostEnvelopeAsync(UploadFields([.. Recipient(0, "A", Mail("a"), phone: phone, method: "sms_otp", order: 1), .. Recipient(1, "B", Mail("b"), phone: phone, method: "sms_otp", order: 2)], send: false, level: "FEA", routing: "sequential", ("template_id", template)));
        Assert.Equal("sequential", (await explicitRouting.ReadJsonAsync()).GetProperty("data").GetProperty("routing_mode").GetString());
    }

    [Fact]
    public async Task Lookups_ListTheAllowedValues_TheCapabilitiesAndWhatIsInUse()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigLookups");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var active = await client.PostAsJsonAsync(Root + "/providers", new { provider = "native", jurisdiction = "BOTH", name = "Live", is_sandbox = false, is_active = true, is_default = true });
        using var inactive = await client.PostAsJsonAsync(Root + "/providers", new { provider = "native", jurisdiction = "BOTH", name = "Dormant", is_sandbox = true, is_active = false, is_default = false });
        await CreateTemplateAsync(client, Body("Live template", "quote", "FES"));
        await CreateTemplateAsync(client, Body("Dormant template", "quote", "FES", ("is_active", false)));

        using var response = await client.GetAtAsync($"{Root}/lookups");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["FES", "FEA", "FEQ"], data.GetProperty("levels").EnumerateArray().Select(n => n.GetString()));
        Assert.Equal(2, data.GetProperty("routing_modes").GetArrayLength());
        Assert.Equal(7, data.GetProperty("capabilities").GetArrayLength());
        Assert.Single(data.GetProperty("capabilities").EnumerateArray(), c => c.GetProperty("available").GetBoolean());
        Assert.Equal(7, data.GetProperty("signable_types").GetArrayLength());
        Assert.Equal(7, data.GetProperty("auth_methods").GetArrayLength());
        Assert.Equal(4, data.GetProperty("roles").GetArrayLength());
        Assert.Equal(3, data.GetProperty("jurisdictions").GetArrayLength());
        Assert.Equal(["Live"], data.GetProperty("providers").EnumerateArray().Select(p => p.GetProperty("name").GetString()));
        Assert.Equal(["Live template"], data.GetProperty("templates").EnumerateArray().Select(p => p.GetProperty("name").GetString()));
    }

    [Fact]
    public async Task Routes_AreGuarded_AndOtherTenantsCannotSeeTheTemplates()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigTplGuardA");
        var foreign = await factory.SeedPurchasesWorldAsync("SigTplGuardB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var outsider = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await CreateTemplateAsync(client, Body("Guarded", "quote", "FES"));

        using var readerList = await reader.GetAtAsync(Templates);
        using var readerLookups = await reader.GetAtAsync($"{Root}/lookups");
        using var readerPolicy = await reader.GetAtAsync($"{Root}/policy?document_type=quote");
        using var readerCreate = await reader.PostAsJsonAsync(Templates, Body("Reader", "quote", "FES"));
        using var readerUpdate = await reader.PutAsJsonAsync($"{Templates}/{id}", Body("Reader", "quote", "FES"));
        using var readerDelete = await reader.DeleteAtAsync($"{Templates}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Templates);
        using var anonymousLookups = await anonymous.GetAtAsync($"{Root}/lookups");
        using var foreignUpdate = await outsider.PutAsJsonAsync($"{Templates}/{id}", Body("Foreign", "quote", "FES"));
        using var foreignDelete = await outsider.DeleteAtAsync($"{Templates}/{id}");
        using var foreignList = await outsider.GetAtAsync(Templates);

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerLookups.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerPolicy.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousLookups.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.DoesNotContain((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));
    }

    private static string Mail(string tag) => $"{tag}-{Guid.NewGuid():N}@sign.test";

    private static Dictionary<string, object?> Body(string name, string type, string level, params (string Key, object? Value)[] overrides)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = name,
            ["document_type"] = type,
            ["required_level"] = level,
            ["jurisdiction"] = "eIDAS",
            ["provider_config_id"] = null,
            ["routing_mode"] = "sequential",
            ["expiration_days"] = 14,
            ["reminder_days"] = null,
            ["min_amount"] = null,
            ["amount_currency"] = null,
            ["is_active"] = true,
        };
        foreach (var (key, value) in overrides)
        {
            body[key] = value;
        }

        return body;
    }

    private static async Task<string> CreateTemplateAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Templates, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }
}
