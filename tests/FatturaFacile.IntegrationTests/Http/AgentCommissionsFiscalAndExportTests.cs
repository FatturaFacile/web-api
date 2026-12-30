// <copyright file="AgentCommissionsFiscalAndExportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsFiscalAndExportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AgentCommissionsTestSupport.Root;

    private const string Fiscal = Root + "/fiscal-parameters";

    [Fact]
    public async Task TheFiscalParameters_ListTheDefaultsAndTheOverridesOfTheCompany()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("FiscalList");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var saved = await owner.PutAsJsonAsync(Fiscal, new { code = "vat_rate", value = 8.1 });

        var ours = (await (await owner.GetAtAsync(Fiscal)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var theirs = (await (await foreign.GetAtAsync(Fiscal)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var viewed = await sales.GetAtAsync(Fiscal);

        var agentRate = ours.Single(r => string.Equals(r.GetProperty("code").GetString(), "enasarco_agent_rate", StringComparison.Ordinal) && string.Equals(r.GetProperty("mandate_type").GetString(), "multi", StringComparison.Ordinal));
        Assert.False(agentRate.GetProperty("is_override").GetBoolean());
        Assert.Equal("8.750000", agentRate.GetProperty("value").GetString());
        Assert.Equal(2024, agentRate.GetProperty("year").GetInt32());
        Assert.Equal("agentCommissions.fiscal.enasarco_agent_rate", agentRate.GetProperty("label_key").GetString());
        Assert.Contains(ours, r => r.GetProperty("is_override").GetBoolean() && string.Equals(r.GetProperty("code").GetString(), "vat_rate", StringComparison.Ordinal));
        Assert.DoesNotContain(theirs, r => r.GetProperty("is_override").GetBoolean());
        Assert.True(ours.Count > theirs.Count);
        Assert.Equal(HttpStatusCode.OK, viewed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
    }

    [Fact]
    public async Task AnOverrideIsSavedPerKey_UpdatedInPlace_AndCanCarryAPayload()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("FiscalSave");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await owner.PutAsJsonAsync(Fiscal, new { code = "enasarco_massimale", mandate_type = "single", year = 2026, value = 50000.1234567 });
        using var updated = await owner.PutAsJsonAsync(Fiscal, new { code = "enasarco_massimale", mandate_type = "single", year = 2026, value = 51000 });
        using var other = await owner.PutAsJsonAsync(Fiscal, new { code = "enasarco_massimale", mandate_type = "multi", year = 2026, value = 30000 });
        using var brackets = await owner.PutAsJsonAsync(Fiscal, new { code = "firr_brackets", payload = new object[] { new { up_to = 10000, rate = 4 }, new { up_to = (object?)null, rate = 1 } } });
        var first = (await created.ReadJsonAsync()).GetProperty("data");
        var second = (await updated.ReadJsonAsync()).GetProperty("data");
        var third = (await other.ReadJsonAsync()).GetProperty("data");
        var fourth = (await brackets.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal("50000.123457", first.GetProperty("value").GetString());
        Assert.Equal("single", first.GetProperty("mandate_type").GetString());
        Assert.Equal(2026, first.GetProperty("year").GetInt32());
        Assert.True(first.GetProperty("is_override").GetBoolean());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("payload").ValueKind);
        Assert.Equal(first.Id(), second.Id());
        Assert.Equal("51000.000000", second.GetProperty("value").GetString());
        Assert.NotEqual(first.Id(), third.Id());
        Assert.Equal("multi", third.GetProperty("mandate_type").GetString());
        Assert.Equal(JsonValueKind.Null, fourth.GetProperty("value").ValueKind);
        Assert.Equal(JsonValueKind.Null, fourth.GetProperty("year").ValueKind);
        Assert.Equal(2, fourth.GetProperty("payload").GetArrayLength());
        Assert.Equal(4, fourth.GetProperty("payload")[0].GetProperty("rate").GetInt32());
    }

    [Fact]
    public async Task AFiscalParameter_IsValidated()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("FiscalValidation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await owner.PutAsJsonAsync(Fiscal, new { code = "nope", mandate_type = "x", year = 1999, value = "abc", payload = 5 });
        using var empty = await owner.PutAsJsonAsync(Fiscal, new { });
        using var high = await owner.PutAsJsonAsync(Fiscal, new { code = "vat_rate", year = 2101, value = 8.1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("code"));
        Assert.True(errors.HasError("mandate_type"));
        Assert.True(errors.HasError("year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, high.StatusCode);
        Assert.True((await high.ReadJsonAsync()).HasError("year"));
    }

    [Fact]
    public async Task OnlyAnOverrideOfTheCompanyCanBeDeleted()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("FiscalDelete");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var created = (await (await owner.PutAsJsonAsync(Fiscal, new { code = "vat_rate", value = 8.1 })).ReadJsonAsync()).GetProperty("data");
        var listed = (await (await owner.GetAtAsync(Fiscal)).ReadJsonAsync()).GetProperty("data").EnumerateArray();
        var defaultId = listed.First(r => !r.GetProperty("is_override").GetBoolean()).Id();

        using var theirs = await foreign.DeleteAtAsync($"{Fiscal}/{created.Id()}");
        using var aDefault = await owner.DeleteAtAsync($"{Fiscal}/{defaultId}");
        using var missing = await owner.DeleteAtAsync($"{Fiscal}/{Guid.CreateVersion7()}");
        using var deleted = await owner.DeleteAtAsync($"{Fiscal}/{created.Id()}");
        using var again = await owner.DeleteAtAsync($"{Fiscal}/{created.Id()}");

        Assert.Equal(HttpStatusCode.NotFound, theirs.StatusCode);
        Assert.Equal("agent_commissions_fiscal_parameter_not_found", await theirs.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, aDefault.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task TheFiscalParametersAreMaintainedByThoseWhoMaySettle()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("FiscalAccess");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var (_, settleOnly) = await factory.AddMemberAsync(world.Tenant, "settle", "member", "agent_commissions.settle");
        using var settle = await factory.CreateBearerClientAsync(settleOnly);

        using var bySales = await sales.PutAsJsonAsync(Fiscal, new { code = "vat_rate", value = 8.1 });
        using var bySettle = await settle.PutAsJsonAsync(Fiscal, new { code = "vat_rate", value = 8.1 });
        using var deleteBySales = await sales.DeleteAtAsync($"{Fiscal}/{Guid.CreateVersion7()}");
        using var listBySettle = await settle.GetAtAsync(Fiscal);

        Assert.Equal(HttpStatusCode.Forbidden, bySales.StatusCode);
        Assert.Equal(HttpStatusCode.OK, bySettle.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deleteBySales.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listBySettle.StatusCode);
    }

    [Fact]
    public async Task ASavedParameterWithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("FiscalIdempotency");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "fiscal-" + Guid.NewGuid().ToString("N");

        using var first = await owner.SendAsync(Put(new { code = "vat_rate", value = 8.1 }, key));
        using var replay = await owner.SendAsync(Put(new { code = "vat_rate", value = 8.1 }, key));
        using var reused = await owner.SendAsync(Put(new { code = "vat_rate", value = 9 }, key));

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", await reused.ProblemCodeAsync());
    }

    [Fact]
    public async Task TheLookups_ListTheChoicesOfTheModule()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("Lookups");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await reader.GetAtAsync(Root + "/lookups");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["direct", "sub_agent", "multi_mandate", "single_mandate"], Values(data, "agent_types"));
        Assert.Equal(["enasarco", "aec", "swiss_direct", "none"], Values(data, "fiscal_regimes"));
        Assert.Equal(["single", "multi"], Values(data, "enasarco_mandates"));
        Assert.Equal(["invoiced", "collected"], Values(data, "accrual_bases"));
        Assert.Equal(["percentage", "fixed"], Values(data, "rate_types"));
        Assert.Equal(["additional_rate", "share_of_commission"], Values(data, "split_modes"));
        Assert.Equal(["invoice", "salary"], Values(data, "settlement_channels"));
        Assert.Equal(["monthly", "quarterly", "custom"], Values(data, "period_types"));
        Assert.Equal(["draft", "approved", "invoiced", "paid", "void"], Values(data, "statement_statuses"));
        Assert.Equal(
            ["pending_collection", "awaiting_reconciliation", "partially_eligible", "eligible", "settled", "cancelled"],
            Values(data, "entry_statuses"));
    }

    [Fact]
    public async Task TheEnasarcoOverview_ShowsTheCeilingsAndWhatIsLeft()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("Overview");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var anna = await sales.CreateAgentAsync(world.Anna, ("enasarco_mandate", "single"), ("firr_enabled", true));
        var carla = await sales.CreateAgentAsync(world.Carla, ("agent_type", "multi_mandate"), ("fiscal_regime", "aec"));
        await factory.SeedYearBalanceAsync(world.Tenant, Guid.Parse(anna.Id()), 2026);

        using var response = await sales.GetAtAsync(Root + "/enasarco/overview?year=2026");
        var body = await response.ReadJsonAsync();
        var rows = body.GetProperty("data").EnumerateArray().ToList();
        var annaRow = rows.Single(r => string.Equals(r.GetProperty("agent_name").GetString(), "Anna", StringComparison.Ordinal));
        var carlaRow = rows.Single(r => string.Equals(r.GetProperty("agent_name").GetString(), "Carla", StringComparison.Ordinal));
        using var filtered = await sales.GetAtAsync(Root + $"/enasarco/overview?year=2026&agent_profile_id={carla.Id()}");
        var onlyCarla = (await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("agent_name").GetString());
        using var unknown = await sales.GetAtAsync(Root + $"/enasarco/overview?agent_profile_id={Guid.CreateVersion7()}");
        using var current = await sales.GetAtAsync(Root + "/enasarco/overview");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2026, body.GetProperty("meta").GetProperty("year").GetInt32());
        Assert.Equal("single", annaRow.GetProperty("mandate").GetString());
        Assert.Equal("40000.00", annaRow.GetProperty("commission_ytd").GetString());
        Assert.Equal("28000.00", annaRow.GetProperty("enasarco_base_ytd").GetString());
        Assert.Equal("2450.00", annaRow.GetProperty("enasarco_agent_ytd").GetString());
        Assert.Equal("2450.00", annaRow.GetProperty("enasarco_company_ytd").GetString());
        Assert.Equal("46000.00", annaRow.GetProperty("massimale").GetString());
        Assert.Equal("18000.00", annaRow.GetProperty("massimale_remaining").GetString());
        Assert.False(annaRow.GetProperty("massimale_reached").GetBoolean());
        Assert.Equal("878.00", annaRow.GetProperty("minimale").GetString());
        Assert.True(annaRow.GetProperty("minimale_reached").GetBoolean());
        Assert.Equal("0.00", annaRow.GetProperty("minimale_shortfall").GetString());
        Assert.Equal("1500.00", annaRow.GetProperty("firr_ytd").GetString());
        Assert.True(annaRow.GetProperty("firr_enabled").GetBoolean());
        Assert.Equal("multi", carlaRow.GetProperty("mandate").GetString());
        Assert.Equal("0.00", carlaRow.GetProperty("commission_ytd").GetString());
        Assert.Equal("28000.00", carlaRow.GetProperty("massimale").GetString());
        Assert.Equal("28000.00", carlaRow.GetProperty("massimale_remaining").GetString());
        Assert.Equal("439.00", carlaRow.GetProperty("minimale").GetString());
        Assert.False(carlaRow.GetProperty("minimale_reached").GetBoolean());
        Assert.Equal("439.00", carlaRow.GetProperty("minimale_shortfall").GetString());
        Assert.Equal(["Carla"], onlyCarla);
        Assert.Empty((await unknown.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(DateTime.UtcNow.Year, (await current.ReadJsonAsync()).GetProperty("meta").GetProperty("year").GetInt32());
    }

    [Fact]
    public async Task TheEnasarcoOverview_IsValidatedAndPerCompany()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("OverviewValidation");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await sales.CreateAgentAsync(world.Anna);

        using var bad = await sales.GetAtAsync(Root + "/enasarco/overview?year=1999&agent_profile_id=x");
        using var text = await sales.GetAtAsync(Root + "/enasarco/overview?year=abc");
        using var theirs = await foreign.GetAtAsync(Root + "/enasarco/overview?year=2026");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        var errors = await bad.ReadJsonAsync();
        Assert.True(errors.HasError("year"));
        Assert.True(errors.HasError("agent_profile_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        Assert.True((await text.ReadJsonAsync()).HasError("year"));
        Assert.Empty((await theirs.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task TheCuExport_ListsThePaidStatementsOfTheYear()
    {
        var (world, owner) = await SeedStatementsAsync("ExportCu");
        using var guard = owner;

        using var response = await owner.GetAtAsync(Root + "/exports/cu?year=2026");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var lines = Lines(bytes);
        using var german = await owner.GetAtAsync(Root + "/exports/cu?year=2026&locale=de");
        using var unknown = await owner.GetAtAsync(Root + "/exports/cu?year=2026&locale=xx");
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        using var theirs = await foreign.GetAtAsync(Root + "/exports/cu?year=2026");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("cu-agents-2026.csv", response.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes[..3]);
        Assert.Equal(
            [
                "Anno;Agente;\"Codice fiscale\";\"Partita IVA\";\"Causale CU\";\"Provvigioni lorde\";\"Imponibile ritenuta\";\"Ritenuta operata\";\"Contributo Enasarco a carico agente\";\"Estratti conto\"",
                "2026;Anna;;;Q;1000.00;500.00;115.00;87.50;ST-2026-0001",
                "2026;Carla;;;R;200.00;0.00;0.00;17.50;ST-2026-0003",
            ],
            lines);
        Assert.StartsWith("Jahr;Vertreter;Steuernummer", Lines(await german.Content.ReadAsByteArrayAsync())[0], StringComparison.Ordinal);
        Assert.Equal(lines[0], Lines(await unknown.Content.ReadAsByteArrayAsync())[0]);
        Assert.Single(Lines(await theirs.Content.ReadAsByteArrayAsync()));
    }

    [Fact]
    public async Task TheEnasarcoExport_ListsTheStatementsOfTheYearByQuarter()
    {
        var (_, owner) = await SeedStatementsAsync("ExportEnasarco");
        using var guard = owner;

        using var response = await owner.GetAtAsync(Root + "/exports/enasarco?year=2026");
        using var secondQuarter = await owner.GetAtAsync(Root + "/exports/enasarco?year=2026&quarter=2&locale=fr");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("enasarco-2026.csv", response.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal(
            [
                "Anno;Trimestre;\"Matricola Enasarco\";Agente;\"Codice fiscale\";Mandato;\"Provvigioni soggette\";\"Contributo agente\";\"Contributo ditta\";FIRR;\"Estratti conto\"",
                "2026;1;;Anna;;single;1000.00;87.50;87.50;40.00;ST-2026-0001",
                "2026;2;;Anna;;single;300.50;26.29;26.29;12.02;ST-2026-0002",
                "2026;1;;Carla;;multi;200.00;17.50;17.50;0.00;ST-2026-0003",
            ],
            Lines(await response.Content.ReadAsByteArrayAsync()));
        Assert.Equal(
            [
                "Année;Trimestre;\"Matricule Enasarco\";Agent;\"Code fiscal\";Mandat;\"Commissions soumises\";\"Cotisation agent\";\"Cotisation entreprise\";FIRR;Relevés",
                "2026;2;;Anna;;single;300.50;26.29;26.29;12.02;ST-2026-0002",
            ],
            Lines(await secondQuarter.Content.ReadAsByteArrayAsync()));
    }

    [Fact]
    public async Task TheExports_AreValidatedAndOpenToThoseWhoMaySettle()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("ExportAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var granted = await factory.CreateBearerClientAsync(world.GrantedEmail);
        var (_, settleOnly) = await factory.AddMemberAsync(world.Tenant, "settle", "member", "agent_commissions.settle");
        using var settle = await factory.CreateBearerClientAsync(settleOnly);

        using var noYear = await owner.GetAtAsync(Root + "/exports/cu");
        using var badYear = await owner.GetAtAsync(Root + "/exports/enasarco?year=1999&quarter=5");
        using var text = await owner.GetAtAsync(Root + "/exports/enasarco?year=a&quarter=b");
        using var bySales = await sales.GetAtAsync(Root + "/exports/cu?year=2026");
        using var byReader = await reader.GetAtAsync(Root + "/exports/enasarco?year=2026");
        using var byGranted = await granted.GetAtAsync(Root + "/exports/cu?year=2026");
        using var bySettle = await settle.GetAtAsync(Root + "/exports/cu?year=2026");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.True((await noYear.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        var errors = await badYear.ReadJsonAsync();
        Assert.True(errors.HasError("year"));
        Assert.True(errors.HasError("quarter"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, bySales.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byGranted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, bySettle.StatusCode);
    }

    [Fact]
    public async Task APersonWhoMayOnlySettle_NoLongerMaintainsTheAgentsZonesAndRules()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SettleOnly");
        var (_, settleOnly) = await factory.AddMemberAsync(world.Tenant, "settle", "member", "agent_commissions.settle");
        using var settle = await factory.CreateBearerClientAsync(settleOnly);

        using var zones = await settle.GetAtAsync(Root + "/zones");
        using var agents = await settle.GetAtAsync(Root + "/agents");
        using var rules = await settle.GetAtAsync(Root + "/rules");
        using var createZone = await settle.PostAsJsonAsync(Root + "/zones", new { code = "S", name = "S" });
        using var createRule = await settle.PostAsJsonAsync(Root + "/rules", new { name = "R", rate_type = "percentage", rate = 4 });
        using var createAgent = await settle.PostAsJsonAsync(Root + "/agents", new { sales_representative_id = world.Anna, agent_type = "direct", fiscal_regime = "none" });

        foreach (var response in new[] { zones, agents, rules, createZone, createRule, createAgent })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("module_access_denied", await response.ProblemCodeAsync());
        }
    }

    private static HttpRequestMessage Put(object body, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, Fiscal) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return request;
    }

    private static string[] Lines(byte[] content) =>
        System.Text.Encoding.UTF8.GetString(content).TrimStart('\uFEFF').Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static string[] Values(JsonElement data, string name) => [.. data.GetProperty(name).EnumerateArray().Select(value => value.GetString()!)];

    private async Task<(AgentCommissionsWorld World, HttpClient Owner)> SeedStatementsAsync(string label)
    {
        var world = await factory.SeedAgentCommissionsWorldAsync(label);

        // The exports are asked without a locale: their headings follow the language of the user
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var user = await context.Users.SingleAsync(u => u.Email == world.OwnerEmail);
            user.Locale = "it-CH";
            return await context.SaveChangesAsync();
        });
        var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var anna = await owner.CreateAgentAsync(world.Anna, ("enasarco_mandate", "single"));
        var carla = await owner.CreateAgentAsync(world.Carla, ("agent_type", "multi_mandate"), ("fiscal_regime", "aec"));
        var bruno = await owner.CreateAgentAsync(world.Bruno, ("fiscal_regime", "none"));
        await factory.SeedStatementsAsync(world.Tenant, Guid.Parse(anna.Id()), Guid.Parse(carla.Id()), Guid.Parse(bruno.Id()));
        return (world, owner);
    }
}
