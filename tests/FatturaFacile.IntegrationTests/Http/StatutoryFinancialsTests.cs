// <copyright file="StatutoryFinancialsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.StatutoryFinancials;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Statutory dossiers, statements and notes, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class StatutoryFinancialsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/statutory-financials";

    /// <summary>The statements are generated from the ledger, the notes populated and changed, and the dossier deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dossier_GoesFromLedgerToNotes()
    {
        var (client, years) = await factory.SeedStatutoryWorldAsync("SfsFlow");
        using var http = client;
        var id = await CreateAsync(client, new { fiscal_year_id = years["FY2026"], comparative_prior_year_id = years["FY2025"], accounting_standard = "IT_OIC_Ordinario", title = "Accounts 2026", dividends = 100 });

        using var early = await client.PostJsonAsync($"{Root}/dossiers/{id}/notes/populate", new { });
        var generated = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers/{id}/generate", new { }));
        var direct = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers/{id}/cash-flow", new { method = "direct" }));
        var eligibility = await DataAsync(await client.GetAtAsync($"{Root}/dossiers/{id}/eligibility?standard=IT_OIC_Micro"));
        var populated = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers/{id}/notes/populate", new { overwrite_narrative = false }));
        var edited = await DataAsync(await client.PutJsonAsync($"{Root}/dossiers/{id}/notes", new { tables = new { off_balance = new { rows = new[] { new { label = "Guarantee" } } } }, sections = new[] { new { key = "custom", body = "Own text" } } }));
        var again = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers/{id}/notes/populate", new { }));
        var notes = await DataAsync(await client.GetAtAsync($"{Root}/dossiers/{id}/notes"));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/dossiers/{id}"));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/dossiers?status=notes_populated&fiscal_year_id={years["FY2026"]}&standard=IT_OIC_Ordinario"));

        Assert.Equal("statements_not_generated", await CodeAsync(early, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("reclassified", generated.GetProperty("status").GetString());
        Assert.Equal("600.6000", generated.GetProperty("net_result").GetString());
        var balance = generated.GetProperty("statements").GetProperty("balance_sheet");
        Assert.Equal("10600.6000", balance.GetProperty("total_assets").GetString());
        Assert.Equal("10600.6000", balance.GetProperty("total_liabilities_equity").GetString());
        Assert.All(balance.GetProperty("lines").EnumerateArray(), l => Assert.NotEqual(l.GetProperty("code").GetString(), l.GetProperty("label").GetString()));
        var cash = generated.GetProperty("statements").GetProperty("cash_flow");
        Assert.True(cash.GetProperty("reconciled").GetBoolean());
        Assert.Equal("9600.0000", cash.GetProperty("closing_cash").GetString());
        Assert.Equal("direct", direct.GetProperty("cash_flow_method").GetString());
        Assert.True(direct.GetProperty("statements").GetProperty("cash_flow").GetProperty("reconciled").GetBoolean());
        Assert.False(eligibility.GetProperty("cash_flow_required").GetBoolean());
        Assert.NotEmpty(eligibility.GetProperty("message").GetProperty("body").GetString()!);
        Assert.Equal(13, populated.GetProperty("narrative_text_sections").GetArrayLength());
        Assert.Equal("manual", edited.GetProperty("sources").GetProperty("off_balance").GetString());
        Assert.Equal(14, again.GetProperty("narrative_text_sections").GetArrayLength());
        Assert.Equal("manual", notes.GetProperty("sources").GetProperty("off_balance").GetString());
        Assert.Equal("notes_populated", shown.GetProperty("status").GetString());
        Assert.Equal(1, listed.GetArrayLength());

        using var updated = await client.PutJsonAsync($"{Root}/dossiers/{id}", new { rounding_to_unit_mode = "IntegerUnits_Euro_Chf" });
        Assert.Equal("draft", (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var rounded = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers/{id}/generate", new { }));
        Assert.Equal("601.0000", rounded.GetProperty("net_result").GetString());

        using var deleted = await client.DeleteAtAsync($"{Root}/dossiers/{id}");
        using var gone = await client.GetAtAsync($"{Root}/dossiers/{id}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("statutory_dossier_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>Invalid requests, forbidden status changes and locked dossiers are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dossier_RulesAreEnforced()
    {
        var (client, years) = await factory.SeedStatutoryWorldAsync("SfsRules");
        using var http = client;
        var year = years["FY2026"];

        using var invalid = await client.PostJsonAsync($"{Root}/dossiers", new { accounting_standard = "US_GAAP" });
        using var unknown = await client.PostJsonAsync($"{Root}/dossiers", new { fiscal_year_id = Guid.NewGuid(), accounting_standard = "IT_OIC_Micro" });
        using var same = await client.PostJsonAsync($"{Root}/dossiers", new { fiscal_year_id = year, comparative_prior_year_id = year, accounting_standard = "IT_OIC_Micro" });
        using var method = await client.PostJsonAsync($"{Root}/dossiers", new { fiscal_year_id = year, accounting_standard = "IT_OIC_Micro", income_statement_method = "cost_of_sales" });
        var id = await CreateAsync(client, new { fiscal_year_id = year, accounting_standard = "IT_OIC_Micro" });
        using var transition = await client.PostJsonAsync($"{Root}/dossiers/{id}/transition", new { target = "locked" });
        using var noNotes = await client.PutJsonAsync($"{Root}/dossiers/{id}/notes", new { });
        await SetStatusAsync(id, StatutoryVocabulary.Locked);
        using var update = await client.PutJsonAsync($"{Root}/dossiers/{id}", new { title = "No" });
        using var generate = await client.PostJsonAsync($"{Root}/dossiers/{id}/generate", new { });
        using var delete = await client.DeleteAtAsync($"{Root}/dossiers/{id}");
        using var filing = await client.PostJsonAsync($"{Root}/dossiers/{id}/transition", new { target = "filed" });
        var reopened = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers/{id}/transition", new { target = "draft" }));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("fiscal_year_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal("comparative_year_same", await CodeAsync(same, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("income_statement_method_not_allowed", await CodeAsync(method, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("transition_not_allowed", await CodeAsync(transition, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("notes_not_populated", await CodeAsync(noNotes, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("dossier_locked", await CodeAsync(update, HttpStatusCode.Conflict));
        Assert.Equal("dossier_locked", await CodeAsync(generate, HttpStatusCode.Conflict));
        Assert.Equal("dossier_locked", await CodeAsync(delete, HttpStatusCode.Conflict));
        Assert.Equal("filing_requires_valid_xbrl", await CodeAsync(filing, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("draft", reopened.GetProperty("status").GetString());
    }

    /// <summary>A Swiss dossier by function, with hidden reserves, and the lookups in another language.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SwissDossier_AndLookups()
    {
        var (client, years) = await factory.SeedStatutoryWorldAsync("SfsSwiss");
        using var http = client;
        var id = await CreateAsync(client, new
        {
            fiscal_year_id = years["FY2026"],
            accounting_standard = "CH_SwissGaapFer",
            income_statement_method = "cost_of_sales",
            options = new { cogs_allocation = new { personnel = 50 } },
            hidden_reserves_config = new { enabled = true, tax_rate_percent = 15, items = new[] { new { label = "Stock", book_value = 1, fer_value = 2 } } },
        });

        var generated = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers/{id}/generate", new { }));
        var lookups = await DataAsync(await client.GetAtAsync($"{Root}/lookups?locale=de"));

        Assert.Equal("CHF", generated.GetProperty("currency").GetString());
        Assert.Equal("cost_of_sales", generated.GetProperty("statements").GetProperty("income_statement").GetProperty("method").GetString());
        Assert.True(generated.GetProperty("hidden_reserves_config").GetProperty("result").GetProperty("enabled").GetBoolean());
        Assert.Equal("FER 4", generated.GetProperty("cash_flow_statement").GetProperty("standard_label").GetString());
        Assert.Equal("de", lookups.GetProperty("locale").GetString());
        Assert.Equal(5, lookups.GetProperty("standards").GetArrayLength());
        Assert.Equal(years.Count, lookups.GetProperty("fiscal_years").GetArrayLength());
        Assert.NotEmpty(lookups.GetProperty("ratios")[0].GetProperty("description").GetString()!);
    }

    private static async Task<string> CreateAsync(HttpClient client, object body)
    {
        using var response = await client.PostJsonAsync($"{Root}/dossiers", body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").GetProperty("id").GetString()!;
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var json = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, json.ToString());
        return json.GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private Task<int> SetStatusAsync(string id, string status)
    {
        var key = Guid.Parse(id);
        return factory.InGlobalScopeAsync(context => context.Set<StatutoryDossier>()
            .IgnoreQueryFilters()
            .Where(d => d.Id == key)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.Status, status)));
    }
}
