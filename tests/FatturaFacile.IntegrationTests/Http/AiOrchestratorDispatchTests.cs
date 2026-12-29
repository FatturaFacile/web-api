// <copyright file="AiOrchestratorDispatchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiOrchestratorDispatchTests(AiDriverFactory factory) : IClassFixture<AiDriverFactory>
{
    private const string Root = AiOrchestratorTestSupport.Root;
    private const string Iban = "CH93 0076 2011 6238 5295 7";

    private static readonly object Local = new { primary_provider = "LocalOllama", model_identifier = "llama3.3:70b", data_residency_mode = "CloudAllowed" };

    [Fact]
    public async Task Dispatch_OnALocalProvider_AnswersAndWritesTheTelemetry()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchLocal");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Local);

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hello", system = "Be brief", temperature = 0.5, max_output_tokens = 100 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("echo: Hello", data.GetProperty("content").GetString());
        Assert.Equal("LocalOllama", data.GetProperty("provider").GetString());
        Assert.Equal("llama3.3:70b", data.GetProperty("model").GetString());
        Assert.Equal(100, data.GetProperty("input_tokens").GetInt32());
        Assert.Equal(50, data.GetProperty("output_tokens").GetInt32());
        Assert.Equal("0.000000", data.GetProperty("cost").GetString());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal("Success", data.GetProperty("status").GetString());
        Assert.False(data.GetProperty("fallback_used").GetBoolean());
        Assert.False(data.GetProperty("cache_hit").GetBoolean());
        var (endpoint, prompt) = Assert.Single(factory.Driver.ChatCalls);
        Assert.Equal("http://localhost:11434", endpoint.BaseUrl);
        Assert.Equal("Be brief", prompt.System);
        Assert.Equal(0.5, prompt.Temperature);
        Assert.Equal(100, prompt.MaxOutputTokens);
        var telemetry = await factory.TelemetryOfAsync(world.Tenant);
        Assert.Equal([("Success", null)], telemetry);
        using var consumption = await owner.GetAtAsync(Root + "/telemetry/consumption");
        Assert.Equal(1, (await consumption.ReadJsonAsync()).GetProperty("data").GetProperty("totals").GetProperty("invocations").GetInt32());
    }

    [Fact]
    public async Task Dispatch_OnAHostedProvider_ScrubsPersonalDataAndRestoresItInTheAnswer()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchScrub");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Cloud());
        var prompt = $"Write to Mario Rossi at mario@rossi.ch about {Iban}, he lives in Via Roma 1.";

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new
        {
            task_capability = "ChatCopilot",
            prompt,
            system = "Reply to mario@rossi.ch",
            history = new[] { new { role = "user", content = "I am Mario Rossi" } },
            entities = new[] { new { type = "PERSON", value = "Mario Rossi" }, new { type = "ADDRESS", value = "Via Roma 1" } },
        });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var (endpoint, sent) = Assert.Single(factory.Driver.ChatCalls);
        Assert.Equal("sk-test-1234", endpoint.ApiKey);
        Assert.Equal("https://api.openai.com/v1", endpoint.BaseUrl);
        Assert.DoesNotContain("mario@rossi.ch", sent.UserPrompt, StringComparison.Ordinal);
        Assert.DoesNotContain("Mario Rossi", sent.UserPrompt, StringComparison.Ordinal);
        Assert.DoesNotContain("CH93", sent.UserPrompt, StringComparison.Ordinal);
        Assert.Contains("[PERSON_01]", sent.UserPrompt, StringComparison.Ordinal);
        Assert.Contains("[EMAIL_01]", sent.UserPrompt, StringComparison.Ordinal);
        Assert.Contains("[IBAN_01]", sent.UserPrompt, StringComparison.Ordinal);
        Assert.Contains("[ADDRESS_01]", sent.UserPrompt, StringComparison.Ordinal);
        Assert.Equal("Reply to [EMAIL_01]", sent.System);
        Assert.Equal("I am [PERSON_01]", Assert.Single(sent.Turns).Content);
        Assert.Equal("echo: " + prompt, data.GetProperty("content").GetString());
        Assert.Equal(6, data.GetProperty("pii_redacted_count").GetInt32());
        Assert.Equal("OpenAi", data.GetProperty("provider").GetString());
    }

    [Fact]
    public async Task Dispatch_WithScrubbingDisabled_SendsTheTextAsItIs()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchNoScrub");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "sk-test-1234", data_residency_mode = "CloudAllowed", enable_pii_scrubbing_before_cloud_call = false });

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "mail mario@rossi.ch" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("mail mario@rossi.ch", Assert.Single(factory.Driver.ChatCalls).Prompt.UserPrompt);
        Assert.Equal(0, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("pii_redacted_count").GetInt32());
    }

    [Fact]
    public async Task Dispatch_EstimatesTheCostOfAHostedCallInTheCurrencyOfTheBudget()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchCost");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Cloud());

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("0.000660", data.GetProperty("cost").GetString());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
    }

    [Fact]
    public async Task Dispatch_WithoutAnActivePolicy_IsNotFound()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchNoPolicy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("AnomalyClassification", new { primary_provider = "LocalOllama", model_identifier = "m", data_residency_mode = "CloudAllowed", is_active = false });

        using var missing = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });
        using var inactive = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "AnomalyClassification", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(AiOrchestratorErrors.RoutingPolicyMissing, await missing.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, inactive.StatusCode);
        Assert.Empty(factory.Driver.ChatCalls);
    }

    [Fact]
    public async Task Dispatch_IsStoppedByTheResidencyModeAndTheStopIsRecorded()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchResidency");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Cloud());
        await factory.ForceResidencyAsync(world.Tenant, "ChatCopilot", "StrictLocalOnPremiseOnly");

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(AiOrchestratorErrors.ResidencyBlocked, await response.ProblemCodeAsync());
        Assert.Empty(factory.Driver.ChatCalls);
        Assert.Equal([("BlockedResidency", (string?)"residency_blocked")], await factory.TelemetryOfAsync(world.Tenant));
    }

    [Fact]
    public async Task Dispatch_WithASpentBudgetAndNoLocalModel_IsPaymentRequired()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchBudget");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Cloud());
        using var cap = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 1, budget_currency = "CHF", degrade_to_local_on_budget_exceeded = true });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Cost = 5m });

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.OK, cap.StatusCode);
        Assert.Equal(HttpStatusCode.PaymentRequired, response.StatusCode);
        Assert.Equal(AiOrchestratorErrors.BudgetExceeded, await response.ProblemCodeAsync());
        Assert.Empty(factory.Driver.ChatCalls);
        var telemetry = await factory.TelemetryOfAsync(world.Tenant);
        Assert.Contains(("BlockedBudget", (string?)"budget_exceeded"), telemetry);
    }

    [Fact]
    public async Task Dispatch_WithASpentBudgetAndDegradingDisabled_IsPaymentRequiredEvenWithALocalFallback()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchNoDegrade");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "sk-test-1234", fallback_provider = "LocalOllama", fallback_model_identifier = "llama3.3:70b", data_residency_mode = "CloudAllowed" });
        using var cap = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 1, budget_currency = "CHF", degrade_to_local_on_budget_exceeded = false });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Cost = 5m });

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.PaymentRequired, response.StatusCode);
    }

    [Fact]
    public async Task Dispatch_WithASpentBudget_DegradesToTheLocalFallbackOfThePolicy()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchDegradeFallback");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "sk-test-1234", fallback_provider = "LocalOllama", fallback_model_identifier = "mistral-nemo", data_residency_mode = "CloudAllowed" });
        using var cap = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 1, budget_currency = "CHF" });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Cost = 5m });

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("DegradedLocal", data.GetProperty("status").GetString());
        Assert.Equal("LocalOllama", data.GetProperty("provider").GetString());
        Assert.Equal("mistral-nemo", data.GetProperty("model").GetString());
        Assert.False(data.GetProperty("fallback_used").GetBoolean());
        Assert.Equal("LocalOllama", Assert.Single(factory.Driver.ChatCalls).Endpoint.Provider);
    }

    [Fact]
    public async Task Dispatch_WithASpentBudget_DegradesToTheLocalModelOfAnotherCapability()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchDegradeSibling");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Cloud());
        await owner.SetPolicyAsync("AnomalyClassification", new { primary_provider = "LocalVllm", model_identifier = "custom", data_residency_mode = "CloudAllowed" });
        using var cap = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 1, budget_currency = "CHF" });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Cost = 5m });

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("DegradedLocal", data.GetProperty("status").GetString());
        Assert.Equal("LocalVllm", data.GetProperty("provider").GetString());
        Assert.Equal("llama3.3:70b", data.GetProperty("model").GetString());
    }

    [Fact]
    public async Task Dispatch_WithASpentBudget_KeepsAServingLocalPrimary()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchLocalPrimary");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", new { primary_provider = "LocalOllama", model_identifier = "llama3.3:70b", fallback_provider = "OpenAi", fallback_model_identifier = "gpt-4o", fallback_api_key = "sk-test-1234", data_residency_mode = "CloudAllowed" });
        using var cap = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 1, budget_currency = "CHF" });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Cost = 5m });
        factory.Driver.Chat = (_, _) => throw AiOrchestratorErrors.Unavailable("LocalOllama", "down");

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("LocalOllama", Assert.Single(factory.Driver.ChatCalls).Endpoint.Provider);
    }

    [Fact]
    public async Task Dispatch_MovesToTheFallbackOnATransientFailure()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchFailover");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "sk-test-1234", fallback_provider = "LocalOllama", fallback_model_identifier = "llama3.3:70b", data_residency_mode = "CloudAllowed" });
        factory.Driver.Chat = (endpoint, prompt) => string.Equals(endpoint.Provider, "OpenAi", StringComparison.Ordinal) ? throw AiOrchestratorErrors.Unavailable("OpenAi", "429") : ScriptedAiDriver.Echo(endpoint, prompt);

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("FallbackSuccess", data.GetProperty("status").GetString());
        Assert.True(data.GetProperty("fallback_used").GetBoolean());
        Assert.Equal("LocalOllama", data.GetProperty("provider").GetString());
        Assert.Equal(2, factory.Driver.ChatCalls.Count);
        Assert.Equal([("FallbackSuccess", null)], await factory.TelemetryOfAsync(world.Tenant));
    }

    [Fact]
    public async Task Dispatch_WhenEveryCandidateIsUnavailable_ReportsTheServiceAsUnavailable()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchDown");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Cloud());
        factory.Driver.Chat = (endpoint, _) => throw AiOrchestratorErrors.Unavailable(endpoint.Provider, "timeout");

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(AiOrchestratorErrors.ProviderUnavailable, await response.ProblemCodeAsync());
        Assert.Equal([("Failed", AiOrchestratorErrors.ProviderUnavailable)], await factory.TelemetryOfAsync(world.Tenant));
    }

    [Fact]
    public async Task Dispatch_OnAPermanentFailure_DoesNotTryTheFallback()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchFailed");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "sk-test-1234", fallback_provider = "LocalOllama", fallback_model_identifier = "llama3.3:70b", data_residency_mode = "CloudAllowed" });
        factory.Driver.Chat = (endpoint, _) => throw AiOrchestratorErrors.Failed(endpoint.Provider, "401");

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal(AiOrchestratorErrors.ProviderFailed, await response.ProblemCodeAsync());
        _ = Assert.Single(factory.Driver.ChatCalls);
        Assert.Equal([("Failed", (string?)AiOrchestratorErrors.ProviderFailed)], await factory.TelemetryOfAsync(world.Tenant));
    }

    [Fact]
    public async Task Dispatch_OfAVisionCapability_NeedsAnImage()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchVision");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("DocumentVisionOcr", new { primary_provider = "LocalOllama", model_identifier = "qwen2.5vl:7b", data_residency_mode = "CloudAllowed" });

        using var without = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "DocumentVisionOcr", prompt = "Read it" });
        using var with = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "DocumentVisionOcr", prompt = "Read it", images = new[] { new { mime_type = "application/pdf", base64 = "JVBERi0=" } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, without.StatusCode);
        Assert.Equal(AiOrchestratorErrors.VisionInputRequired, await without.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, with.StatusCode);
        Assert.Equal("application/pdf", Assert.Single(Assert.Single(factory.Driver.ChatCalls).Prompt.Attachments).MimeType);
    }

    [Fact]
    public async Task Dispatch_OfTheEmbeddingCapability_EmbedsTheTexts()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchEmbed");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("TextEmbeddingsRag", new { primary_provider = "LocalOllama", model_identifier = "nomic-embed-text", data_residency_mode = "CloudAllowed" });

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "TextEmbeddingsRag", texts = new[] { "an invoice", "   ", "a customer" } });
        using var blank = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "TextEmbeddingsRag", texts = new[] { " " } });
        using var none = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "TextEmbeddingsRag" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(string.Empty, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("content").GetString());
        Assert.Equal(["an invoice", "a customer"], Assert.Single(factory.Driver.EmbedCalls).Texts);
        Assert.Equal(AiOrchestratorErrors.EmbeddingInputRequired, await blank.ProblemCodeAsync());
        Assert.Equal(AiOrchestratorErrors.EmbeddingInputRequired, await none.ProblemCodeAsync());
    }

    [Fact]
    public async Task Dispatch_OfAChatCapability_NeedsAPrompt()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchPrompt");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Local);

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "  " });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(AiOrchestratorErrors.PromptRequired, await response.ProblemCodeAsync());
    }

    [Fact]
    public async Task Dispatch_ValidatesTheBody()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchValidation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var history = Enumerable.Range(0, 51).Select(_ => new { role = "user", content = "x" }).ToArray();
        var images = Enumerable.Range(0, 9).Select(_ => new { mime_type = "image/png", base64 = "AA==" }).ToArray();
        var entities = Enumerable.Range(0, 101).Select(_ => new { type = "PERSON", value = "x" }).ToArray();
        var texts = Enumerable.Range(0, 101).Select(_ => "x").ToArray();

        var cases = new (object Body, string Field)[]
        {
            (new { }, "task_capability"),
            (new { task_capability = "Nope" }, "task_capability"),
            (new { task_capability = "ChatCopilot", prompt = new string('a', 100001) }, "prompt"),
            (new { task_capability = "ChatCopilot", prompt = 12 }, "prompt"),
            (new { task_capability = "ChatCopilot", system = new string('a', 20001) }, "system"),
            (new { task_capability = "ChatCopilot", history }, "history"),
            (new { task_capability = "ChatCopilot", history = new[] { new { role = "system", content = "x" } } }, "history.0.role"),
            (new { task_capability = "ChatCopilot", history = new[] { new { role = "user", content = string.Empty } } }, "history.0.content"),
            (new { task_capability = "ChatCopilot", history = new[] { new { role = "user", content = new string('a', 100001) } } }, "history.0.content"),
            (new { task_capability = "ChatCopilot", images }, "images"),
            (new { task_capability = "ChatCopilot", images = new[] { new { mime_type = "text/html", base64 = "AA==" } } }, "images.0.mime_type"),
            (new { task_capability = "ChatCopilot", images = new[] { new { mime_type = "image/png", base64 = string.Empty } } }, "images.0.base64"),
            (new { task_capability = "ChatCopilot", texts }, "texts"),
            (new { task_capability = "ChatCopilot", texts = new[] { new string('a', 20001) } }, "texts.0"),
            (new { task_capability = "ChatCopilot", temperature = -0.1 }, "temperature"),
            (new { task_capability = "ChatCopilot", temperature = 2.1 }, "temperature"),
            (new { task_capability = "ChatCopilot", max_output_tokens = 0 }, "max_output_tokens"),
            (new { task_capability = "ChatCopilot", max_output_tokens = 32001 }, "max_output_tokens"),
            (new { task_capability = "ChatCopilot", entities }, "entities"),
            (new { task_capability = "ChatCopilot", entities = new[] { new { type = "CAT", value = "x" } } }, "entities.0.type"),
            (new { task_capability = "ChatCopilot", entities = new[] { new { type = "PERSON", value = new string('a', 201) } } }, "entities.0.value"),
        };
        foreach (var (body, field) in cases)
        {
            using var response = await owner.PostAsJsonAsync(Root + "/dispatch", body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            var errors = (await response.ReadJsonAsync()).GetProperty("errors");
            Assert.True(errors.TryGetProperty(field, out _), $"{field}: {errors}");
        }

        using var notAnObject = await owner.PostAsJsonAsync(Root + "/dispatch", new[] { 1 });
        using var wrongTypes = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", history = "x", images = 3, entities = true, texts = new[] { 1 }, temperature = "hot", max_output_tokens = "many" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnObject.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Empty(factory.Driver.ChatCalls);
    }

    [Fact]
    public async Task Dispatch_IsGuardedByTheInvokeModule()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Local);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "orchinvokedenied", TenantRoles.Admin, "deny:ai_orchestrator_invoke");
        var (_, grantedEmail) = await factory.AddMemberAsync(world.Tenant, "orchinvokegranted", TenantRoles.Member, "ai.orchestrator.invoke");
        var body = new { task_capability = "ChatCopilot", prompt = "Hi" };

        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var unauthenticated = await anonymous.PostAsJsonAsync(Root + "/dispatch", body);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail, deniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.PostAsJsonAsync(Root + "/dispatch", body);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            // A read-only accountant is refused before the module rule is read
            var code = string.Equals(email, world.ReaderEmail, StringComparison.Ordinal) ? "read_only_access" : "module_access_denied";
            Assert.Equal(code, await response.ProblemCodeAsync());
        }

        foreach (var email in new[] { world.SalesEmail, grantedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.PostAsJsonAsync(Root + "/dispatch", body);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }

    [Fact]
    public async Task Dispatch_UsesOnlyThePoliciesAndTheTelemetryOfTheCompany()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchIsolation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Local);

        using var other = await foreign.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });
        using var own = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Empty(await factory.TelemetryOfAsync(world.Foreign));
        _ = Assert.Single(await factory.TelemetryOfAsync(world.Tenant));
    }

    [Fact]
    public async Task Dispatch_HonoursAnIdempotencyKey()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchDispatchIdempotent");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Local);
        var key = Guid.NewGuid().ToString("N");
        var body = new { task_capability = "ChatCopilot", prompt = "Once" };

        using var first = await owner.PostIdempotentAsync(Root + "/dispatch", body, key);
        using var second = await owner.PostIdempotentAsync(Root + "/dispatch", body, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(await first.Content.ReadAsStringAsync(), await second.Content.ReadAsStringAsync());
        _ = Assert.Single(factory.Driver.ChatCalls);
        _ = Assert.Single(await factory.TelemetryOfAsync(world.Tenant));
    }

    [Fact]
    public async Task Dispatch_ReportsTheMissingDriverAsAnUnavailableProvider()
    {
        await using var plain = new ApiFactory();
        var world = await plain.SeedAiWorldAsync("OrchDispatchDefaultDriver");
        using var owner = await plain.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("ChatCopilot", Local);

        using var response = await owner.PostAsJsonAsync(Root + "/dispatch", new { task_capability = "ChatCopilot", prompt = "Hi" });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(AiOrchestratorErrors.ProviderUnavailable, await response.ProblemCodeAsync());
        Assert.True(response.Headers.Contains("Retry-After"));
        var problem = await response.ReadJsonAsync();
        Assert.Equal(JsonValueKind.String, problem.GetProperty("detail").ValueKind);
    }

    private static object Cloud() =>
        new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "sk-test-1234", data_residency_mode = "CloudAllowed", enable_pii_scrubbing_before_cloud_call = true };
}
