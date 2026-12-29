// <copyright file="TreasurySmartReconciliationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The smart reconciliation workbench: run, list, apply, reject, refresh, undo and the guards.</summary>
/// <param name="factory">The API host.</param>
public sealed class TreasurySmartReconciliationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/treasury/smart-reconciliation";
    private const string Iban = BankingTestSupport.Iban;
    private const string FiscalCode = "RSSMRA80A01H501U";

    [Fact]
    public async Task Run_ProposesAndAppliesTheConfidentMatch_ThenUndoesIt()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrSmartRun");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Rossi SpA", iban: null, fiscalCode: FiscalCode);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-9001", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 100m);
        var statement = await ImportAsync(client, "S-1", "EUR", (100m, "Payment " + FiscalCode, "Rossi"), (7m, "unrelated", "Nobody"));

        using var run = await client.PostAsJsonAsync($"{Root}/run", new { statement_id = statement, auto_apply = true });
        var counters = (await run.ReadJsonAsync()).GetProperty("data");
        using var reconciled = await client.GetAtAsync($"{Root}/lines?status=reconciled&search=payment");
        var line = (await reconciled.ReadJsonAsync()).GetProperty("data")[0];
        using var summary = await client.GetAtAsync($"{Root}/summary");
        var totals = (await summary.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, run.StatusCode);
        Assert.Equal(1, counters.GetProperty("applied").GetInt32());
        Assert.Equal(invoice.ToString(), line.GetProperty("matched_document_id").GetString());
        Assert.Equal("applied", line.GetProperty("proposals")[0].GetProperty("status").GetString());
        Assert.Equal(1, totals.GetProperty("reconciled_lines").GetInt32());
        Assert.Equal(1, totals.GetProperty("applied_proposals").GetInt32());

        using var undo = await client.PostAsync($"{Root}/lines/{line.Id()}/unmatch", content: null);
        using var proposals = await client.GetAtAsync($"{Root}/lines?with_proposals=true&min_confidence=90&direction=credit&statement_id={statement}");
        var open = (await proposals.ReadJsonAsync()).GetProperty("data")[0];

        Assert.Equal(HttpStatusCode.OK, undo.StatusCode);
        Assert.False((await undo.ReadJsonAsync()).GetProperty("data").GetProperty("reconciled").GetBoolean());
        Assert.Equal("pending", open.GetProperty("proposals")[0].GetProperty("status").GetString());
    }

    [Fact]
    public async Task Proposals_AreRejectedForGood_AndAppliedByHand()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrSmartHand");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Bianchi Srl", iban: null, fiscalCode: null);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-7001", new DateOnly(2026, 3, 1), null, 100m);
        var statement = await ImportAsync(client, "S-2", "EUR", (90m, "Invoice INV-7001", "Bianchi"));
        using var run = await client.PostAsJsonAsync($"{Root}/run", new { statement_id = statement });
        using var listed = await client.GetAtAsync($"{Root}/lines");
        var line = (await listed.ReadJsonAsync()).GetProperty("data")[0];
        var proposal = line.GetProperty("proposals")[0];

        using var rejected = await client.PostAsync($"{Root}/proposals/{proposal.Id()}/reject", content: null);
        using var again = await client.PostAsync($"{Root}/proposals/{proposal.Id()}/reject", content: null);
        using var refreshed = await client.PostAsync($"{Root}/lines/{line.Id()}/refresh", content: null);
        using var applyRejected = await client.PostAsync($"{Root}/proposals/{proposal.Id()}/apply", content: null);

        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(0, (await refreshed.ReadJsonAsync()).GetProperty("data").GetProperty("proposals").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, applyRejected.StatusCode);

        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-7002", new DateOnly(2026, 3, 2), null, 90m);
        using var second = await client.PostAsync($"{Root}/lines/{line.Id()}/refresh", content: null);
        var next = (await second.ReadJsonAsync()).GetProperty("data").GetProperty("proposals")[0];
        using var applied = await client.PostAsync($"{Root}/proposals/{next.Id()}/apply", content: null);

        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        Assert.True((await applied.ReadJsonAsync()).GetProperty("data").GetProperty("reconciled").GetBoolean());
    }

    [Fact]
    public async Task SupplierLine_SettlesThePayableByItsNumber()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrSmartSupplier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPayableInvoiceAsync(world.Tenant, "PINV-5001");
        var statement = await ImportAsync(client, "S-3", "EUR", (-10m, "PINV-5001", "Supplier"));
        using var run = await client.PostAsJsonAsync($"{Root}/run", new { statement_id = statement });
        using var listed = await client.GetAtAsync($"{Root}/lines");
        var proposal = (await listed.ReadJsonAsync()).GetProperty("data")[0].GetProperty("proposals")[0];

        using var applied = await client.PostAsync($"{Root}/proposals/{proposal.Id()}/apply", content: null);

        Assert.Equal(invoice.ToString(), proposal.GetProperty("document_id").GetString());
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
    }

    [Fact]
    public async Task Refusals_CoverValidationMissingRecordsAndAccess()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrSmartBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);

        using var noStatement = await client.PostAsJsonAsync($"{Root}/run", new { });
        using var unknownStatement = await client.PostAsJsonAsync($"{Root}/run", new { statement_id = Guid.NewGuid() });
        using var unknownLine = await client.PostAsync($"{Root}/lines/{Guid.NewGuid()}/refresh", content: null);
        using var unknownUnmatch = await client.PostAsync($"{Root}/lines/{Guid.NewGuid()}/unmatch", content: null);
        using var unknownApply = await client.PostAsync($"{Root}/proposals/{Guid.NewGuid()}/apply", content: null);
        using var unknownReject = await client.PostAsync($"{Root}/proposals/{Guid.NewGuid()}/reject", content: null);
        using var badFilters = await client.GetAtAsync($"{Root}/lines?status=x&direction=y&min_confidence=200");
        using var deniedLines = await denied.GetAtAsync($"{Root}/lines");
        using var readerRun = await reader.PostAsJsonAsync($"{Root}/run", new { statement_id = Guid.NewGuid() });

        (await noStatement.ReadJsonAsync()).AssertErrors("statement_id");
        (await badFilters.ReadJsonAsync()).AssertErrors("status", "direction", "min_confidence");
        Assert.All(new[] { unknownStatement, unknownLine, unknownUnmatch, unknownApply, unknownReject }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(HttpStatusCode.Forbidden, deniedLines.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRun.StatusCode);
    }

    private static async Task<string> ImportAsync(HttpClient client, string number, string currency, params (decimal Amount, string Text, string Name)[] lines)
    {
        using var account = await client.PostAsJsonAsync("/api/v1/treasury/bank-accounts", new { bank_name = "Bank", iban = Iban, currency });
        Assert.Equal(HttpStatusCode.Created, account.StatusCode);
        var bank = (await account.ReadJsonAsync()).GetProperty("data").Id();
        using var response = await client.PostAsJsonAsync("/api/v1/treasury/statements/import", new
        {
            bank_account_id = bank,
            statement_number = number,
            statement_date = "2026-03-10",
            format = "CAMT_053",
            opening_balance = 0m,
            closing_balance = lines.Sum(l => l.Amount),
            lines = lines.Select(l => new { booking_date = "2026-03-10", value_date = "2026-03-10", amount = l.Amount, remittance_information = l.Text, counterparty_name = l.Name }),
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        return data.Id();
    }
}
