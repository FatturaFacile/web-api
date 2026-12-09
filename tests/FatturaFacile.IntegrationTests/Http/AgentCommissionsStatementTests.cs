// <copyright file="AgentCommissionsStatementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsStatementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AgentCommissionsTestSupport.Root;

    private const string Statements = Root + "/statements";

    [Fact]
    public async Task AStatement_IsDrawnWithItsLinesItsFiguresAndTheNewBalance()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("StatementDraw");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agent = (await owner.CreateAgentAsync(world.Anna)).Id();
        var entry = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(agent), "INV-1", 10000m, 1000m, new DateOnly(2026, 2, 10));

        using var response = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = agent, period_start = "2026-01-01", period_end = "2026-03-31", period_type = "quarterly" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.ReadJsonAsync();
        var data = body.GetProperty("data");
        Assert.Equal("EC-2026-00001", data.GetProperty("number").GetString());
        Assert.Equal("draft", data.GetProperty("status").GetString());
        Assert.Equal("quarterly", data.GetProperty("period_type").GetString());
        Assert.Equal("2026-01-01", data.GetProperty("period_start").GetString());
        Assert.Equal("2026-03-31", data.GetProperty("period_end").GetString());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal("Anna", data.GetProperty("agent_name").GetString());
        Assert.Equal("1000.00", data.GetProperty("gross_commission").GetString());
        Assert.Equal("10000.00", data.GetProperty("base_total").GetString());
        Assert.Equal("87.50", data.GetProperty("enasarco_agent").GetString());
        Assert.Equal("87.50", data.GetProperty("enasarco_company").GetString());
        Assert.Equal("40.00", data.GetProperty("firr_accrual").GetString());
        Assert.Equal("456.25", data.GetProperty("withholding_base").GetString());
        Assert.Equal("104.94", data.GetProperty("withholding_amount").GetString());
        Assert.Equal("220.00", data.GetProperty("vat_amount").GetString());
        Assert.Equal("1027.56", data.GetProperty("net_payable").GetString());
        Assert.False(data.GetProperty("massimale_reached").GetBoolean());
        Assert.Equal(0, data.GetProperty("sent_count").GetInt32());
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal("INV-1", line.GetProperty("invoice_number").GetString());
        Assert.Equal("Cantina INV-1", line.GetProperty("customer_name").GetString());
        Assert.Equal("1000.00", line.GetProperty("commission_amount").GetString());
        Assert.Equal("10.0000", line.GetProperty("rate").GetString());
        Assert.Equal(entry.ToString(), line.GetProperty("entry_id").GetString());

        var settled = await factory.EntryAsync(entry);
        Assert.Equal(1000m, settled.SettledAmount);
        Assert.Equal(EntryStatuses.Settled, settled.Status);
        var balance = await factory.BalanceAsync(Guid.Parse(agent), 2026);
        Assert.Equal(1000m, balance!.CommissionYtd);
        Assert.Equal(87.5m, balance.EnasarcoAgentYtd);
        Assert.Equal(28000m, balance.Massimale);
    }

    [Fact]
    public async Task AStatement_IsShownListedAndFilteredButOnlyInItsOwnCompany()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("StatementRead");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var anna = (await owner.CreateAgentAsync(world.Anna)).Id();
        var bruno = (await owner.CreateAgentAsync(world.Bruno, ("fiscal_regime", "none"))).Id();
        _ = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(anna), "A-1", 1000m, 100m, new DateOnly(2026, 2, 10));
        _ = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(bruno), "B-1", 2000m, 200m, new DateOnly(2025, 12, 10));
        var first = await owner.GenerateStatementAsync(anna);
        var second = await owner.GenerateStatementAsync(bruno, "2025-12-01", "2025-12-31");

        using var shown = await owner.GetAtAsync($"{Statements}/{first.Id()}");
        using var all = await owner.GetAtAsync(Statements);
        using var ofAnna = await owner.GetAtAsync($"{Statements}?agent_profile_id={anna}");
        using var drafts = await owner.GetAtAsync($"{Statements}?status=draft&year=2025");
        using var paged = await owner.GetAtAsync($"{Statements}?per_page=1&page=2");
        using var theirsList = await foreign.GetAtAsync(Statements);
        using var theirsShow = await foreign.GetAtAsync($"{Statements}/{first.Id()}");
        using var theirsPdf = await foreign.GetAtAsync($"{Statements}/{first.Id()}/pdf");
        using var theirsApprove = await foreign.PostAsJsonAsync($"{Statements}/{first.Id()}/approve", new { });

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, shownData.GetProperty("lines").GetArrayLength());
        var allBody = await all.ReadJsonAsync();
        Assert.Equal([first.Id(), second.Id()], allBody.Ids());
        Assert.Equal(2, allBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(25, allBody.GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.False(allBody.GetProperty("data")[0].TryGetProperty("lines", out _));
        Assert.Equal([first.Id()], (await ofAnna.ReadJsonAsync()).Ids());
        Assert.Equal([second.Id()], (await drafts.ReadJsonAsync()).Ids());
        var pagedBody = await paged.ReadJsonAsync();
        Assert.Equal([second.Id()], pagedBody.Ids());
        Assert.Equal(2, pagedBody.GetProperty("meta").GetProperty("last_page").GetInt32());
        Assert.Equal(2, pagedBody.GetProperty("meta").GetProperty("current_page").GetInt32());
        Assert.Empty((await theirsList.ReadJsonAsync()).Ids());
        Assert.Equal(HttpStatusCode.NotFound, theirsShow.StatusCode);
        Assert.Equal("agent_commissions_statement_not_found", await theirsShow.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, theirsPdf.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, theirsApprove.StatusCode);
    }

    [Fact]
    public async Task APreview_ComputesTheStatementWithoutSavingAnything()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("StatementPreview");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var agent = (await sales.CreateAgentAsync(world.Anna)).Id();
        var entry = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(agent), "P-1", 10000m, 1000m, new DateOnly(2026, 2, 10));

        using var response = await sales.PostAsJsonAsync(Statements + "/preview", new { agent_profile_id = agent, period_start = "2026-01-01", period_end = "2026-03-31" });
        using var list = await sales.GetAtAsync(Statements);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, data.GetProperty("lines_count").GetInt32());
        Assert.Equal("1000.00", data.GetProperty("gross_commission").GetString());
        Assert.Equal("1027.56", data.GetProperty("net_payable").GetString());
        Assert.Equal("87.50", data.GetProperty("fiscal").GetProperty("enasarco_agent").GetString());
        Assert.Equal("22.0000", data.GetProperty("fiscal").GetProperty("vat_rate").GetString());
        Assert.Empty((await list.ReadJsonAsync()).Ids());
        Assert.Equal(0m, (await factory.EntryAsync(entry)).SettledAmount);
        Assert.Null(await factory.BalanceAsync(Guid.Parse(agent), 2026));
    }

    [Fact]
    public async Task ARequestThatIsNotValid_IsRefusedWith422()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("StatementInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agent = (await owner.CreateAgentAsync(world.Anna)).Id();

        using var empty = await owner.PostAsJsonAsync(Statements, new { });
        using var backwards = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = agent, period_start = "2026-03-31", period_end = "2026-01-01" });
        using var badType = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = agent, period_start = "2026-01-01", period_end = "2026-03-31", period_type = "yearly" });
        using var wrongTypes = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = 5, period_start = "junk", period_end = false });
        using var previewEmpty = await owner.PostAsJsonAsync(Statements + "/preview", new { });
        using var unknownAgent = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = Guid.CreateVersion7(), period_start = "2026-01-01", period_end = "2026-03-31" });
        using var foreignAgent = await owner.PostAsJsonAsync(Statements + "/preview", new { agent_profile_id = world.ForeignRepresentative, period_start = "2026-01-01", period_end = "2026-03-31" });
        using var badFilters = await owner.GetAtAsync($"{Statements}?agent_profile_id=x&year=1999&per_page=500");

        foreach (var response in new[] { empty, backwards, badType, wrongTypes, previewEmpty, unknownAgent, foreignAgent, badFilters })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = await empty.ReadJsonAsync();
        Assert.True(emptyErrors.HasError("agent_profile_id"));
        Assert.True(emptyErrors.HasError("period_start"));
        Assert.True(emptyErrors.HasError("period_end"));
        Assert.True((await backwards.ReadJsonAsync()).HasError("period_end"));
        Assert.True((await badType.ReadJsonAsync()).HasError("period_type"));
        var typeErrors = await wrongTypes.ReadJsonAsync();
        Assert.True(typeErrors.HasError("agent_profile_id"));
        Assert.True(typeErrors.HasError("period_start"));
        Assert.True(typeErrors.HasError("period_end"));
        Assert.True((await unknownAgent.ReadJsonAsync()).HasError("agent_profile_id"));
        Assert.True((await foreignAgent.ReadJsonAsync()).HasError("agent_profile_id"));
        var filterErrors = await badFilters.ReadJsonAsync();
        Assert.True(filterErrors.HasError("agent_profile_id"));
        Assert.True(filterErrors.HasError("year"));
        Assert.True(filterErrors.HasError("per_page"));
    }

    [Fact]
    public async Task ThePeriodRules_AreEnforcedByTheBusiness()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("StatementPeriod");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agent = (await owner.CreateAgentAsync(world.Anna)).Id();

        using var nothing = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = agent, period_start = "2026-01-01", period_end = "2026-03-31" });
        using var spansYears = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = agent, period_start = "2025-12-01", period_end = "2026-01-31" });
        _ = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(agent), "R-1", 1000m, 100m, new DateOnly(2026, 2, 10));
        _ = await owner.GenerateStatementAsync(agent);
        using var overlapping = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = agent, period_start = "2026-03-31", period_end = "2026-06-30" });
        using var overlappingPreview = await owner.PostAsJsonAsync(Statements + "/preview", new { agent_profile_id = agent, period_start = "2026-02-01", period_end = "2026-02-28" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal("nothing_to_settle", await nothing.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, spansYears.StatusCode);
        Assert.Equal("period_spans_years", await spansYears.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlapping.StatusCode);
        Assert.Equal("period_overlap", await overlapping.ProblemCodeAsync());
        Assert.Equal("period_overlap", await overlappingPreview.ProblemCodeAsync());
    }

    [Fact]
    public async Task ThePeopleWhoDraftStatements_AreThoseWhoMaintainTheConditions()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("StatementDraft");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var granted = await factory.CreateBearerClientAsync(world.GrantedEmail);
        var agent = (await sales.CreateAgentAsync(world.Anna)).Id();
        _ = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(agent), "G-1", 1000m, 100m, new DateOnly(2026, 2, 10));

        using var bySales = await sales.PostAsJsonAsync(Statements, new { agent_profile_id = agent, period_start = "2026-01-01", period_end = "2026-03-31" });
        using var listed = await granted.GetAtAsync(Statements);

        Assert.Equal(HttpStatusCode.Created, bySales.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Single((await listed.ReadJsonAsync()).Ids());
    }

    [Fact]
    public async Task ASuccessfulDraw_IsReplayedWhenTheIdempotencyKeyIsReused()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("StatementIdempotency");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agent = (await owner.CreateAgentAsync(world.Anna)).Id();
        _ = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(agent), "K-1", 1000m, 100m, new DateOnly(2026, 2, 10));
        var key = "statements-" + Guid.NewGuid().ToString("N");
        var body = new { agent_profile_id = agent, period_start = "2026-01-01", period_end = "2026-03-31" };

        using var first = await owner.PostIdempotentAsync(Statements, body, key);
        using var replay = await owner.PostIdempotentAsync(Statements, body, key);
        using var reused = await owner.PostIdempotentAsync(Statements, new { other = 1 }, key);
        using var list = await owner.GetAtAsync(Statements);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal("idempotency_key_reused", await reused.ProblemCodeAsync());
        Assert.Single((await list.ReadJsonAsync()).Ids());
    }

    [Fact]
    public async Task AnAgentOutsideTheItalianRegime_IsSettledWithoutContributionsOrTaxes()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("StatementSwiss");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agent = (await owner.CreateAgentAsync(world.Anna, ("fiscal_regime", "none"))).Id();
        var entry = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(agent), "N-1", 1000m, 100m, new DateOnly(2026, 2, 10));

        using var response = await owner.PostAsJsonAsync(Statements, new { agent_profile_id = agent, period_start = "2026-01-01", period_end = "2026-03-31" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("0.00", data.GetProperty("enasarco_agent").GetString());
        Assert.Equal("100.00", data.GetProperty("net_payable").GetString());
        Assert.Equal(100m, (await factory.EntryAsync(entry)).SettledAmount);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
    }
}
