// <copyright file="AiCognitiveFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiCognitiveFlowTests(AiGatewayFactory factory) : IClassFixture<AiGatewayFactory>
{
    private const string Root = AiCognitiveTestSupport.Root;

    private const string ContactAnswer = /*lang=json,strict*/ "{\"company_name\":\"Rossi SA\",\"country\":\"CH\",\"email\":\"info@rossi.test\",\"overall_confidence\":0.9}";

    private static readonly object ExtractBody = new { kind = "contact", source_type = "email", text = "Please create the customer Rossi SA in Zurich." };

    [Fact]
    public async Task Settings_ShowEveryWorkflowAndTheSupportedProviders()
    {
        var world = await factory.SeedAiWorldAsync("SettingsShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/settings");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Empty(data.GetProperty("providers").EnumerateArray());
        Assert.Equal(Domain.AiCognitive.SuggestionKinds.Workflows.Count, data.GetProperty("rules").GetArrayLength());
        Assert.True(data.GetProperty("supported_providers").GetArrayLength() >= 4);
        Assert.False(data.GetProperty("external_providers_allowed").GetBoolean());
        Assert.Contains("confidential_pii", data.GetProperty("data_classifications").EnumerateArray().Select(e => e.GetString()));
    }

    [Fact]
    public async Task Provider_IsConfiguredAndItsKeyIsNeverReturned()
    {
        var world = await factory.SeedAiWorldAsync("Provider");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { is_enabled = true, is_default = true, max_data_classification = "internal", pii_masking_enabled = true, api_key = "sk-very-secret-key", label = "Local" };

        using var saved = await owner.PutAsJsonAsync(Root + "/settings/providers/ollama", body);
        var savedText = await saved.Content.ReadAsStringAsync();
        using var kept = await owner.PutAsJsonAsync(Root + "/settings/providers/ollama", new { is_enabled = false, is_default = false, max_data_classification = "public", pii_masking_enabled = false });
        using var settings = await owner.GetAtAsync(Root + "/settings");
        var settingsText = await settings.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.DoesNotContain("sk-very-secret-key", savedText, StringComparison.Ordinal);
        Assert.True(JsonElement.Parse(savedText).GetProperty("data").GetProperty("has_api_key").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, kept.StatusCode);
        Assert.True((await kept.ReadJsonAsync()).GetProperty("data").GetProperty("has_api_key").GetBoolean());
        Assert.DoesNotContain("sk-very-secret-key", settingsText, StringComparison.Ordinal);
        Assert.Single(JsonElement.Parse(settingsText).GetProperty("data").GetProperty("providers").EnumerateArray());
    }

    [Fact]
    public async Task Provider_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedAiWorldAsync("ProviderInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await owner.PutAsJsonAsync(Root + "/settings/providers/nope", new { is_enabled = true, max_data_classification = "internal" });
        using var classification = await owner.PutAsJsonAsync(Root + "/settings/providers/ollama", new { is_enabled = true, is_default = false, max_data_classification = "secret", pii_masking_enabled = true });
        using var endpoint = await owner.PutAsJsonAsync(Root + "/settings/providers/ollama", new { is_enabled = true, is_default = false, max_data_classification = "internal", pii_masking_enabled = true, endpoint = "not a url" });
        using var empty = await owner.PutAsJsonAsync(Root + "/settings/providers/ollama", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, classification.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, endpoint.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
    }

    [Fact]
    public async Task Rule_IsConfiguredAndShownInTheSettings()
    {
        var world = await factory.SeedAiWorldAsync("Rule");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { is_enabled = true, auto_approve_enabled = true, auto_approve_min_confidence = 0.9, max_auto_amount = 500, data_classification = "internal" };

        using var saved = await owner.PutAsJsonAsync(Root + "/settings/rules/extraction_contact", body);
        using var settings = await owner.GetAtAsync(Root + "/settings");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.True((await saved.ReadJsonAsync()).GetProperty("data").GetProperty("auto_approve_enabled").GetBoolean());
        var rule = (await settings.ReadJsonAsync()).GetProperty("data").GetProperty("rules").EnumerateArray()
            .Single(r => string.Equals(r.GetProperty("workflow").GetString(), "extraction_contact", StringComparison.Ordinal));
        Assert.True(rule.GetProperty("auto_approve_enabled").GetBoolean());
    }

    [Fact]
    public async Task Rule_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedAiWorldAsync("RuleInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var valid = new { is_enabled = true, auto_approve_enabled = false, auto_approve_min_confidence = 0.95, data_classification = "internal" };

        using var unknown = await owner.PutAsJsonAsync(Root + "/settings/rules/nope", valid);
        using var low = await owner.PutAsJsonAsync(Root + "/settings/rules/extraction_contact", new { is_enabled = true, auto_approve_enabled = false, auto_approve_min_confidence = 0.1, data_classification = "internal" });
        using var empty = await owner.PutAsJsonAsync(Root + "/settings/rules/extraction_contact", new { });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("ai_workflow_not_found", await unknown.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, low.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
    }

    [Fact]
    public async Task Extract_StoresAnOpenSuggestionThatTheCompanyCanReview()
    {
        var world = await factory.SeedAiWorldAsync("Extract");
        factory.Gateway.Answer = ContactAnswer;
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var created = await sales.PostAsJsonAsync(Root + "/suggestions/extract", ExtractBody);
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var show = await sales.GetAtAsync($"{Root}/suggestions/{id}");
        using var list = await sales.GetAtAsync(Root + "/suggestions?status=pending&kind=contact");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var data = (await show.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("pending", data.GetProperty("status").GetString());
        Assert.Equal("contact", data.GetProperty("kind").GetString());
        var listed = await list.ReadJsonAsync();
        Assert.Contains(id, listed.Ids());
        Assert.True(listed.GetProperty("meta").TryGetProperty("open_by_kind", out _));
    }

    [Fact]
    public async Task Extract_WithIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedAiWorldAsync("Idempotency");
        factory.Gateway.Answer = ContactAnswer;
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var key = "ai-" + Guid.NewGuid().ToString("N");
        var body = new { kind = "contact", source_type = "email", text = "Please create the customer Rossi SA in Zurich." };

        using var first = await sales.PostIdempotentAsync(Root + "/suggestions/extract", body, key);
        using var replay = await sales.PostIdempotentAsync(Root + "/suggestions/extract", body, key);
        using var reused = await sales.PostIdempotentAsync(Root + "/suggestions/extract", new { other = 1 }, key);

        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", await reused.ProblemCodeAsync());
    }

    [Fact]
    public async Task Extract_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedAiWorldAsync("ExtractInvalid");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var empty = await sales.PostAsJsonAsync(Root + "/suggestions/extract", new { });
        using var kind = await sales.PostAsJsonAsync(Root + "/suggestions/extract", new { kind = "anomaly", source_type = "email", text = "Long enough text to read." });
        using var shortText = await sales.PostAsJsonAsync(Root + "/suggestions/extract", new { kind = "contact", source_type = "email", text = "short" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kind.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortText.StatusCode);
    }

    [Fact]
    public async Task Approve_ExecutesTheSuggestionAndClosesIt()
    {
        var world = await factory.SeedAiWorldAsync("Approve");
        var plain = await factory.AddAiSuggestionAsync(world.Tenant);
        var edited = await factory.AddAiSuggestionAsync(world.Tenant);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var approved = await sales.PostAsJsonAsync($"{Root}/suggestions/{plain}/approve", new { feedback = "looks right" });
        using var correction = await sales.PostAsJsonAsync($"{Root}/suggestions/{edited}/approve", new { edited_payload = new { company_name = "Bianchi AG", country = "CH" } });
        using var again = await sales.PostAsJsonAsync($"{Root}/suggestions/{plain}/approve", new { });

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("approved", (await approved.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("edited_approved", (await correction.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("ai_suggestion_closed", await again.ProblemCodeAsync());
    }

    [Fact]
    public async Task Approve_OfAnIncompleteProposal_IsRefusedAndKeepsTheSuggestionOpen()
    {
        var world = await factory.SeedAiWorldAsync("ApproveIncomplete");
        var suggestion = await factory.AddAiSuggestionAsync(world.Tenant, payloadJson: /*lang=json,strict*/ "{\"company_name\":\"No Country SA\"}");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var response = await sales.PostAsJsonAsync($"{Root}/suggestions/{suggestion}/approve", new { });
        using var show = await sales.GetAtAsync($"{Root}/suggestions/{suggestion}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("ai_proposal_incomplete", await response.ProblemCodeAsync());
        Assert.Equal("pending", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Reject_NeedsAReasonAndClosesTheSuggestion()
    {
        var world = await factory.SeedAiWorldAsync("Reject");
        var suggestion = await factory.AddAiSuggestionAsync(world.Tenant);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var withoutReason = await sales.PostAsJsonAsync($"{Root}/suggestions/{suggestion}/reject", new { });
        using var rejected = await sales.PostAsJsonAsync($"{Root}/suggestions/{suggestion}/reject", new { reason = "Wrong customer" });
        using var again = await sales.PostAsJsonAsync($"{Root}/suggestions/{suggestion}/reject", new { reason = "Wrong customer" });
        using var missing = await sales.PostAsJsonAsync($"{Root}/suggestions/{Guid.CreateVersion7()}/reject", new { reason = "Wrong customer" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutReason.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task List_FiltersPagesAndOffersValues()
    {
        var world = await factory.SeedAiWorldAsync("List");
        _ = await factory.AddAiSuggestionAsync(world.Tenant);
        _ = await factory.AddAiSuggestionAsync(world.Tenant, "sales_quote", "{}");
        _ = await factory.AddAiSuggestionAsync(world.Tenant, status: "rejected");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await owner.GetAtAsync(Root + "/suggestions");
        using var pending = await owner.GetAtAsync(Root + "/suggestions?status=pending");
        using var quotes = await owner.GetAtAsync(Root + "/suggestions?kind=sales_quote");
        using var paged = await owner.GetAtAsync(Root + "/suggestions?per_page=1");
        using var badStatus = await owner.GetAtAsync(Root + "/suggestions?status=nope");
        using var badPriority = await owner.GetAtAsync(Root + "/suggestions?priority=nope");

        // Without a status the queue holds the open suggestions only
        Assert.Equal(2, (await all.ReadJsonAsync()).Ids().Length);
        Assert.Equal(2, (await pending.ReadJsonAsync()).Ids().Length);
        Assert.Single((await quotes.ReadJsonAsync()).Ids());
        Assert.Single((await paged.ReadJsonAsync()).Ids());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPriority.StatusCode);
    }

    [Fact]
    public async Task UsageAudit_SummarisesTheUseAndVerifiesTheChain()
    {
        var world = await factory.SeedAiWorldAsync("Audit");
        var suggestion = await factory.AddAiSuggestionAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var rejected = await owner.PostAsJsonAsync($"{Root}/suggestions/{suggestion}/reject", new { reason = "Duplicate" });
        using var rule = await owner.PutAsJsonAsync(Root + "/settings/rules/extraction_contact", new { is_enabled = true, auto_approve_enabled = false, auto_approve_min_confidence = 0.95, data_classification = "internal" });

        using var audit = await owner.GetAtAsync(Root + "/usage-audit?verify_chain=true");
        using var filtered = await owner.GetAtAsync(Root + "/usage-audit?event_type=suggestion_rejected&from=2020-01-01&to=2099-12-31");
        using var badDate = await owner.GetAtAsync(Root + "/usage-audit?from=yesterday");
        using var badFlag = await owner.GetAtAsync(Root + "/usage-audit?verify_chain=maybe");

        Assert.Equal(HttpStatusCode.OK, audit.StatusCode);
        var data = (await audit.ReadJsonAsync()).GetProperty("data");
        Assert.True(data.GetProperty("chain").GetProperty("valid").GetBoolean());
        Assert.True(data.GetProperty("chain").GetProperty("checked").GetInt32() >= 2);
        Assert.True(data.GetProperty("audit").GetArrayLength() >= 2);
        Assert.Equal(HttpStatusCode.OK, filtered.StatusCode);
        Assert.All((await filtered.ReadJsonAsync()).GetProperty("data").GetProperty("audit").EnumerateArray(), e => Assert.Equal("suggestion_rejected", e.GetProperty("event_type").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
    }

    [Fact]
    public async Task Audit_OfOneCompany_NeverShowsTheEntriesOfAnother()
    {
        var world = await factory.SeedAiWorldAsync("AuditIsolation");
        var foreign = await factory.AddAiSuggestionAsync(world.Foreign);
        using var foreignOwner = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        using var rejected = await foreignOwner.PostAsJsonAsync($"{Root}/suggestions/{foreign}/reject", new { reason = "Duplicate" });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var audit = await owner.GetAtAsync(Root + "/usage-audit");

        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Empty((await audit.ReadJsonAsync()).GetProperty("data").GetProperty("audit").EnumerateArray());
    }
}
