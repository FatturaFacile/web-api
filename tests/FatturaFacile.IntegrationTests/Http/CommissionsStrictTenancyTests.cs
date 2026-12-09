// <copyright file="CommissionsStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CommissionsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CommissionsStrictTenancyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task AnotherTenant_SeesNoStatementsOrTargets_AndAccruesNothing()
    {
        var first = await factory.SeedInvoicingWorldAsync("ComTenantA");
        var contact = await factory.AddContactAsync(first.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(first.Tenant, 10m);
        _ = await factory.SeedIssuedInvoiceAsync(first.Tenant, contact, March, 1000m, rita);
        using var owner = await factory.CreateBearerClientAsync(first.OwnerEmail);
        _ = await owner.StatementOfAsync(rita);
        _ = await owner.PostDataAsync(TargetsRoot, new { sales_representative_id = rita, period_start = "2026-03-01", period_end = "2026-03-31", target_amount = 100, currency = "EUR" }, HttpStatusCode.Created);
        var second = await factory.SeedInvoicingWorldAsync("ComTenantB");
        using var other = await factory.CreateBearerClientAsync(second.OwnerEmail);

        using var list = await other.GetAtAsync(StatementsRoot);
        var rows = await other.GetDataAsync($"{TargetsRoot}/attainment?from=2026-03-01&to=2026-03-31");
        var accrued = await other.PostDataAsync(AccrueRoute, Period());

        Assert.Empty((await list.ReadJsonAsync()).Strings("id"));
        Assert.Equal(0, rows.GetArrayLength());
        Assert.Equal((0, 0), (accrued.GetProperty("accrued").GetInt32(), accrued.GetProperty("skipped_foreign_currency").GetInt32()));
    }

    [Fact]
    public async Task AnotherTenant_CannotUseTheRepresentativesOrStatementsOfTheFirst()
    {
        var first = await factory.SeedInvoicingWorldAsync("ComTenantRepA");
        var contact = await factory.AddContactAsync(first.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(first.Tenant, 10m);
        _ = await factory.SeedIssuedInvoiceAsync(first.Tenant, contact, March, 1000m, rita);
        using var owner = await factory.CreateBearerClientAsync(first.OwnerEmail);
        var statement = await owner.StatementOfAsync(rita);
        var second = await factory.SeedInvoicingWorldAsync("ComTenantRepB");
        using var other = await factory.CreateBearerClientAsync(second.OwnerEmail);
        using var team = await owner.PostAsJsonAsync(TeamsRoot, new { name = "North" });
        var teamId = (await team.ReadJsonAsync()).GetProperty("data").Id();

        using var store = await other.PostAsJsonAsync(StatementsRoot, StatementBody(rita));
        using var target = await other.PostAsJsonAsync(TargetsRoot, new { sales_representative_id = rita, period_start = "2026-03-01", period_end = "2026-03-31", target_amount = 100, currency = "EUR" });
        using var teamTarget = await other.PostAsJsonAsync(TargetsRoot, new { sales_team_id = teamId, period_start = "2026-03-01", period_end = "2026-03-31", target_amount = 100, currency = "EUR" });
        using var newTeam = await other.PostAsJsonAsync(TeamsRoot, new { name = "Foreign", sales_representative_ids = new[] { rita } });
        using var approve = await other.PostAsJsonAsync($"{StatementsRoot}/{statement.Id()}/approve", new { });
        using var post = await other.PostAsJsonAsync($"{StatementsRoot}/{statement.Id()}/post", new { });
        using var paid = await other.PostAsJsonAsync($"{StatementsRoot}/{statement.Id()}/paid", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, store.StatusCode);
        Assert.True((await store.ReadJsonAsync()).HasError("sales_representative_id"));
        Assert.True((await target.ReadJsonAsync()).HasError("sales_representative_id"));
        Assert.True((await teamTarget.ReadJsonAsync()).HasError("sales_team_id"));
        Assert.True((await newTeam.ReadJsonAsync()).HasError("sales_representative_ids.0"));
        Assert.Equal(HttpStatusCode.NotFound, approve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, paid.StatusCode);
    }

    [Fact]
    public async Task TheSettingsBelongToTheTenant()
    {
        var first = await factory.SeedInvoicingWorldAsync("ComTenantSettingsA");
        var second = await factory.SeedInvoicingWorldAsync("ComTenantSettingsB");
        using var one = await factory.CreateBearerClientAsync(first.OwnerEmail);
        using var two = await factory.CreateBearerClientAsync(second.OwnerEmail);
        var mine = await factory.PostingAccountsAsync(first.Tenant);
        var theirs = await factory.PostingAccountsAsync(second.Tenant);
        var accounts = new { expense_account_id = mine[PostingAccountRoles.PurchaseExpense], payable_account_id = mine[PostingAccountRoles.Payables] };

        var created = await one.PutDataAsync(SettingsRoot, accounts);
        var other = await two.PutDataAsync(SettingsRoot, new { expense_account_id = theirs[PostingAccountRoles.PurchaseExpense], payable_account_id = theirs[PostingAccountRoles.Payables] });
        using var foreign = await two.PutAsJsonAsync(SettingsRoot, accounts);
        Assert.True((await foreign.ReadJsonAsync()).HasError("expense_account_id"));
        var rewritten = await one.PutDataAsync(SettingsRoot, accounts);

        Assert.NotEqual(created.Id(), other.Id());
        Assert.Equal(created.Id(), rewritten.Id());
    }
}
