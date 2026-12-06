// <copyright file="CommissionsLedgerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CommissionsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CommissionsLedgerTests(CommissionsLedgerFactory factory) : IClassFixture<CommissionsLedgerFactory>
{
    [Fact]
    public async Task Settings_RefuseAccountsThatDoNotExistForTheTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComLedgerAccounts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var unknown = Guid.NewGuid();
        var known = Guid.NewGuid();
        factory.Ledger.UnknownAccounts.Add(unknown);

        using var expense = await client.PutAsJsonAsync(SettingsRoot, new { expense_account_id = unknown, payable_account_id = known });
        using var payable = await client.PutAsJsonAsync(SettingsRoot, new { expense_account_id = known, payable_account_id = unknown });
        using var valid = await client.PutAsJsonAsync(SettingsRoot, new { expense_account_id = known, payable_account_id = known });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, expense.StatusCode);
        Assert.True((await expense.ReadJsonAsync()).HasError("expense_account_id"));
        Assert.True((await payable.ReadJsonAsync()).HasError("payable_account_id"));
        Assert.Equal(HttpStatusCode.OK, valid.StatusCode);
    }

    [Fact]
    public async Task ARefusalOfTheLedger_KeepsTheApproval_UntilThePostSucceeds()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComLedgerRefusal");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 1000m, rita);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var expense = Guid.NewGuid();
        var payable = Guid.NewGuid();
        _ = await client.PutDataAsync(SettingsRoot, new { expense_account_id = expense, payable_account_id = payable });
        var statement = await client.StatementOfAsync(rita);
        factory.Ledger.Refusal = "The fiscal period is closed.";

        var approved = await client.PostDataAsync($"{StatementsRoot}/{statement.Id()}/approve", new { });
        using var refused = await client.PostAsJsonAsync($"{StatementsRoot}/{statement.Id()}/post", new { });
        factory.Ledger.Refusal = null;
        var posted = await client.PostDataAsync($"{StatementsRoot}/{statement.Id()}/post", new { });

        Assert.Equal(("approved", "pending", "The fiscal period is closed."), (approved.TextOf("status"), approved.TextOf("ledger_status"), approved.TextOf("ledger_error")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("The fiscal period is closed.", (await refused.ReadJsonAsync()).TextOf("message"));
        Assert.Equal(("approved", "posted", factory.Ledger.Entry.ToString()), (posted.TextOf("status"), posted.TextOf("ledger_status"), posted.TextOf("journal_entry_id")));
        var request = factory.Ledger.LastRequest!;
        Assert.Equal((Guid.Parse(statement.Id()), new DateOnly(2026, 3, 31), 100m, "EUR", expense, payable), (request.StatementId, request.PostingDate, request.Amount, request.Currency, request.ExpenseAccountId, request.PayableAccountId));
    }

    [Fact]
    public async Task Approve_PostsTheStatementWhenTheLedgerAccepts()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComLedgerAccepts");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 1000m, rita);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PutDataAsync(SettingsRoot, new { expense_account_id = Guid.NewGuid(), payable_account_id = Guid.NewGuid() });
        var statement = await client.StatementOfAsync(rita);

        var approved = await client.PostDataAsync($"{StatementsRoot}/{statement.Id()}/approve", new { });
        var paid = await client.PostDataAsync($"{StatementsRoot}/{statement.Id()}/paid", new { });

        Assert.Equal(("approved", "posted", factory.Ledger.Entry.ToString()), (approved.TextOf("status"), approved.TextOf("ledger_status"), approved.TextOf("journal_entry_id")));
        Assert.Equal(("paid", "posted"), (paid.TextOf("status"), paid.TextOf("ledger_status")));
    }

    [Fact]
    public async Task TheAccountsOfTheSettings_MustStillExistWhenPosting()
    {
        var world = await factory.SeedInvoicingWorldAsync("ComLedgerForeign");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var rita = await factory.AddRepresentativeAsync(world.Tenant, 10m);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, contact, March, 1000m, rita);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var gone = Guid.NewGuid();
        _ = await client.PutDataAsync(SettingsRoot, new { expense_account_id = gone, payable_account_id = Guid.NewGuid() });
        factory.Ledger.UnknownAccounts.Add(gone);
        var statement = await client.StatementOfAsync(rita);

        var approved = await client.PostDataAsync($"{StatementsRoot}/{statement.Id()}/approve", new { });

        Assert.Equal(("pending", "Commission posting refused: the accounts do not belong to this company."), (approved.TextOf("ledger_status"), approved.TextOf("ledger_error")));
    }
}
