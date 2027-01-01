// <copyright file="SupplierMasterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The supplier master, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierMasterTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/procurement/supplier-master";

    /// <summary>The policy is read, validated and saved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreValidatedAndSaved()
    {
        var world = await factory.SeedProcurementWorldAsync("SmSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var shown = await client.GetAtAsync(Root + "/settings");
        using var saved = await client.PutJsonAsync(Root + "/settings", Settings("block", 35));
        using var wrong = await client.PutJsonAsync(Root + "/settings", Settings("warn", 90));

        Assert.Equal("warn", (await shown.DataAsync()).GetProperty("block_mode_create").GetString());
        Assert.Equal("block", (await saved.DataAsync()).GetProperty("block_mode_create").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
    }

    /// <summary>Master data, certificates, rating and the registry work together.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ProfileCertificatesRatingAndRegistry()
    {
        var world = await factory.SeedProcurementWorldAsync("SmProfile");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SM-1", "Alpha SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var one = $"{Root}/suppliers/{supplier}";

        using var saved = await client.PutJsonAsync(one + "/profile", new
        {
            country_code = "CH",
            legal_name = "Alpha SA",
            supplier_type = "goods",
            uid_number = "CHE116281710 MWST",
            iban = "CH93 0076 2011 6238 5295 7",
            qualification_status = "qualified",
            addresses = new[] { new { address_type = "headquarters", street = "Via 1", postal_code = "6900", city = "Lugano", country_code = "CH", is_primary = true } },
            contacts = new[] { new { contact_type = "commercial", name = "Anna" } },
        });
        using var invalid = await client.PutJsonAsync(one + "/profile", new { country_code = "CH", legal_name = "x", supplier_type = "goods", uid_number = "CHE-1" });
        using var added = await client.PostJsonAsync(one + "/certifications", new { document_type = "rc_insurance", expires_at = "2099-01-01", certificate_number = "P-1" });
        var certificate = (await added.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        using var verified = await client.PostJsonAsync($"{Root}/certifications/{certificate}/verify", new { status = "verified" });
        using var updated = await client.PutJsonAsync($"{Root}/certifications/{certificate}", new { notes = "ok" });
        using var vault = await client.GetAtAsync(one + "/certifications");
        using var rating = await client.GetAtAsync(one + "/rating");
        using var recalculated = await client.PostAtAsync(one + "/rating/recalculate");
        using var history = await client.GetAtAsync(one + "/rating/history");
        using var all = await client.PostAtAsync(Root + "/ratings/recalculate");
        using var listed = await client.GetAtAsync(Root + "/suppliers?country=CH&search=alpha&per_page=10");
        using var csv = await client.GetAtAsync(Root + "/export?format=csv");
        using var removed = await client.DeleteAtAsync($"{Root}/certifications/{certificate}");

        var profile = await saved.DataAsync();
        Assert.Equal("CHE-116.281.710 MWST", profile.GetProperty("vat_number").GetString());
        Assert.Equal("qualified", profile.GetProperty("master_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("verified", (await verified.DataAsync()).GetProperty("verification_status").GetString());
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("CH", (await vault.ReadJsonAsync()).GetProperty("country_code").GetString());
        Assert.True((await rating.DataAsync()).GetProperty("rated").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, recalculated.StatusCode);
        Assert.NotEqual(0, (await history.DataAsync()).GetArrayLength());
        Assert.Equal(1, (await all.DataAsync()).GetProperty("rated").GetInt32());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    /// <summary>A questionnaire is started, answered, submitted and approved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Onboarding_RunsToApproval()
    {
        var world = await factory.SeedProcurementWorldAsync("SmOnboarding");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SM-2", "Beta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var started = await client.PostAtAsync($"{Root}/suppliers/{supplier}/onboarding");
        var onboarding = await started.DataAsync(HttpStatusCode.Created);
        var id = onboarding.GetProperty("id").GetGuid();
        using var early = await client.PostAtAsync($"{Root}/onboardings/{id}/submit");
        var answers = onboarding.GetProperty("questions").EnumerateArray()
            .Select(q => new { question_id = q.GetProperty("id").GetGuid(), value = Answer(q), evidence_attachment_id = Guid.NewGuid() })
            .ToArray();
        using var answered = await client.PutJsonAsync($"{Root}/onboardings/{id}/answers", new { answers });
        using var submitted = await client.PostAtAsync($"{Root}/onboardings/{id}/submit");
        using var noNotes = await client.PostJsonAsync($"{Root}/onboardings/{id}/decision", new { decision = "reject" });
        using var approved = await client.PostJsonAsync($"{Root}/onboardings/{id}/decision", new { decision = "approve" });
        using var shown = await client.GetAtAsync($"{Root}/suppliers/{supplier}/onboarding");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, answered.StatusCode);
        Assert.Equal("submitted", (await submitted.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noNotes.StatusCode);
        Assert.Equal("approved", (await approved.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(64, (await shown.DataAsync()).GetProperty("signoff").GetProperty("digest").GetString()!.Length);
    }

    /// <summary>A blocked supplier gets no order until an override is granted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Overrides_LiftTheOrderBlock()
    {
        var world = await factory.SeedProcurementWorldAsync("SmBlock");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SM-3", "Gamma");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var one = $"{Root}/suppliers/{supplier}";
        using var saved = await client.PutJsonAsync(Root + "/settings", Settings("block", 35));

        using var refused = await client.PostJsonAsync(ProcurementOrdersTestSupport.OrdersRoot, ProcurementOrdersTestSupport.ValidOrderBody(supplier));
        using var eligibility = await client.GetAtAsync(one + "/po-eligibility?stage=create");
        using var shortReason = await client.PostJsonAsync(one + "/overrides", new { actions = new[] { "create" }, reason = "short" });
        using var granted = await client.PostJsonAsync(one + "/overrides", new { actions = new[] { "create" }, reason = "Urgent replacement part" });
        var id = (await granted.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        using var created = await client.PostJsonAsync(ProcurementOrdersTestSupport.OrdersRoot, ProcurementOrdersTestSupport.ValidOrderBody(supplier));
        using var listed = await client.GetAtAsync(one + "/overrides");
        using var revoked = await client.PostAtAsync($"{Root}/overrides/{id}/revoke");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.False((await eligibility.DataAsync()).GetProperty("eligible").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortReason.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.False((await revoked.DataAsync()).GetProperty("active").GetBoolean());
    }

    /// <summary>Identifiers are checked, and the registries report when they cannot answer.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReferenceEndpoints()
    {
        var world = await factory.SeedProcurementWorldAsync("SmReference");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var types = await client.GetAtAsync(Root + "/certification-types");
        using var check = await client.PostJsonAsync(Root + "/validate-identifier", new { type = "partita_iva", value = "00743110157" });
        using var zefix = await client.PostJsonAsync(Root + "/lookups/zefix", new { uid = "CHE-116.281.710" });
        using var vies = await client.PostJsonAsync(Root + "/lookups/vies", new { country_code = "IT", vat_number = "123" });
        using var missing = await client.GetAtAsync($"{Root}/suppliers/{Guid.NewGuid()}/profile");

        Assert.Equal("durc", (await types.DataAsync()).GetProperty("IT").GetProperty("required")[0].GetString());
        Assert.True((await check.DataAsync()).GetProperty("valid").GetBoolean());
        Assert.Equal("unavailable", (await zefix.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("invalid_format", (await vies.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static object Settings(string mode, int weightOtif) => new
    {
        weight_otif = weightOtif,
        weight_quality = 30,
        weight_price = 15,
        weight_compliance = 20,
        minimum_score = 50,
        tier_a_threshold = 90,
        tier_b_threshold = 75,
        tier_c_threshold = 60,
        block_mode_create = mode,
        block_mode_approve = "warn",
        block_mode_issue = "warn",
        block_on_certifications = true,
        block_on_rating = true,
        block_on_status = true,
        alert_days = new[] { 30, 15, 0 },
        otif_tolerance_days = 0,
        otif_tolerance_percent = 0,
        evaluation_months = 12,
    };

    private static object Answer(JsonElement question) => question.GetProperty("question_type").GetString() switch
    {
        "single_choice" => question.GetProperty("options")[0].GetProperty("value").GetString()!,
        "multiple_choice" => new[] { "audit" },
        "numeric" => 1,
        _ => true,
    };
}
