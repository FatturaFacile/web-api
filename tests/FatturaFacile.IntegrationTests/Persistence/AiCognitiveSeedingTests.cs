// <copyright file="AiCognitiveSeedingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Infrastructure.AiCognitive;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class AiCognitiveSeedingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] Locales = ["it-CH", "de-CH", "fr-CH", "en", "it-IT"];

    [Fact]
    public void TheMessagesAndTheProblemsAreTranslatedInEveryLocale()
    {
        var seed = SeedData.ReadCoreTranslations();
        string[] keys =
        [
            "ai_cognitive.messages.settings_loaded", "ai_cognitive.messages.provider_saved", "ai_cognitive.messages.rule_saved",
            "ai_cognitive.messages.suggestions_listed", "ai_cognitive.messages.suggestion_loaded", "ai_cognitive.messages.suggestion_created",
            "ai_cognitive.messages.suggestion_approved", "ai_cognitive.messages.suggestion_rejected", "ai_cognitive.messages.usage_audit_loaded",
            "problems.ai_suggestion_not_found", "problems.ai_workflow_not_found", "problems.ai_suggestion_closed", "problems.ai_no_provider",
            "problems.ai_gateway_unavailable", "problems.ai_workflow_disabled", "problems.ai_no_text", "problems.ai_unreadable_proposal",
            "problems.ai_not_draft_kind", "problems.ai_proposal_incomplete", "problems.ai_support_tickets_unavailable", "problems.ai_no_executor",
            "problems.ai_match_gone", "problems.ai_match_already_matched",
        ];

        foreach (var locale in Locales)
        {
            foreach (var key in keys)
            {
                Assert.True(seed[locale].TryGetValue(key, out var text) && !string.IsNullOrWhiteSpace(text), $"{locale}: {key}");
            }
        }
    }

    [Fact]
    public async Task TheMessagesAreServedInTheLanguageOfTheRequest()
    {
        var world = await factory.SeedAiWorldAsync("Language");
        using var german = await factory.CreateBearerClientAsync(world.OwnerEmail);
        german.DefaultRequestHeaders.Add("X-Language-Code", "de");

        using var response = await german.GetAtAsync(AiCognitiveTestSupport.Root + "/settings");
        using var refusal = await german.PutAsJsonAsync(AiCognitiveTestSupport.Root + "/settings/rules/nope", new { is_enabled = true, auto_approve_enabled = false, auto_approve_min_confidence = 0.95, data_classification = "internal" });

        Assert.False(string.IsNullOrWhiteSpace((await response.ReadJsonAsync()).GetProperty("message").GetString()));
        Assert.False(string.IsNullOrWhiteSpace((await refusal.ReadJsonAsync()).GetProperty("detail").GetString()));
    }

    [Fact]
    public void TheDefaultGatewayIsTheSafeOneThatRefusesEveryCall()
    {
        using var scope = factory.Services.CreateScope();

        var gateway = scope.ServiceProvider.GetRequiredService<IAiProviderGateway>();

        Assert.IsType<UnavailableAiProviderGateway>(gateway);
    }
}
