// <copyright file="TreasuryCashRegistersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The cash registers: opening, the receipts and payments posted on them, the retries with the same client key, the closing of the
/// days with the difference booked on the account of the banking preferences, and the refusals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryCashRegistersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Registers = "/api/v1/treasury/cash-registers";

    private static string Today => DateOnly.FromDateTime(DateTime.UtcNow).Day();

    private static string Yesterday => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1).Day();

    [Fact]
    public async Task Register_IsOpened_Shown_AndListed()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrCashOpen");
        var ledger = await factory.AddLedgerAccountAsync(world.Tenant, "1101", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Registers, new { code = "CASH-1", name = "Front desk", currency = "eur", gl_account_id = ledger, opening_balance = 120.5m });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var shown = await client.GetAtAsync($"{Registers}/{data.Id()}");
        using var list = await client.GetAtAsync(Registers);
        using var values = await client.GetAtAsync(Registers + "?grid_values=code");
        using var unknown = await client.GetAtAsync($"{Registers}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("CASH-1", "EUR", 120.5m, 120.5m, true), (data.GetProperty("code").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("opening_balance").AsDecimal(), data.GetProperty("current_balance").AsDecimal(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("last_closed_date").ValueKind);
        Assert.Equal(data.Id(), (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(["CASH-1"], (await list.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Register_RefusesInvalidForms()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrCashOpenBad");
        var ledger = await factory.AddLedgerAccountAsync(world.Tenant, "1111", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await client.PostAsJsonAsync(Registers, new { code = "DUP", name = "One", currency = "EUR", gl_account_id = ledger });

        using var empty = await client.PostAsJsonAsync(Registers, new { });
        using var invalid = await client.PostAsJsonAsync(Registers, new { code = new string('c', 31), name = new string('n', 151), currency = "EU1", gl_account_id = ledger, opening_balance = -1 });
        using var shortCurrency = await client.PostAsJsonAsync(Registers, new { code = "X", name = "X", currency = "EURO", gl_account_id = ledger });
        using var decimals = await client.PostAsJsonAsync(Registers, new { code = "X", name = "X", currency = "EUR", gl_account_id = ledger, opening_balance = 1.234m });
        using var duplicate = await client.PostAsJsonAsync(Registers, new { code = "DUP", name = "Two", currency = "EUR", gl_account_id = ledger });
        using var unknownAccount = await client.PostAsJsonAsync(Registers, new { code = "Y", name = "Y", currency = "EUR", gl_account_id = Guid.NewGuid() });
        using var wrongType = await client.PostAsJsonAsync(Registers, new { code = 5, name = true, currency = 1, gl_account_id = "x", opening_balance = "ten" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "currency", "gl_account_id");
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "currency", "opening_balance");
        (await shortCurrency.ReadJsonAsync()).AssertErrors("currency");
        (await decimals.ReadJsonAsync()).AssertErrors("opening_balance");
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        (await unknownAccount.ReadJsonAsync()).AssertErrors("gl_account_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Movements_PostOneBalancedEntry_AndARetryReturnsTheSameMovement()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrCashMove");
        var cash = await factory.AddLedgerAccountAsync(world.Tenant, "1121", "asset");
        var counter = await factory.AddLedgerAccountAsync(world.Tenant, "4121", "revenue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var register = await OpenAsync(client, "CASH-M", cash, 100m);
        var path = $"{Registers}/{register}/movements";

        using var receipt = await client.PostAsJsonAsync(path, Movement("in", 50m, counter, "rcpt-1", Today));
        using var retry = await client.PostAsJsonAsync(path, Movement("in", 50m, counter, "rcpt-1", Today));
        using var payment = await client.PostAsJsonAsync(path, new { movement_date = Yesterday, direction = "out", payment_method = "cheque", amount = 30m, counter_account_id = counter, description = "Supplies", reference = "REF-1", idempotency_key = "pay-1" });
        using var tooMuch = await client.PostAsJsonAsync(path, Movement("out", 500m, counter, "pay-2", Today));
        using var list = await client.GetAtAsync(path);
        using var values = await client.GetAtAsync(path + "?grid_values=direction");
        var posted = (await receipt.ReadJsonAsync()).GetProperty("data");
        var paid = (await payment.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, receipt.StatusCode);
        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        Assert.Equal(posted.Id(), (await retry.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(("in", "cash", 50m), (posted.GetProperty("direction").GetString(), posted.GetProperty("payment_method").GetString(), posted.GetProperty("amount").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, posted.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(("cheque", "REF-1"), (paid.GetProperty("payment_method").GetString(), paid.GetProperty("reference").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        (await tooMuch.ReadJsonAsync()).AssertErrors("amount");
        Assert.Equal(120m, (await RegisterAsync(client, register)).GetProperty("current_balance").AsDecimal());
        Assert.Equal((20m, -20m), (await factory.NetDebitAsync(cash), await factory.NetDebitAsync(counter)));
        Assert.Equal(2, await factory.CountEntriesAsync(world.Tenant, JournalTypes.TreasuryCashMovementSource));
        Assert.Equal(["in", "out"], (await list.ReadJsonAsync()).Strings("direction"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Movements_RefuseInvalidFormsAndUnknownRegisters()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrCashMoveBad");
        var cash = await factory.AddLedgerAccountAsync(world.Tenant, "1131", "asset");
        var counter = await factory.AddLedgerAccountAsync(world.Tenant, "4131", "revenue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var register = await OpenAsync(client, "CASH-B", cash, 10m);
        var path = $"{Registers}/{register}/movements";
        var tomorrow = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1).Day();

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var invalid = await client.PostAsJsonAsync(path, new { movement_date = tomorrow, direction = "sideways", payment_method = "card", amount = 0, counter_account_id = counter, description = new string('d', 256), reference = new string('r', 101), idempotency_key = new string('k', 101) });
        using var unknownCounter = await client.PostAsJsonAsync(path, Movement("in", 1m, Guid.NewGuid(), "u-1", Today));
        using var unknownRegister = await client.PostAsJsonAsync($"{Registers}/{Guid.NewGuid()}/movements", Movement("in", 1m, counter, "u-2", Today));
        using var movements = await client.GetAtAsync($"{Registers}/{Guid.NewGuid()}/movements");
        using var closings = await client.GetAtAsync($"{Registers}/{Guid.NewGuid()}/closings");
        using var close = await client.PostAsJsonAsync($"{Registers}/{Guid.NewGuid()}/close", new { closing_date = Today, counted_balance = 1 });

        (await empty.ReadJsonAsync()).AssertErrors("movement_date", "direction", "amount", "counter_account_id", "description", "idempotency_key");
        (await invalid.ReadJsonAsync()).AssertErrors("movement_date", "direction", "payment_method", "amount", "description", "reference", "idempotency_key");
        (await unknownCounter.ReadJsonAsync()).AssertErrors("counter_account_id");
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound), (unknownRegister.StatusCode, movements.StatusCode, closings.StatusCode, close.StatusCode));
    }

    [Fact]
    public async Task Close_BooksTheShortage_ClosesTheDay_AndRefusesWhatFollows()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrCashClose");
        var cash = await factory.AddLedgerAccountAsync(world.Tenant, "1141", "asset");
        var counter = await factory.AddLedgerAccountAsync(world.Tenant, "4141", "revenue");
        var difference = await factory.AddLedgerAccountAsync(world.Tenant, "6141", "expense");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var register = await OpenAsync(client, "CASH-C", cash, 100m);
        var path = $"{Registers}/{register}/movements";
        using var receipt = await client.PostAsJsonAsync(path, Movement("in", 50m, counter, "c-1", Today));
        using var payment = await client.PostAsJsonAsync(path, Movement("out", 30m, counter, "c-2", Yesterday));

        using var empty = await client.PostAsJsonAsync($"{Registers}/{register}/close", new { });
        using var invalid = await client.PostAsJsonAsync($"{Registers}/{register}/close", new { closing_date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1).Day(), counted_balance = -1, notes = new string('n', 1001) });
        using var skipped = await client.PostAsJsonAsync($"{Registers}/{register}/close", new { closing_date = Yesterday, counted_balance = 70 });
        using var notConfigured = await client.PostAsJsonAsync($"{Registers}/{register}/close", new { closing_date = Today, counted_balance = 110 });
        using var configure = await client.PutAsJsonAsync("/api/v1/settings/preferences/banking", new { ledger_defaults = new { cash_difference_account_code = "6141" } });
        using var closed = await client.PostAsJsonAsync($"{Registers}/{register}/close", new { closing_date = Today, counted_balance = 110, notes = "Short by ten" });
        using var again = await client.PostAsJsonAsync($"{Registers}/{register}/close", new { closing_date = Today, counted_balance = 110 });
        using var afterClose = await client.PostAsJsonAsync(path, Movement("in", 1m, counter, "c-3", Today));
        using var closings = await client.GetAtAsync($"{Registers}/{register}/closings");
        using var closingValues = await client.GetAtAsync($"{Registers}/{register}/closings?grid_values=closing_date");
        var closing = (await closed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (receipt.StatusCode, payment.StatusCode));
        (await empty.ReadJsonAsync()).AssertErrors("closing_date", "counted_balance");
        (await invalid.ReadJsonAsync()).AssertErrors("closing_date", "counted_balance", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, skipped.StatusCode);
        (await skipped.ReadJsonAsync()).AssertErrors("closing_date");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notConfigured.StatusCode);
        (await notConfigured.ReadJsonAsync()).AssertErrors("counted_balance");
        Assert.Equal(HttpStatusCode.OK, configure.StatusCode);
        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        Assert.Equal((70m, 50m, 0m, 120m, 110m, -10m), (closing.GetProperty("opening_balance").AsDecimal(), closing.GetProperty("total_in").AsDecimal(), closing.GetProperty("total_out").AsDecimal(), closing.GetProperty("expected_balance").AsDecimal(), closing.GetProperty("counted_balance").AsDecimal(), closing.GetProperty("difference").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, closing.GetProperty("difference_journal_entry_id").ValueKind);
        Assert.Equal("Short by ten", closing.GetProperty("notes").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, afterClose.StatusCode);
        (await afterClose.ReadJsonAsync()).AssertErrors("movement_date");
        var register2 = await RegisterAsync(client, register);
        Assert.Equal((110m, Today), (register2.GetProperty("current_balance").AsDecimal(), register2.GetProperty("last_closed_date").GetString()));
        Assert.Equal(10m, await factory.NetDebitAsync(difference));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.TreasuryCashDifferenceSource));
        Assert.Single((await closings.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, closingValues.StatusCode);
    }

    [Fact]
    public async Task Close_BooksTheSurplus_AndABalancedTillPostsNothing()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrCashSurplus");
        var cash = await factory.AddLedgerAccountAsync(world.Tenant, "1151", "asset");
        var difference = await factory.AddLedgerAccountAsync(world.Tenant, "6151", "expense");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var configure = await client.PutAsJsonAsync("/api/v1/settings/preferences/banking", new { ledger_defaults = new { cash_difference_account_code = "6151" } });
        var surplus = await OpenAsync(client, "CASH-S", cash, 20m);
        var balanced = await OpenAsync(client, "CASH-T", cash, 20m);

        using var over = await client.PostAsJsonAsync($"{Registers}/{surplus}/close", new { closing_date = Today, counted_balance = 25 });
        using var exact = await client.PostAsJsonAsync($"{Registers}/{balanced}/close", new { closing_date = Today, counted_balance = 20 });
        var overData = (await over.ReadJsonAsync()).GetProperty("data");
        var exactData = (await exact.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(5m, overData.GetProperty("difference").AsDecimal());
        Assert.Equal(JsonValueKind.Null, exactData.GetProperty("difference_journal_entry_id").ValueKind);
        Assert.Equal((5m, -5m), (await factory.NetDebitAsync(cash), await factory.NetDebitAsync(difference)));
        Assert.Equal(HttpStatusCode.OK, configure.StatusCode);
    }

    [Fact]
    public async Task Movements_WithTheSameKeyAtOnce_NeverAnswerWithAServerError()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrCashRace");
        var cash = await factory.AddLedgerAccountAsync(world.Tenant, "1161", "asset");
        var counter = await factory.AddLedgerAccountAsync(world.Tenant, "4161", "revenue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var register = await OpenAsync(client, "CASH-R", cash, 0m);

        var responses = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => client.PostAsJsonAsync($"{Registers}/{register}/movements", Movement("in", 5m, counter, "race-1", Today))));
        var codes = responses.Select(r => r.StatusCode).ToList();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        Assert.DoesNotContain(codes, c => (int)c >= 500);
        Assert.Contains(HttpStatusCode.Created, codes);
        Assert.All(codes, c => Assert.Contains(c, new[] { HttpStatusCode.Created, HttpStatusCode.OK, HttpStatusCode.Conflict }));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.TreasuryCashMovementSource));
        Assert.Equal(5m, (await RegisterAsync(client, register)).GetProperty("current_balance").AsDecimal());
    }

    private static object Movement(string direction, decimal amount, Guid counter, string key, string date) =>
        new { movement_date = date, direction, amount, counter_account_id = counter, description = "Till " + key, idempotency_key = key };

    private static async Task<string> OpenAsync(HttpClient client, string code, Guid ledger, decimal opening)
    {
        using var response = await client.PostAsJsonAsync(Registers, new { code, name = "Register " + code, currency = "EUR", gl_account_id = ledger, opening_balance = opening });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<JsonElement> RegisterAsync(HttpClient client, string register)
    {
        using var response = await client.GetAtAsync($"{Registers}/{register}");
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
