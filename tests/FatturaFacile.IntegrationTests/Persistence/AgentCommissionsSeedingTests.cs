// <copyright file="AgentCommissionsSeedingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class AgentCommissionsSeedingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] Locales = ["it-CH", "de-CH", "fr-CH", "en", "it-IT"];

    [Fact]
    public void TheMessagesAndTheProblemsAreTranslatedInEveryLocale()
    {
        var seed = SeedData.ReadCoreTranslations();

        foreach (var locale in Locales)
        {
            var entries = seed[locale];
            foreach (var key in new[]
            {
                "agent_commissions.messages.saved", "agent_commissions.messages.deleted", "agent_commissions.messages.loaded",
                "problems.invalid_tiers", "problems.invalid_parent", "problems.rate_required",
                "problems.agent_commissions_agent_not_found", "problems.agent_commissions_zone_not_found", "problems.agent_commissions_rule_not_found",
                "problems.agent_commissions_representative_invalid", "problems.agent_commissions_representative_taken", "problems.agent_commissions_parent_invalid",
                "problems.agent_commissions_rule_agent_invalid", "problems.agent_commissions_category_invalid", "problems.agent_commissions_customer_invalid",
                "problems.agent_commissions_zone_invalid", "problems.agent_commissions_zone_code_taken",
            })
            {
                Assert.True(entries.TryGetValue(key, out var text) && !string.IsNullOrWhiteSpace(text), $"{locale}: {key}");
            }
        }
    }

    [Fact]
    public async Task TheMessagesAreServedInTheLanguageOfTheRequest()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("Language");
        using var german = await factory.CreateBearerClientAsync(world.SalesEmail);
        german.DefaultRequestHeaders.Add("X-Language-Code", "de");
        using var english = await factory.CreateBearerClientAsync(world.OwnerEmail);
        english.DefaultRequestHeaders.Add("X-Language-Code", "en");

        var inGerman = await (await german.GetAtAsync(AgentCommissionsTestSupport.Root + "/zones")).ReadJsonAsync();
        var inEnglish = await (await english.GetAtAsync(AgentCommissionsTestSupport.Root + "/zones")).ReadJsonAsync();
        using var refusal = await english.PostAsJsonAsync(AgentCommissionsTestSupport.Root + "/rules", new { name = "x", rate_type = "percentage" });

        Assert.Equal("Provisionsdaten der Vertreter geladen.", inGerman.GetProperty("message").GetString());
        Assert.Equal("Agent commission data loaded.", inEnglish.GetProperty("message").GetString());
        Assert.Equal("The rule needs a percentage or a fixed amount.", (await refusal.ReadJsonAsync()).GetProperty("detail").GetString());
    }
}
