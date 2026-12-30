// <copyright file="CommissionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CommissionsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CommissionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Accrue_CreatesOneCommissionPerInvoice_OnceAndCountsTheForeignCurrency()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComAccrue");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        var agentUser = Guid.NewGuid();
        var bruno = await factory.AddRepresentativeAsync(world.Tenant, 5m, "Bruno", agentUser);
        var order = await factory.SeedOrderAsync(world.Tenant, contact, rita);
        var original = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 1000m, rita);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 200m, type: InvoiceTypes.CreditNote, original: original);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 400m, order: order);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 100m, agentUser);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 500m, rita, currency: "USD");
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 999m);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March.AddMonths(-3), 999m, rita);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.PostDataAsync(AccrueRoute, Period());
        var second = await client.PostDataAsync(AccrueRoute, Period());
        var ritaStatement = await client.PostDataAsync(StatementsRoot, StatementBody(rita), HttpStatusCode.Created);
        var brunoStatement = await client.PostDataAsync(StatementsRoot, StatementBody(bruno), HttpStatusCode.Created);

        Assert.Equal((4, 1), (first.GetProperty("accrued").GetInt32(), first.GetProperty("skipped_foreign_currency").GetInt32()));
        Assert.Equal((0, 1), (second.GetProperty("accrued").GetInt32(), second.GetProperty("skipped_foreign_currency").GetInt32()));
        Assert.Equal(("1200.00", "120.00", "draft", "EUR"), (ritaStatement.TextOf("total_base"), ritaStatement.TextOf("total_commission"), ritaStatement.TextOf("status"), ritaStatement.TextOf("currency")));
        Assert.Equal(3, ritaStatement.GetProperty("commissions").GetArrayLength());
        Assert.Equal(("100.00", "5.00"), (brunoStatement.TextOf("total_base"), brunoStatement.TextOf("total_commission")));
        Assert.Equal("not_posted", ritaStatement.TextOf("ledger_status"));
    }

    [Fact]
    public async Task Statement_FollowsApprovalPostingAndPayment()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComLifecycle");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 1000m, rita);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var statement = await client.StatementOfAsync(rita);
        var path = $"{StatementsRoot}/{statement.Id()}";

        using var early = await client.PostAsJsonAsync($"{path}/paid", new { });
        var approved = await client.PostDataAsync($"{path}/approve", new { });
        using var again = await client.PostAsJsonAsync($"{path}/approve", new { });
        using var refused = await client.PostAsJsonAsync($"{path}/post", new { });
        var ledger = await factory.PostingAccountsAsync(world.Tenant);
        var settings = await client.PutDataAsync(SettingsRoot, new { expense_account_id = ledger[PostingAccountRoles.PurchaseExpense], payable_account_id = ledger[PostingAccountRoles.Payables] });
        var posted = await client.PostDataAsync($"{path}/post", new { });
        using var postedAgain = await client.PostAsJsonAsync($"{path}/post", new { });
        var paid = await client.PostDataAsync($"{path}/paid", new { });
        using var paidAgain = await client.PostAsJsonAsync($"{path}/paid", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("commission_statement_not_approved", (await early.ReadJsonAsync()).RuleCode());
        Assert.Equal(("approved", "pending"), (approved.TextOf("status"), approved.TextOf("ledger_status")));
        Assert.Contains("configure the commission expense account", approved.TextOf("ledger_error"), StringComparison.Ordinal);
        Assert.Equal(world.Owner.ToString(), approved.TextOf("approved_by"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("commission_statement_not_draft", (await again.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Contains("configure the commission expense account", (await refused.ReadJsonAsync()).TextOf("message"), StringComparison.Ordinal);
        Assert.Equal(2, settings.EnumerateObject().Count(p => p.Name.EndsWith("_account_id", StringComparison.Ordinal)));
        Assert.Equal(("posted", "approved"), (posted.TextOf("ledger_status"), posted.TextOf("status")));
        Assert.Equal(JsonValueKind.Null, posted.GetProperty("ledger_error").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, posted.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, postedAgain.StatusCode);
        Assert.Equal("commission_statement_not_pending", (await postedAgain.ReadJsonAsync()).RuleCode());
        Assert.Equal("paid", paid.TextOf("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, paidAgain.StatusCode);
    }

    [Fact]
    public async Task StoreStatement_IsRefusedWithoutCommissionsOrRepresentative()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComStoreErrors");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(StatementsRoot, StatementBody(rita));
        using var missing = await client.PostAsJsonAsync(StatementsRoot, Period());
        using var unknown = await client.PostAsJsonAsync(StatementsRoot, StatementBody(Guid.CreateVersion7()));
        using var invalid = await client.PostAsJsonAsync(StatementsRoot, new { sales_representative_id = rita, from = "01/03/2026", to = "nope" });
        using var reversed = await client.PostAsJsonAsync(StatementsRoot, StatementBody(rita, "2026-03-31", "2026-03-01"));
        using var noBody = await client.PostAsJsonAsync(StatementsRoot, new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal("commission_statement_empty", (await empty.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("sales_representative_id"));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidBody.HasError("from") && invalidBody.HasError("to"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        var noBodyJson = await noBody.ReadJsonAsync();
        Assert.True(noBodyJson.HasError("from") && noBodyJson.HasError("to"));
    }

    [Fact]
    public async Task StatementActions_OfAnUnknownStatement_AreNotFound()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComUnknownStatement");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = Guid.CreateVersion7();

        using var approve = await client.PostAsJsonAsync($"{StatementsRoot}/{id}/approve", new { });
        using var post = await client.PostAsJsonAsync($"{StatementsRoot}/{id}/post", new { });
        using var paid = await client.PostAsJsonAsync($"{StatementsRoot}/{id}/paid", new { });

        Assert.Equal(HttpStatusCode.NotFound, approve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, paid.StatusCode);
    }

    [Fact]
    public async Task Accrue_WithoutAPeriod_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComAccrueInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(AccrueRoute, new { });
        using var reversed = await client.PostAsJsonAsync(AccrueRoute, Period("2026-03-31", "2026-03-01"));
        using var malformed = await client.PostAsJsonAsync(AccrueRoute, new { from = 5, to = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var body = await empty.ReadJsonAsync();
        Assert.True(body.HasError("from") && body.HasError("to"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
    }

    [Fact]
    public async Task Settings_AreValidatedAndRewritten()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await factory.PostingAccountsAsync(world.Tenant);
        var expense = ledger[PostingAccountRoles.PurchaseExpense];
        var payable = ledger[PostingAccountRoles.Payables];

        using var empty = await client.PutAsJsonAsync(SettingsRoot, new { });
        using var malformed = await client.PutAsJsonAsync(SettingsRoot, new { expense_account_id = "x", payable_account_id = payable });
        var created = await client.PutDataAsync(SettingsRoot, new { expense_account_id = expense, payable_account_id = payable });
        var rewritten = await client.PutDataAsync(SettingsRoot, new { expense_account_id = payable, payable_account_id = expense });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("expense_account_id") && emptyBody.HasError("payable_account_id"));
        Assert.True((await malformed.ReadJsonAsync()).HasError("expense_account_id"));
        Assert.Equal(expense.ToString(), created.TextOf("expense_account_id"));
        Assert.Equal((created.Id(), payable.ToString()), (rewritten.Id(), rewritten.TextOf("expense_account_id")));
    }

    [Fact]
    public async Task TeamsAndTargets_FeedTheAttainment()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComAttainment");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Rita");
        var bruno = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Bruno");
        var outsider = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Outsider");
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 600m, rita);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 100m, rita, type: InvoiceTypes.CreditNote);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 300m, bruno);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 900m, outsider);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 50m, rita, currency: "USD");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var team = await client.PostDataAsync(TeamsRoot, new { name = "North", sales_representative_ids = new[] { rita, bruno } }, HttpStatusCode.Created);
        var agentTarget = await client.PostDataAsync(TargetsRoot, Target(rita, null, 1000m), HttpStatusCode.Created);
        var teamTarget = await client.PostDataAsync(TargetsRoot, Target(null, Guid.Parse(team.Id()), 2000m), HttpStatusCode.Created);
        _ = await client.PostDataAsync(TargetsRoot, Target(outsider, null, 900m), HttpStatusCode.Created);
        var rows = await client.GetDataAsync($"{TargetsRoot}/attainment?from=2026-03-01&to=2026-03-31");
        using var wrongPeriod = await client.GetAtAsync($"{TargetsRoot}/attainment?from=2027-01-01&to=2027-01-31");

        Assert.Equal(("North", 3), (team.TextOf("name"), rows.GetArrayLength()));
        Assert.Equal("1000.00", agentTarget.TextOf("target_amount"));
        Assert.Equal(team.Id(), teamTarget.TextOf("sales_team_id"));
        var byTarget = rows.EnumerateArray().ToDictionary(r => r.TextOf("target_id"));
        var agent = byTarget[agentTarget.Id()];
        Assert.Equal(("agent", "Rita", "1000.00", "500.00", "50.00"), (agent.TextOf("owner_type"), agent.TextOf("owner_name"), agent.TextOf("target_amount"), agent.TextOf("actual_amount"), agent.TextOf("attainment_percent")));
        var group = byTarget[teamTarget.Id()];
        Assert.Equal(("team", "North", "800.00", "40.00", "EUR"), (group.TextOf("owner_type"), group.TextOf("owner_name"), group.TextOf("actual_amount"), group.TextOf("attainment_percent"), group.TextOf("currency")));
        Assert.Equal(0, (await wrongPeriod.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Targets_AreValidated()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComTargetErrors");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var team = await client.PostAsJsonAsync(TeamsRoot, new { name = "North" });
        var teamId = Guid.Parse((await team.ReadJsonAsync()).GetProperty("data").Id());

        using var neither = await client.PostAsJsonAsync(TargetsRoot, Target(null, null, 100m));
        using var both = await client.PostAsJsonAsync(TargetsRoot, Target(rita, teamId, 100m));
        using var unknown = await client.PostAsJsonAsync(TargetsRoot, Target(Guid.CreateVersion7(), null, 100m));
        using var unknownTeam = await client.PostAsJsonAsync(TargetsRoot, Target(null, Guid.CreateVersion7(), 100m));
        using var zero = await client.PostAsJsonAsync(TargetsRoot, Target(rita, null, 0m));
        using var currency = await client.PostAsJsonAsync(TargetsRoot, new { sales_representative_id = rita, period_start = "2026-03-01", period_end = "2026-03-31", target_amount = 10, currency = "EURO" });
        using var period = await client.PostAsJsonAsync(TargetsRoot, new { sales_representative_id = rita, period_start = "2026-03-31", period_end = "2026-03-01", target_amount = 10, currency = "EUR" });
        using var empty = await client.PostAsJsonAsync(TargetsRoot, new { sales_team_id = teamId });

        Assert.True((await neither.ReadJsonAsync()).HasError("sales_representative_id"));
        Assert.True((await both.ReadJsonAsync()).HasError("sales_representative_id"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("sales_representative_id"));
        Assert.True((await unknownTeam.ReadJsonAsync()).HasError("sales_team_id"));
        Assert.True((await zero.ReadJsonAsync()).HasError("target_amount"));
        Assert.True((await currency.ReadJsonAsync()).HasError("currency"));
        Assert.True((await period.ReadJsonAsync()).HasError("period_end"));
        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("period_start") && emptyBody.HasError("period_end") && emptyBody.HasError("target_amount") && emptyBody.HasError("currency"));
    }

    [Fact]
    public async Task Teams_AreValidated()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComTeamErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(TeamsRoot, new { });
        using var longName = await client.PostAsJsonAsync(TeamsRoot, new { name = new string('x', 121) });
        using var unknown = await client.PostAsJsonAsync(TeamsRoot, new { name = "North", sales_representative_ids = new[] { Guid.CreateVersion7() } });
        using var malformed = await client.PostAsJsonAsync(TeamsRoot, new { name = "North", sales_representative_ids = new[] { "not-a-uuid" } });
        using var notAnArray = await client.PostAsJsonAsync(TeamsRoot, new { name = "North", sales_representative_ids = "x" });

        Assert.True((await empty.ReadJsonAsync()).HasError("name"));
        Assert.True((await longName.ReadJsonAsync()).HasError("name"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("sales_representative_ids.0"));
        Assert.True((await malformed.ReadJsonAsync()).HasError("sales_representative_ids.0"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnArray.StatusCode);
    }

    [Fact]
    public async Task Attainment_RequiresAWellFormedPeriod()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComAttainmentErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync($"{TargetsRoot}/attainment");
        using var reversed = await client.GetAtAsync($"{TargetsRoot}/attainment?from=2026-03-31&to=2026-03-01");
        using var malformed = await client.GetAtAsync($"{TargetsRoot}/attainment?from=03/01/2026&to=2026-03-31");

        var missingBody = await missing.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True(missingBody.HasError("from") && missingBody.HasError("to"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        Assert.True((await malformed.ReadJsonAsync()).HasError("from"));
    }

    [Fact]
    public async Task Statements_AreListedWithTheFiltersAndTheGridProtocol()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComList");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        var bruno = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Bruno");
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 1000m, rita);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 500m, bruno);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PostDataAsync(AccrueRoute, Period());
        var first = await client.PostDataAsync(StatementsRoot, StatementBody(rita), HttpStatusCode.Created);
        var second = await client.PostDataAsync(StatementsRoot, StatementBody(bruno), HttpStatusCode.Created);
        _ = await client.PostDataAsync($"{StatementsRoot}/{first.Id()}/approve", new { });

        using var all = await client.GetAtAsync(StatementsRoot);
        using var drafts = await client.GetAtAsync($"{StatementsRoot}?status=draft");
        using var approved = await client.GetAtAsync($"{StatementsRoot}?status=approved");
        using var ofBruno = await client.GetAtAsync($"{StatementsRoot}?sales_representative_id={bruno}");
        using var badStatus = await client.GetAtAsync($"{StatementsRoot}?status=sideways");
        using var badRepresentative = await client.GetAtAsync($"{StatementsRoot}?sales_representative_id=nope");
        using var values = await client.GetAtAsync($"{StatementsRoot}?grid_values=status");

        Assert.Equal(2, (await all.ReadJsonAsync()).Strings("id").Length);
        Assert.Equal([second.Id()], (await drafts.ReadJsonAsync()).Strings("id"));
        Assert.Equal([first.Id()], (await approved.ReadJsonAsync()).Strings("id"));
        Assert.Equal([second.Id()], (await ofBruno.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.True((await badStatus.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRepresentative.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task AnAgent_SeesTheOwnStatementsAndTargetsOnly_AndCannotManage()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComAgent");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var (userId, email) = await factory.AddAgentUserAsync(world.Tenant, "agent");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Rita", userId);
        var bruno = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Bruno");
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 1000m, rita);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 500m, bruno);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.PostDataAsync(AccrueRoute, Period());
        var mine = await owner.PostDataAsync(StatementsRoot, StatementBody(rita), HttpStatusCode.Created);
        _ = await owner.PostDataAsync(StatementsRoot, StatementBody(bruno), HttpStatusCode.Created);
        var team = await owner.PostDataAsync(TeamsRoot, new { name = "North", sales_representative_ids = new[] { rita } }, HttpStatusCode.Created);
        var ownTarget = await owner.PostDataAsync(TargetsRoot, Target(rita, null, 1000m), HttpStatusCode.Created);
        var teamTarget = await owner.PostDataAsync(TargetsRoot, Target(null, Guid.Parse(team.Id()), 1000m), HttpStatusCode.Created);
        _ = await owner.PostDataAsync(TargetsRoot, Target(bruno, null, 1000m), HttpStatusCode.Created);
        using var agent = await factory.CreateBearerClientAsync(email);

        using var list = await agent.GetAtAsync(StatementsRoot);
        using var foreign = await agent.GetAtAsync($"{StatementsRoot}?sales_representative_id={bruno}");
        var rows = await agent.GetDataAsync($"{TargetsRoot}/attainment?from=2026-03-01&to=2026-03-31");

        Assert.Equal([mine.Id()], (await list.ReadJsonAsync()).Strings("id"));
        Assert.Empty((await foreign.ReadJsonAsync()).Strings("id"));
        Assert.Equal(
            new[] { ownTarget.Id(), teamTarget.Id() }.Order(StringComparer.Ordinal),
            rows.EnumerateArray().Select(r => r.TextOf("target_id")).Order(StringComparer.Ordinal));
        foreach (var (path, body) in new (string, object)[]
        {
            (AccrueRoute, Period()),
            (StatementsRoot, StatementBody(rita)),
            ($"{StatementsRoot}/{mine.Id()}/approve", new { }),
            ($"{StatementsRoot}/{mine.Id()}/post", new { }),
            ($"{StatementsRoot}/{mine.Id()}/paid", new { }),
            (TargetsRoot, Target(rita, null, 10m)),
            (TeamsRoot, new { name = "South" }),
        })
        {
            using var denied = await agent.PostAsJsonAsync(path, body);
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        }

        // The body is validated before the role is checked, so it names real accounts
        var ledger = await factory.PostingAccountsAsync(world.Tenant);
        using var settings = await agent.PutAsJsonAsync(SettingsRoot, new { expense_account_id = ledger[PostingAccountRoles.PurchaseExpense], payable_account_id = ledger[PostingAccountRoles.Payables] });
        Assert.Equal(HttpStatusCode.Forbidden, settings.StatusCode);
    }

    [Fact]
    public async Task AMemberWithoutARepresentative_SeesNothing()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComNoRepresentative");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        var (_, email) = await factory.AddAgentUserAsync(world.Tenant, "plain");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.PostDataAsync(TargetsRoot, Target(rita, null, 1000m), HttpStatusCode.Created);
        using var member = await factory.CreateBearerClientAsync(email);

        using var list = await member.GetAtAsync(StatementsRoot);
        var rows = await member.GetDataAsync($"{TargetsRoot}/attainment?from=2026-03-01&to=2026-03-31");

        Assert.Empty((await list.ReadJsonAsync()).Strings("id"));
        Assert.Equal(0, rows.GetArrayLength());
    }

    [Fact]
    public async Task AnAccountant_ManagesTheCommissions()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComAccountant");
        var email = await factory.AddAccountantAsync(world.Tenant, "ComAccountant");
        using var client = await factory.CreateBearerClientAsync(email);

        var team = await client.PostDataAsync(TeamsRoot, new { name = "North" }, HttpStatusCode.Created);

        Assert.Equal("North", team.TextOf("name"));
    }

    private static object Target(Guid? representative, Guid? team, decimal amount) => new
    {
        sales_representative_id = representative,
        sales_team_id = team,
        period_start = "2026-03-01",
        period_end = "2026-03-31",
        target_amount = amount,
        currency = "EUR",
    };
}
