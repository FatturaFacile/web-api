// <copyright file="TreasuryLiquidityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The statement import, the reconciliations and the liquidity routes: working capital, intercompany transfers and cash pool sweeps.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryLiquidityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Treasury = "/api/v1/treasury";
    private const string FirstIban = "IT60X0542811101000000123456";
    private const string SecondIban = "DE89370400440532013000";

    [Fact]
    public async Task Statements_AreImported_ReconciledAndApproved()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrRecon");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client, FirstIban, 1000m);

        var lines = new[]
        {
            new { booking_date = "2026-01-10", amount = 50m, description = "Credit", bank_reference = "REF-UNMATCHED-1" },
            new { booking_date = "2026-01-11", amount = -20m, description = "Debit", bank_reference = "REF-UNMATCHED-2" },
        };
        using var imported = await client.PostAsJsonAsync($"{Treasury}/statements/import", new { bank_account_id = bank, statement_date = "2026-01-31", lines });
        using var again = await client.PostAsJsonAsync($"{Treasury}/statements/import", new { bank_account_id = bank, statement_date = "2026-01-31", lines });
        using var empty = await client.PostAsJsonAsync($"{Treasury}/statements/import", new { bank_account_id = bank, statement_date = "2026-01-31", lines = Array.Empty<object>() });
        using var unknownBank = await client.PostAsJsonAsync($"{Treasury}/statements/import", new { bank_account_id = Guid.NewGuid(), statement_date = "2026-01-31", lines });
        using var invalid = await client.PostAsJsonAsync($"{Treasury}/statements/import", new { });
        var statement = (await imported.ReadJsonAsync()).GetProperty("data");
        var statementId = statement.Id();

        using var reconciled = await client.PostAsJsonAsync($"{Treasury}/reconciliations/auto-reconcile", new { bank_statement_id = statementId });
        using var unknownStatement = await client.PostAsJsonAsync($"{Treasury}/reconciliations/auto-reconcile", new { bank_statement_id = Guid.NewGuid() });
        using var noBody = await client.PostAsJsonAsync($"{Treasury}/reconciliations/auto-reconcile", new { });
        var reconciliation = (await reconciled.ReadJsonAsync()).GetProperty("data");
        var reconciliationId = reconciliation.Id();

        using var list = await client.GetAtAsync($"{Treasury}/reconciliations");
        using var approved = await client.PostAsJsonAsync($"{Treasury}/reconciliations/{reconciliationId}/approve", new { });
        using var approveUnknown = await client.PostAsJsonAsync($"{Treasury}/reconciliations/{Guid.NewGuid()}/approve", new { });
        using var matchUnknown = await client.PostAsJsonAsync($"{Treasury}/reconciliations/lines/{Guid.NewGuid()}/match", new { bank_reconciliation_id = reconciliationId, matched_entity_type = "payment_line", matched_entity_id = Guid.NewGuid() });
        using var matchInvalid = await client.PostAsJsonAsync($"{Treasury}/reconciliations/lines/{Guid.NewGuid()}/match", new { });

        Assert.Equal(HttpStatusCode.Created, imported.StatusCode);
        Assert.Equal((2, "draft"), (statement.GetProperty("lines_count").GetInt32(), statement.GetProperty("reconciliation_status").GetString()));
        // The same statement cannot be imported twice
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("duplicate_bank_statement", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        AssertMissing(unknownBank);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reconciled.StatusCode);
        Assert.Equal("in_progress", reconciliation.GetProperty("status").GetString());
        AssertMissing(unknownStatement);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.NotEmpty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("approved", (await approved.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        AssertMissing(approveUnknown);
        AssertMissing(matchUnknown);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, matchInvalid.StatusCode);
    }

    [Fact]
    public async Task WorkingCapital_IsStoredOncePerDay()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrWorkCap");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.GetAtAsync($"{Treasury}/liquidity/working-capital");
        using var second = await client.GetAtAsync($"{Treasury}/liquidity/working-capital?metric_date=2026-02-01");
        using var third = await client.GetAtAsync($"{Treasury}/liquidity/working-capital?metric_date=2026-02-01");
        using var invalid = await client.GetAtAsync($"{Treasury}/liquidity/working-capital?metric_date=nope");
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(0m, firstData.GetProperty("current_ratio").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(
            (await second.ReadJsonAsync()).GetProperty("data").Id(),
            (await third.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Transfers_MoveMoneyBetweenAccounts_AndRefuseWhatDoesNotFit()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrTransfer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await OpenBankAsync(client, FirstIban, 500m);
        var target = await OpenBankAsync(client, SecondIban, 0m);
        var dollars = await OpenBankAsync(client, "GB82WEST12345698765432", 0m, "USD");

        using var moved = await client.PostAsJsonAsync($"{Treasury}/liquidity/intercompany-transfer", Transfer(source, target, 120m));
        using var same = await client.PostAsJsonAsync($"{Treasury}/liquidity/intercompany-transfer", Transfer(source, source, 10m));
        using var mismatch = await client.PostAsJsonAsync($"{Treasury}/liquidity/intercompany-transfer", Transfer(source, dollars, 10m));
        using var unknown = await client.PostAsJsonAsync($"{Treasury}/liquidity/intercompany-transfer", Transfer(source, Guid.NewGuid().ToString(), 10m));
        using var invalid = await client.PostAsJsonAsync($"{Treasury}/liquidity/intercompany-transfer", new { });
        using var sourceAccount = await client.GetAtAsync($"{Treasury}/bank-accounts/{source}");
        using var targetAccount = await client.GetAtAsync($"{Treasury}/bank-accounts/{target}");

        Assert.Equal(HttpStatusCode.Created, moved.StatusCode);
        Assert.Equal("executed", (await moved.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, same.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        AssertMissing(unknown);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(380m, (await sourceAccount.ReadJsonAsync()).GetProperty("data").GetProperty("current_balance").AsDecimal());
        Assert.Equal(120m, (await targetAccount.ReadJsonAsync()).GetProperty("data").GetProperty("current_balance").AsDecimal());
    }

    [Fact]
    public async Task Sweep_MovesTheExcessOfTheMembersToTheHeader()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrSweep");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var header = await OpenBankAsync(client, FirstIban, 0m);
        var member = await OpenBankAsync(client, SecondIban, 800m);
        var pool = await factory.AddCashPoolAsync(world.Tenant, Guid.Parse(header), "EUR", 100m);

        using var swept = await client.PostAsJsonAsync($"{Treasury}/liquidity/pools/{pool}/sweep", new { });
        using var unknown = await client.PostAsJsonAsync($"{Treasury}/liquidity/pools/{Guid.NewGuid()}/sweep", new { });
        using var headerAccount = await client.GetAtAsync($"{Treasury}/bank-accounts/{header}");
        using var memberAccount = await client.GetAtAsync($"{Treasury}/bank-accounts/{member}");

        Assert.Equal(HttpStatusCode.OK, swept.StatusCode);
        AssertMissing(unknown);
        Assert.Equal(700m, (await headerAccount.ReadJsonAsync()).GetProperty("data").GetProperty("current_balance").AsDecimal());
        Assert.Equal(100m, (await memberAccount.ReadJsonAsync()).GetProperty("data").GetProperty("current_balance").AsDecimal());
    }

    private static void AssertMissing(HttpResponseMessage response) =>
        Assert.True(response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity, $"unexpected {response.StatusCode}");

    private static object Transfer(string source, string destination, decimal amount) => new
    {
        source_bank_account_id = source,
        destination_bank_account_id = destination,
        amount,
        currency = "EUR",
        transfer_date = "2026-02-01",
    };

    private static async Task<string> OpenBankAsync(HttpClient client, string iban, decimal opening, string currency = "EUR")
    {
        using var response = await client.PostAsJsonAsync($"{Treasury}/bank-accounts", new { bank_name = "Bank " + iban[..4], iban, currency, opening_balance = opening });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}
