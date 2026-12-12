// <copyright file="TreasuryBankAccountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The bank accounts of the treasury: opening and validation, the list and its filters, one account, its change, deletion, the day by
/// day balance, the balances of a day, the IBAN check, and the access and isolation rules.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryBankAccountsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/treasury/bank-accounts";
    private const string ChIban = "CH9300762011623852957";
    private const string ItIban = "IT60X0542811101000000123456";

    [Fact]
    public async Task Create_OpensTheAccountWithItsBalances_AndRefusesInvalidForms()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrBaCreate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, new
        {
            bank_name = "UBS Zurich",
            branch_name = "Paradeplatz",
            iban = "ch93 0076 2011 6238 5295 7",
            bic_swift = "ubswchzh80a",
            currency = "chf",
            account_type = "savings",
            opening_balance = 1500.5m,
            overdraft_limit = 200,
            credit_line_limit = 0,
            reconciliation_tolerance = 0.5,
            is_default = true,
            is_active = false,
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new
        {
            bank_name = new string('b', 151),
            branch_name = new string('b', 151),
            iban = "CH9300762011623852958",
            bic_swift = "x",
            qr_iban = "CH00",
            qr_iid = "1",
            besr_id = "12",
            preferred_pain_version = "05",
            reconciliation_tolerance = 1001,
            reconciliation_max_fee = 1.234,
            account_number = new string('9', 51),
            currency = "EURO",
            account_type = "wallet",
            gl_account_id = Guid.NewGuid(),
            overdraft_limit = -1,
            credit_line_limit = 1.234,
            opening_balance = 1.234,
        });
        using var duplicate = await client.PostAsJsonAsync(Root, new { bank_name = "Again", iban = ChIban, currency = "CHF" });
        using var duplicateSpaced = await client.PostAsJsonAsync(Root, new { bank_name = "Again", iban = "CH93 0076 2011 6238 5295 7", currency = "CHF" });
        using var longIban = await client.PostAsJsonAsync(Root, new { bank_name = "Long", iban = new string('1', 40), currency = "CHF" });
        using var shortCurrency = await client.PostAsJsonAsync(Root, new { bank_name = "Cur", iban = ItIban, currency = "E1" });
        using var numeric = await client.PostAsJsonAsync(Root, new { bank_name = "Cur", iban = ItIban, currency = "E1U" });
        using var wrongType = await client.PostAsJsonAsync(Root, new { bank_name = 5, iban = ItIban, currency = "EUR", is_default = "maybe" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal((ChIban, "CHF", "UBS Zurich", "Paradeplatz", "UBSWCHZH80A", "savings"), (data.GetProperty("iban").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("bank_name").GetString(), data.GetProperty("branch_name").GetString(), data.GetProperty("bic_swift").GetString(), data.GetProperty("account_type").GetString()));
        Assert.Equal((1500.5m, 1500.5m, 200m, true, true, false), (data.GetProperty("current_balance").AsDecimal(), data.GetProperty("available_balance").AsDecimal(), data.GetProperty("overdraft_limit").AsDecimal(), data.GetProperty("is_default").GetBoolean(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("is_pool_header").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("bank_name", "iban", "currency");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("bank_name", "branch_name", "iban", "bic_swift", "qr_iban", "qr_iid", "besr_id", "preferred_pain_version", "reconciliation_tolerance", "reconciliation_max_fee", "account_number", "currency", "account_type", "gl_account_id", "overdraft_limit", "credit_line_limit", "opening_balance");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("iban");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicateSpaced.StatusCode);
        (await longIban.ReadJsonAsync()).AssertErrors("iban");
        (await shortCurrency.ReadJsonAsync()).AssertErrors("currency");
        (await numeric.ReadJsonAsync()).AssertErrors("currency");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        (await wrongType.ReadJsonAsync()).AssertErrors("bank_name", "is_default");
    }

    [Fact]
    public async Task List_FiltersByCurrencyAndActiveFlag_AndShowReturnsTheAccount()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrBaList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var chf = await CreateAsync(client, "Bank B", ChIban, "CHF");
        var eur = await CreateAsync(client, "Bank A", ItIban, "EUR");
        using var off = await client.PutAsJsonAsync($"{Root}/{eur}", new { is_active = false });

        using var all = await client.GetAtAsync(Root);
        using var onlyChf = await client.GetAtAsync(Root + "?currency=chf");
        using var onlyActive = await client.GetAtAsync(Root + "?is_active=1");
        using var onlyInactive = await client.GetAtAsync(Root + "?is_active=false");
        using var values = await client.GetAtAsync(Root + "?grid_values=currency");
        using var badCurrency = await client.GetAtAsync(Root + "?currency=EURO");
        using var show = await client.GetAtAsync($"{Root}/{chf}");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(["CHF", "EUR"], await FieldAsync(all, "currency"));
        Assert.Equal(["CHF"], await FieldAsync(onlyChf, "currency"));
        Assert.Equal(["CHF"], await FieldAsync(onlyActive, "currency"));
        Assert.Equal(["EUR"], await FieldAsync(onlyInactive, "currency"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCurrency.StatusCode);
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.NotFound), (show.StatusCode, missing.StatusCode));
        Assert.Equal(chf, (await show.ReadJsonAsync()).GetProperty("data").Id());
    }

    [Fact]
    public async Task Update_ChangesTheSentFieldsOnly_AndProhibitsTheIbanTheCurrencyAndTheOpeningBalance()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrBaUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Old name", ChIban, "CHF");
        var ledger = await factory.AddLedgerAccountAsync(world.Tenant, "1099", "asset");

        using var changed = await client.PutAsJsonAsync($"{Root}/{id}", new { bank_name = "New name", branch_name = "Main", gl_account_id = ledger, is_default = true, account_type = "cash_pool_header", bic_swift = (string?)null });
        using var untouched = await client.PutAsJsonAsync($"{Root}/{id}", new { overdraft_limit = 50 });
        using var prohibited = await client.PutAsJsonAsync($"{Root}/{id}", new { iban = ItIban, currency = "EUR", opening_balance = 5 });
        using var blank = await client.PutAsJsonAsync($"{Root}/{id}", new { bank_name = string.Empty, gl_account_id = Guid.NewGuid() });
        using var missing = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { bank_name = "x" });
        var data = (await untouched.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(("New name", "Main", ledger.ToString(), true, true, 50m, ChIban, "CHF"), (data.GetProperty("bank_name").GetString(), data.GetProperty("branch_name").GetString(), data.GetProperty("gl_account_id").GetString(), data.GetProperty("is_default").GetBoolean(), data.GetProperty("is_pool_header").GetBoolean(), data.GetProperty("overdraft_limit").AsDecimal(), data.GetProperty("iban").GetString(), data.GetProperty("currency").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, prohibited.StatusCode);
        (await prohibited.ReadJsonAsync()).AssertErrors("iban", "currency", "opening_balance");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        (await blank.ReadJsonAsync()).AssertErrors("bank_name", "gl_account_id");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheAccount_AndAnUnknownOneIsNotFound()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrBaDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Doomed", ChIban, "CHF");

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        using var shown = await client.GetAtAsync($"{Root}/{id}");
        using var again = await client.DeleteAtAsync($"{Root}/{id}");
        using var reopened = await client.PostAsJsonAsync(Root, new { bank_name = "Reborn", iban = ChIban, currency = "CHF" });

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reopened.StatusCode);
    }

    [Fact]
    public async Task Balances_ReadTheBooksTheStatementsAndTheSnapshotsOfADay()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrBaBalances");
        var ledger = await factory.AddLedgerAccountAsync(world.Tenant, "1098", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var linked = await CreateAsync(client, "Linked", ChIban, "EUR", ledger);
        var unlinked = await CreateAsync(client, "Unlinked", ItIban, "EUR", openingBalance: 40m);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.AddBalanceSnapshotAsync(world.Tenant, Guid.Parse(linked), today, 77.7m);
        var charge = new { movement_type = "bank_fee", amount = 12.5m, movement_date = today.Day(), idempotency_key = "balances-fee-1" };
        using var posted = await client.PostAsJsonAsync($"{Root}/{linked}/charges", charge);
        using var closed = await client.PostAsJsonAsync($"{Root}/{unlinked}/charges", charge with { idempotency_key = "balances-fee-2" });

        using var balances = await client.GetAtAsync($"/api/v1/treasury/balances?date={today.Day()}");
        using var today0 = await client.GetAtAsync("/api/v1/treasury/balances");
        using var badDate = await client.GetAtAsync("/api/v1/treasury/balances?date=yesterday");
        using var history = await client.GetAtAsync($"{Root}/{linked}/balances?from_date={today.AddDays(-3).Day()}&to_date={today.Day()}");
        using var historyDefault = await client.GetAtAsync($"{Root}/{linked}/balances");
        using var historyUnlinked = await client.GetAtAsync($"{Root}/{unlinked}/balances");
        using var tooLong = await client.GetAtAsync($"{Root}/{linked}/balances?from_date=2025-01-01&to_date=2026-01-01");
        using var reversed = await client.GetAtAsync($"{Root}/{linked}/balances?from_date=2026-02-01&to_date=2026-01-01");
        using var malformed = await client.GetAtAsync($"{Root}/{linked}/balances?from_date=1/2/2026");
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}/balances");

        var rows = (await balances.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var linkedRow = rows.Single(r => string.Equals(r.GetProperty("iban").GetString(), ChIban, StringComparison.Ordinal));
        var unlinkedRow = rows.Single(r => string.Equals(r.GetProperty("iban").GetString(), ItIban, StringComparison.Ordinal));
        var past = (await history.ReadJsonAsync()).GetProperty("data");
        var noLedger = (await historyUnlinked.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, balances.StatusCode);
        Assert.Equal((-12.5m, 77.7m, -12.5m), (linkedRow.GetProperty("book_balance").AsDecimal(), linkedRow.GetProperty("snapshot_balance").AsDecimal(), linkedRow.GetProperty("current_balance").AsDecimal()));
        Assert.Equal(JsonValueKind.Null, unlinkedRow.GetProperty("book_balance").ValueKind);
        Assert.Equal(40m, unlinkedRow.GetProperty("current_balance").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, today0.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal((0m, 1), (past.GetProperty("opening_balance").AsDecimal(), past.GetProperty("days").GetArrayLength()));
        var day = past.GetProperty("days")[0];
        Assert.Equal((0m, 12.5m, -12.5m, -12.5m), (day.GetProperty("debit").AsDecimal(), day.GetProperty("credit").AsDecimal(), day.GetProperty("balance").AsDecimal(), past.GetProperty("at_end").GetProperty("book_balance").AsDecimal()));
        Assert.Equal(HttpStatusCode.OK, historyDefault.StatusCode);
        Assert.Equal(JsonValueKind.Null, noLedger.GetProperty("opening_balance").ValueKind);
        Assert.Equal(0, noLedger.GetProperty("days").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        (await tooLong.ReadJsonAsync()).AssertErrors("to_date");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task IbanCheck_SaysWhyAnIbanFails()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrIban");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var valid = await CheckAsync(client, "it60 x054 2811 1010 0000 0123 456");
        var format = await CheckAsync(client, "12AB");
        var country = await CheckAsync(client, "ZZ60X0542811101000000123456");
        var length = await CheckAsync(client, "IT60X05428111010000001234567");
        var checksum = await CheckAsync(client, "IT61X0542811101000000123456");
        using var empty = await client.PostAsJsonAsync("/api/v1/treasury/iban/check", new { });
        using var tooLong = await client.PostAsJsonAsync("/api/v1/treasury/iban/check", new { iban = new string('1', 65) });

        Assert.Equal((true, "IT", null), (valid.GetProperty("is_valid").GetBoolean(), valid.GetProperty("country").GetString(), valid.GetProperty("reason").GetString()));
        Assert.Equal(ItIban, valid.GetProperty("iban").GetString());
        Assert.Equal(("invalid_format", JsonValueKind.Null), (format.GetProperty("reason").GetString(), format.GetProperty("country").ValueKind));
        Assert.Equal("unknown_country", country.GetProperty("reason").GetString());
        Assert.Equal("invalid_length", length.GetProperty("reason").GetString());
        Assert.Equal("invalid_checksum", checksum.GetProperty("reason").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
    }

    [Fact]
    public async Task BankAccounts_AreReadableByMembers_ButWritingNeedsAccess_AndCompaniesAreIsolated()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrBaAccess");
        var other = await factory.SeedInvoicingWorldAsync("TrBaOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "TrBaDenied", TenantRoles.Member, "deny:treasury");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await CreateAsync(client, "Mine", ChIban, "CHF");

        using var readerList = await reader.GetAtAsync(Root);
        using var readerShow = await reader.GetAtAsync($"{Root}/{id}");
        using var readerStore = await reader.PostAsJsonAsync(Root, new { bank_name = "x", iban = ItIban, currency = "EUR" });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Root}/{id}", new { bank_name = "No" });
        using var readerDelete = await reader.DeleteAtAsync($"{Root}/{id}");
        using var readerCharge = await reader.PostAsJsonAsync($"{Root}/{id}/charges", new { });
        using var readerTransfer = await reader.PostAsJsonAsync("/api/v1/treasury/transfers", new { });
        using var deniedList = await denied.GetAtAsync(Root);
        using var deniedBalances = await denied.GetAtAsync("/api/v1/treasury/balances");
        using var anonymousList = await anonymous.GetAtAsync(Root);
        using var foreignList = await foreign.GetAtAsync(Root);
        using var foreignShow = await foreign.GetAtAsync($"{Root}/{id}");
        using var foreignUpdate = await foreign.PutAsJsonAsync($"{Root}/{id}", new { bank_name = "No" });
        using var foreignDelete = await foreign.DeleteAtAsync($"{Root}/{id}");
        using var foreignHistory = await foreign.GetAtAsync($"{Root}/{id}/balances");
        using var foreignSame = await foreign.PostAsJsonAsync(Root, new { bank_name = "Theirs", iban = ChIban, currency = "CHF" });

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCharge.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerTransfer.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedBalances.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Empty((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignHistory.StatusCode);
        Assert.Equal(HttpStatusCode.Created, foreignSame.StatusCode);
    }

    private static async Task<string> CreateAsync(HttpClient client, string name, string iban, string currency, Guid? ledger = null, decimal openingBalance = 0m)
    {
        using var response = await client.PostAsJsonAsync(Root, new { bank_name = name, iban, currency, gl_account_id = ledger, opening_balance = openingBalance });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<JsonElement> CheckAsync(HttpClient client, string iban)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/treasury/iban/check", new { iban });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<string[]> FieldAsync(HttpResponseMessage response, string field) =>
        [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(a => a.GetProperty(field).GetString()!)];
}
