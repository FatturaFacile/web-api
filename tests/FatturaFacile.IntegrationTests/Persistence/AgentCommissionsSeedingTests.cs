// <copyright file="AgentCommissionsSeedingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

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
                "agent_commissions.messages.statement_generated", "agent_commissions.messages.statement_approved", "agent_commissions.messages.statement_voided",
                "agent_commissions.messages.statement_invoiced", "agent_commissions.messages.statement_paid", "agent_commissions.messages.statement_sent",
                "problems.nothing_to_settle", "problems.invalid_period", "problems.period_spans_years", "problems.period_overlap", "problems.payout_blocked",
                "problems.only_draft_can_be_approved", "problems.cannot_void", "problems.only_approved_can_be_invoiced", "problems.only_approved_can_be_paid",
                "problems.settled_on_salary", "problems.no_recipient", "problems.agent_commissions_statement_not_found",
                "problems.agent_commissions_statement_agent_invalid", "problems.agent_commissions_statement_mail_unavailable",
                "agent_commissions.statement.title", "agent_commissions.statement.agent", "agent_commissions.statement.period", "agent_commissions.statement.invoice",
                "agent_commissions.statement.date", "agent_commissions.statement.customer", "agent_commissions.statement.basis", "agent_commissions.statement.base",
                "agent_commissions.statement.rate", "agent_commissions.statement.commission", "agent_commissions.statement.basis_invoiced",
                "agent_commissions.statement.basis_collected", "agent_commissions.statement.summary", "agent_commissions.statement.own_commission",
                "agent_commissions.statement.override_commission", "agent_commissions.statement.clawback", "agent_commissions.statement.gross_commission",
                "agent_commissions.statement.vat", "agent_commissions.statement.enasarco_base", "agent_commissions.statement.enasarco_agent",
                "agent_commissions.statement.enasarco_company", "agent_commissions.statement.firr", "agent_commissions.statement.withholding_base",
                "agent_commissions.statement.withholding", "agent_commissions.statement.net_payable", "agent_commissions.statement.blocked",
                "agent_commissions.statement.massimale_reached", "agent_commissions.statement.mail_subject", "agent_commissions.statement.mail_body",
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

    [Fact]
    public void TheLedgerMessagesExportHeadersAndProblemsAreTranslatedInEveryLocale()
    {
        var seed = SeedData.ReadCoreTranslations();
        List<string> keys =
        [
            "agent_commissions.messages.synced",
            "problems.agent_commissions_fiscal_parameter_not_found",
            "problems.agent_commissions_entry_not_found",
            ..new[]
            {
                "year", "agent", "tax_code", "vat_number", "causal", "gross", "withholding_base",
                "withholding", "enasarco_agent", "statements",
            }.Select(k => "agent_commissions.export.cu." + k),
            ..new[]
            {
                "year", "quarter", "registration", "agent", "tax_code", "mandate", "base",
                "agent_contribution", "company_contribution", "firr", "statements",
            }.Select(k => "agent_commissions.export.enasarco." + k),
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
    public async Task TheFiscalDefaults_AreSeededOnceAndRefreshedWithoutTouchingAnOverride()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("FiscalSeeder");
        var definitions = FiscalParameterSeeder.Definitions();
        var overrideId = await factory.InGlobalScopeAsync(async ctx =>
        {
            var custom = new FiscalParameter(FiscalParameterCodes.VatRate, null, FiscalParameterSeeder.SeedYear);
            custom.AssignTenant(world.Tenant);
            custom.SetValues(8.1m, null);
            _ = ctx.Add(custom);
            var statutory = await ctx.Set<FiscalParameter>().IgnoreQueryFilters().SingleAsync(p => p.TenantId == null && string.Equals(p.Code, FiscalParameterCodes.VatRate, StringComparison.Ordinal));
            statutory.SetValues(1m, null);
            _ = await ctx.SaveChangesAsync();
            return custom.Id;
        });

        await factory.InGlobalScopeAsync(async ctx =>
        {
            await new FiscalParameterSeeder(ctx).SeedAsync(CancellationToken.None);
            await new FiscalParameterSeeder(ctx).SeedAsync(CancellationToken.None);
            return 0;
        });
        var rows = await factory.InGlobalScopeAsync(ctx => ctx.Set<FiscalParameter>().IgnoreQueryFilters().AsNoTracking().ToListAsync());

        Assert.Equal(77, new FiscalParameterSeeder(null!).Order);
        Assert.Equal(14, definitions.Count);
        Assert.Equal(definitions.Count, rows.Count(p => p.TenantId == null));
        Assert.Equal(22m, rows.Single(p => p.TenantId == null && string.Equals(p.Code, FiscalParameterCodes.VatRate, StringComparison.Ordinal)).Value);
        Assert.Equal(8.1m, rows.Single(p => p.Id == overrideId).Value);
        Assert.Equal(
            [46000m, 28000m],
            rows.Where(p => p.TenantId == null && string.Equals(p.Code, FiscalParameterCodes.EnasarcoMassimale, StringComparison.Ordinal)).OrderByDescending(p => p.Value).Select(p => p.Value));
        Assert.All(rows.Where(p => p.TenantId == null && string.Equals(p.Code, FiscalParameterCodes.FirrBrackets, StringComparison.Ordinal)), p => Assert.Equal(4, p.Payload!.Value.GetArrayLength()));
        Assert.All(rows.Where(p => p.TenantId == null), p => Assert.Equal("agentCommissions.fiscal." + p.Code, p.LabelKey));
    }
}
