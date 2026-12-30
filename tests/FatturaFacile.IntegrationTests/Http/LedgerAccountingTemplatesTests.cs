// <copyright file="LedgerAccountingTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerAccountingTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] SystemCodes =
    [
        "ADVANCE_REVERSAL", "EXPENSE_WITH_VAT", "INTEREST_EXPENSE", "INTEREST_INCOME", "PAYROLL_ALLOCATION", "REVENUE_WITH_VAT", "SELF_INVOICE", "TAX_PROVISION",
    ];

    [Fact]
    public async Task Index_ListsTheSystemTemplatesByCodeWithTheLocalizedName()
    {
        var world = await factory.SeedLedgerWorldAsync("TplIndex");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var request = new HttpRequestMessage(HttpMethod.Get, AccountingTemplatesRoot);
        // The language of the user comes before "Accept-Language": the explicit header overrides it
        request.Headers.Add("X-Language-Code", "de-CH");

        using var response = await http.SendAsync(request);
        var json = await response.ReadJsonAsync();
        var rows = json.GetProperty("data").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(SystemCodes, rows.Select(r => r.GetProperty("code").GetString()));
        var advance = rows[0];
        Assert.Equal("Anzahlungsbereinigung", advance.GetProperty("name").GetString());
        Assert.Equal("Storno anticipi", advance.GetProperty("names").GetProperty("it").GetString());
        Assert.Equal("Clears a received advance against the customer receivable.", advance.GetProperty("descriptions").GetProperty("en").GetString());
        Assert.True(advance.GetProperty("is_system").GetBoolean());
        Assert.True(advance.GetProperty("is_active").GetBoolean());
        Assert.Equal(("advance", "standard", "statutory"), (advance.GetProperty("category").GetString(), advance.GetProperty("journal_type").GetString(), advance.GetProperty("ledger_type").GetString()));
        Assert.Equal("tax", rows.Single(r => string.Equals(r.GetProperty("code").GetString(), "TAX_PROVISION", StringComparison.Ordinal)).GetProperty("ledger_type").GetString());
        Assert.Equal(2, advance.GetProperty("lines").GetArrayLength());
        Assert.Equal("$advances_received", advance.GetProperty("lines")[0].GetProperty("account").GetString());
        Assert.Equal(3, advance.GetProperty("parameters").GetArrayLength());
    }

    [Fact]
    public async Task Index_FallsBackToEnglishForAnUnsupportedLocale()
    {
        var world = await factory.SeedLedgerWorldAsync("TplLocale");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var advance = await http.SystemTemplateAsync("ADVANCE_REVERSAL");

        Assert.Contains(advance.GetProperty("name").GetString(), new[] { "Storno anticipi", "Advance payment reversal" });
    }

    [Fact]
    public async Task Index_FiltersByCategoryAndHidesInactiveTemplates()
    {
        var world = await factory.SeedLedgerWorldAsync("TplFilter");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var payroll = TemplateBody("OWN_PAYROLL");
        payroll["category"] = "payroll";
        _ = await http.CreateTemplateAsync(payroll);
        var hidden = TemplateBody("OWN_HIDDEN");
        hidden["category"] = "payroll";
        hidden["is_active"] = false;
        var hiddenId = (await http.CreateTemplateAsync(hidden)).Id();

        var data = await http.ReadDataAsync($"{AccountingTemplatesRoot}?category=payroll");
        using var shown = await http.GetAtAsync($"{AccountingTemplatesRoot}/{hiddenId}");

        Assert.Equal(["OWN_PAYROLL", "PAYROLL_ALLOCATION"], data.EnumerateArray().Select(r => r.GetProperty("code").GetString()));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.False((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Show_ReturnsASystemTemplateAndANotFoundForAnUnknownOne()
    {
        var world = await factory.SeedLedgerWorldAsync("TplShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var system = await http.SystemTemplateAsync("SELF_INVOICE");

        using var found = await http.GetAtAsync($"{AccountingTemplatesRoot}/{system.Id()}");
        using var missing = await http.GetAtAsync($"{AccountingTemplatesRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.Equal("SELF_INVOICE", (await found.ReadJsonAsync()).GetProperty("data").GetProperty("code").GetString());
        Assert.Equal(4, (await found.ReadJsonAsync()).GetProperty("data").GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Store_CreatesATemplateOfTheTenantWithTheDefaults()
    {
        var world = await factory.SeedLedgerWorldAsync("TplStore");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = TemplateBody("MY_TEMPLATE");
        _ = body.Remove("category");

        using var response = await http.PostAsJsonAsync(AccountingTemplatesRoot, body);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(("MY_TEMPLATE", "general", "standard", "statutory"), (data.GetProperty("code").GetString(), data.GetProperty("category").GetString(), data.GetProperty("journal_type").GetString(), data.GetProperty("ledger_type").GetString()));
        Assert.False(data.GetProperty("is_system").GetBoolean());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.Equal("About MY_TEMPLATE", data.GetProperty("description").GetString() ?? data.GetProperty("descriptions").GetProperty("en").GetString());
        Assert.Equal(3, data.GetProperty("lines").GetArrayLength());
        Assert.Equal("Net", data.GetProperty("lines")[0].GetProperty("description").GetString());
        Assert.False(data.GetProperty("lines")[1].TryGetProperty("description", out _));
    }

    [Fact]
    public async Task Store_AcceptsEveryClassifier()
    {
        var world = await factory.SeedLedgerWorldAsync("TplClassifiers");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = TemplateBody("CLASSIFIED");
        body["journal_type"] = "adjusting";
        body["ledger_type"] = "ifrs";

        var data = await http.CreateTemplateAsync(body);

        Assert.Equal(("adjusting", "ifrs"), (data.GetProperty("journal_type").GetString(), data.GetProperty("ledger_type").GetString()));
    }

    [Fact]
    public async Task Store_AllowsTheCodeOfASystemTemplateButNotTwiceInTheTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("TplCode");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateTemplateAsync(TemplateBody("SELF_INVOICE"));

        using var again = await http.PostAsJsonAsync(AccountingTemplatesRoot, TemplateBody("SELF_INVOICE"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).GetProperty("errors").TryGetProperty("code", out _));
    }

    [Fact]
    public async Task Store_AllowsTheSameCodeInAnotherTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("TplCodeA");
        var other = await factory.SeedLedgerWorldAsync("TplCodeB");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);

        _ = await http.CreateTemplateAsync(TemplateBody("SHARED_CODE"));
        _ = await otherHttp.CreateTemplateAsync(TemplateBody("SHARED_CODE"));
    }

    [Fact]
    public async Task Store_RejectsInvalidPayloadsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("TplInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var badCode = TemplateBody("lower case");
        var badClassifiers = TemplateBody("CLASSIFIERS");
        badClassifiers["category"] = "other";
        badClassifiers["journal_type"] = "other";
        badClassifiers["ledger_type"] = "other";
        var shortNames = TemplateBody("SHORT_NAMES");
        shortNames["names"] = new { it = "a", de = "b" };
        var oneLine = TemplateBody("ONE_LINE");
        oneLine["lines"] = new object[] { new { account = "$a", side = "debit", amount = "amount" } };
        var badParts = TemplateBody("BAD_PARTS");
        badParts["parameters"] = new object[] { new { key = "Bad Key", type = "other" } };
        badParts["lines"] = new object[] { new { account = "$a", side = "left", amount = "other" }, new { side = "credit" } };
        var wrongTypes = TemplateBody("WRONG_TYPES");
        wrongTypes["names"] = "text";
        wrongTypes["parameters"] = 5;
        wrongTypes["is_active"] = "maybe";
        wrongTypes["descriptions"] = new { en = 5 };

        using var empty = await http.PostAsJsonAsync(AccountingTemplatesRoot, new { });
        using var code = await http.PostAsJsonAsync(AccountingTemplatesRoot, badCode);
        using var classifiers = await http.PostAsJsonAsync(AccountingTemplatesRoot, badClassifiers);
        using var names = await http.PostAsJsonAsync(AccountingTemplatesRoot, shortNames);
        using var lines = await http.PostAsJsonAsync(AccountingTemplatesRoot, oneLine);
        using var parts = await http.PostAsJsonAsync(AccountingTemplatesRoot, badParts);
        using var wrong = await http.PostAsJsonAsync(AccountingTemplatesRoot, wrongTypes);

        Assert.All(new[] { empty, code, classifiers, names, lines, parts, wrong }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.Equal(["code", "lines", "names", "parameters"], emptyErrors.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.True((await code.ReadJsonAsync()).GetProperty("errors").TryGetProperty("code", out _));
        Assert.Equal(["category", "journal_type", "ledger_type"], (await classifiers.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(["names.fr", "names.en"], (await names.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).Reverse());
        Assert.True((await lines.ReadJsonAsync()).GetProperty("errors").TryGetProperty("lines", out _));
        var partsErrors = (await parts.ReadJsonAsync()).GetProperty("errors");
        Assert.True(partsErrors.TryGetProperty("parameters.0.key", out _));
        Assert.True(partsErrors.TryGetProperty("parameters.0.type", out _));
        Assert.True(partsErrors.TryGetProperty("lines.0.side", out _));
        Assert.True(partsErrors.TryGetProperty("lines.0.amount", out _));
        Assert.True(partsErrors.TryGetProperty("lines.1.account", out _));
        Assert.True(partsErrors.TryGetProperty("lines.1.amount", out _));
        var wrongErrors = (await wrong.ReadJsonAsync()).GetProperty("errors");
        Assert.True(wrongErrors.TryGetProperty("names", out _));
        Assert.True(wrongErrors.TryGetProperty("parameters", out _));
        Assert.True(wrongErrors.TryGetProperty("is_active", out _));
        Assert.True(wrongErrors.TryGetProperty("descriptions.en", out _));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_CreatesTheTemplateOnlyOnce()
    {
        var world = await factory.SeedLedgerWorldAsync("TplIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "tpl-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(AccountingTemplatesRoot, TemplateBody("IDEMPOTENT"), key);
        using var replay = await http.PostIdempotentAsync(AccountingTemplatesRoot, TemplateBody("IDEMPOTENT"), key);
        var list = await http.ReadDataAsync(AccountingTemplatesRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Single(list.EnumerateArray(), r => string.Equals(r.GetProperty("code").GetString(), "IDEMPOTENT", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Update_ReplacesOnlyTheFieldsThatAreSent()
    {
        var world = await factory.SeedLedgerWorldAsync("TplUpdate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await http.CreateTemplateAsync(TemplateBody("TO_CHANGE"));

        using var partial = await http.PutAsJsonAsync($"{AccountingTemplatesRoot}/{template.Id()}", new { category = "payroll", is_active = false });
        using var names = await http.PutAsJsonAsync($"{AccountingTemplatesRoot}/{template.Id()}", new { names = new { it = "Nuovo", de = "Neu", fr = "Nouveau", en = "New" }, code = "RENAMED" });
        var data = (await names.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, partial.StatusCode);
        Assert.Equal(("payroll", false), ((await partial.ReadJsonAsync()).GetProperty("data").GetProperty("category").GetString(), (await partial.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean()));
        Assert.Equal(("RENAMED", "payroll", "New", 3), (data.GetProperty("code").GetString(), data.GetProperty("category").GetString(), data.GetProperty("names").GetProperty("en").GetString(), data.GetProperty("lines").GetArrayLength()));
    }

    [Fact]
    public async Task Update_ReplacesTheParametersTheLinesAndTheDescriptions()
    {
        var world = await factory.SeedLedgerWorldAsync("TplUpdateLines");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await http.CreateTemplateAsync(TemplateBody("LINES"));
        var body = new
        {
            parameters = new object[] { new { key = "amount", type = "amount" }, new { key = "bank", type = "account" } },
            lines = new object[] { new { account = "$bank", side = "debit", amount = "amount" }, new { account = "1000", side = "credit", amount = "amount" } },
            descriptions = (object?)null,
        };

        using var response = await http.PutAsJsonAsync($"{AccountingTemplatesRoot}/{template.Id()}", body);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(2, data.GetProperty("parameters").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("descriptions").ValueKind);
    }

    [Fact]
    public async Task Update_RejectsInvalidBodiesAndAnUnknownTemplate()
    {
        var world = await factory.SeedLedgerWorldAsync("TplUpdate422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await http.CreateTemplateAsync(TemplateBody("FIRST"));
        _ = await http.CreateTemplateAsync(TemplateBody("SECOND"));
        var url = $"{AccountingTemplatesRoot}/{template.Id()}";

        using var taken = await http.PutAsJsonAsync(url, new { code = "SECOND" });
        using var itself = await http.PutAsJsonAsync(url, new { code = "FIRST" });
        using var nulls = await http.PutAsJsonAsync(url, new { code = (string?)null, names = (object?)null, lines = (object?)null, parameters = (object?)null });
        using var oneLine = await http.PutAsJsonAsync(url, new { lines = new object[] { new { account = "$a", side = "debit", amount = "amount" } } });
        using var missing = await http.PutAsJsonAsync($"{AccountingTemplatesRoot}/{Guid.NewGuid()}", new { category = "payroll" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, itself.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        Assert.Equal(["code", "lines", "names", "parameters"], (await nulls.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, oneLine.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task UpdateAndDelete_RefuseASystemTemplateWith403()
    {
        var world = await factory.SeedLedgerWorldAsync("TplSystem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var system = await http.SystemTemplateAsync("PAYROLL_ALLOCATION");
        var url = $"{AccountingTemplatesRoot}/{system.Id()}";

        using var update = await http.PutAsJsonAsync(url, new { category = "general" });
        using var delete = await http.DeleteAtAsync(url);
        using var show = await http.GetAtAsync(url);

        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal("payroll", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("category").GetString());
    }

    [Fact]
    public async Task Delete_RemovesATemplateOfTheTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("TplDelete");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await http.CreateTemplateAsync(TemplateBody("TO_DELETE"));
        var url = $"{AccountingTemplatesRoot}/{template.Id()}";

        using var delete = await http.DeleteAtAsync(url);
        using var again = await http.DeleteAtAsync(url);
        using var show = await http.GetAtAsync(url);
        using var recreate = await http.PostAsJsonAsync(AccountingTemplatesRoot, TemplateBody("TO_DELETE"));

        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await delete.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recreate.StatusCode);
    }

    [Fact]
    public async Task Preview_YieldsTheBalancedLinesOfATaxedTemplate()
    {
        var world = await factory.SeedLedgerWorldAsync("TplPreview");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var expense = await http.CreateAccountAsync("6000", type: "expense");
        _ = await http.CreateAccountAsync("2200", type: "liability");
        var payable = await http.CreateAccountAsync("2000", type: "liability");
        var costCenter = await http.CreateCostCenterAsync("CC1");
        var template = await http.SystemTemplateAsync("EXPENSE_WITH_VAT");
        var body = new
        {
            amount = 100,
            tax_rate = 22,
            accounts = new { expense = "6000", input_vat = "2200", payable = payable.Id() },
            cost_center_id = costCenter.Id(),
        };

        using var response = await http.PostAsJsonAsync($"{AccountingTemplatesRoot}/{template.Id()}/preview", body);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("122.0000", "122.0000", "0.0000", true), (data.GetProperty("total_debit").GetString(), data.GetProperty("total_credit").GetString(), data.GetProperty("difference").GetString(), data.GetProperty("is_balanced").GetBoolean()));
        var lines = data.GetProperty("lines");
        Assert.Equal(3, lines.GetArrayLength());
        Assert.Equal(expense.Id(), lines[0].GetProperty("account_id").GetString());
        Assert.Equal(("6000", "100.0000", "0.0000", 1, 1), (lines[0].GetProperty("account_code").GetString(), lines[0].GetProperty("debit_amount").GetString(), lines[0].GetProperty("credit_amount").GetString(), lines[0].GetProperty("line_number").GetInt32(), lines[0].GetProperty("template_line").GetInt32()));
        Assert.Equal(("22.0000", "122.0000"), (lines[1].GetProperty("debit_amount").GetString(), lines[2].GetProperty("credit_amount").GetString()));
        Assert.NotEqual(JsonValueKind.Null, lines[0].GetProperty("cost_center_id").ValueKind);
    }

    [Fact]
    public async Task Preview_OfATemplateWithoutTaxNeedsNoRate()
    {
        var world = await factory.SeedLedgerWorldAsync("TplPreviewPlain");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("5000", type: "expense");
        _ = await http.CreateAccountAsync("1100");
        var template = await http.SystemTemplateAsync("INTEREST_EXPENSE");

        using var response = await http.PostAsJsonAsync($"{AccountingTemplatesRoot}/{template.Id()}/preview", new { amount = "12.5", accounts = new { interest_expense = "5000", bank_account = "1100" } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("12.5000", data.GetProperty("total_debit").GetString());
        Assert.Equal(2, data.GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task Preview_RejectsInvalidInputsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("TplPreview422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("5000", type: "expense");
        _ = await http.CreateAccountAsync("1100");
        var taxed = await http.SystemTemplateAsync("EXPENSE_WITH_VAT");
        var plain = await http.SystemTemplateAsync("INTEREST_EXPENSE");
        var plainUrl = $"{AccountingTemplatesRoot}/{plain.Id()}/preview";
        var bound = new { interest_expense = "5000", bank_account = "1100" };

        using var noAmount = await http.PostAsJsonAsync(plainUrl, new { accounts = bound });
        using var tooSmall = await http.PostAsJsonAsync(plainUrl, new { amount = 0.00001, accounts = bound });
        using var badRate = await http.PostAsJsonAsync(plainUrl, new { amount = 1, tax_rate = 101, accounts = bound });
        using var badCostCenter = await http.PostAsJsonAsync(plainUrl, new { amount = 1, accounts = bound, cost_center_id = Guid.Empty });
        using var longAccount = await http.PostAsJsonAsync(plainUrl, new { amount = 1, accounts = new { interest_expense = new string('x', 61) } });
        using var noRate = await http.PostAsJsonAsync($"{AccountingTemplatesRoot}/{taxed.Id()}/preview", new { amount = 1, accounts = new { expense = "5000", input_vat = "5000", payable = "1100" } });
        using var unknownAccounts = await http.PostAsJsonAsync(plainUrl, new { amount = 1, accounts = new { interest_expense = "9999" } });
        using var wrongTypes = await http.PostAsJsonAsync(plainUrl, new { amount = "lots", accounts = "text", tax_rate = true });

        Assert.All(new[] { noAmount, tooSmall, badRate, badCostCenter, longAccount, noRate, unknownAccounts, wrongTypes }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.True((await noAmount.ReadJsonAsync()).GetProperty("errors").TryGetProperty("amount", out _));
        Assert.True((await tooSmall.ReadJsonAsync()).GetProperty("errors").TryGetProperty("amount", out _));
        Assert.True((await badRate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("tax_rate", out _));
        Assert.True((await badCostCenter.ReadJsonAsync()).GetProperty("errors").TryGetProperty("cost_center_id", out _));
        Assert.True((await longAccount.ReadJsonAsync()).GetProperty("errors").TryGetProperty("accounts.interest_expense", out _));
        Assert.True((await noRate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("tax_rate", out _));
        var unknownErrors = (await unknownAccounts.ReadJsonAsync()).GetProperty("errors");
        Assert.True(unknownErrors.TryGetProperty("accounts.interest_expense", out _));
        Assert.True(unknownErrors.TryGetProperty("accounts.bank_account", out _));
        var wrongErrors = (await wrongTypes.ReadJsonAsync()).GetProperty("errors");
        Assert.True(wrongErrors.TryGetProperty("amount", out _));
        Assert.True(wrongErrors.TryGetProperty("accounts", out _));
        Assert.True(wrongErrors.TryGetProperty("tax_rate", out _));
    }

    [Fact]
    public async Task Preview_ReturnsNotFoundForAnUnknownTemplate()
    {
        var world = await factory.SeedLedgerWorldAsync("TplPreview404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{AccountingTemplatesRoot}/{Guid.NewGuid()}/preview", new { amount = 1 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_RefusesLinesThatDoNotBalanceWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("TplPostSkewed");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("6000", type: "expense");
        _ = await http.CreateAccountAsync("2000", type: "liability");
        var skewed = TemplateBody("SKEWED");
        skewed["lines"] = new object[]
        {
            new { account = "$expense", side = "debit", amount = "amount" },
            new { account = "$payable", side = "credit", amount = "tax" },
        };
        var template = await http.CreateTemplateAsync(skewed);

        using var response = await http.PostAsJsonAsync($"{AccountingTemplatesRoot}/{template.Id()}/post", new
        {
            amount = 100,
            tax_rate = 10,
            posting_date = "2026-03-31",
            accounts = new { expense = "6000", payable = "2000" },
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("amount", out _));
    }

    [Fact]
    public async Task Post_OfABalancedTemplateCreatesTheJournalOfTheTemplate()
    {
        var world = await factory.SeedLedgerWorldAsync("TplPostJournal");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("5000", type: "expense");
        _ = await http.CreateAccountAsync("1100");
        var template = await http.SystemTemplateAsync("INTEREST_EXPENSE");
        var year = await http.CreateFiscalYearAsync(2026);
        var period = await http.CreateFiscalPeriodAsync(year.Id(), 2026, 3);

        using var response = await http.PostAsJsonAsync($"{AccountingTemplatesRoot}/{template.Id()}/post", new
        {
            amount = 10,
            posting_date = "2026-03-31",
            description = "March interest",
            status = "draft",
            post_to_ledgers = new[] { "01", "tax" },
            fiscal_period_id = period.Id(),
            accounts = new { interest_expense = "5000", bank_account = "1100" },
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var journal = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("draft", journal.GetProperty("status").GetString());
        Assert.Equal("March interest", journal.GetProperty("description").GetString());
        Assert.Equal("accounting_template", journal.GetProperty("source_document_type").GetString());
        Assert.Equal(template.Id(), journal.GetProperty("source_document_id").GetString());
        Assert.Equal(2, journal.GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task Post_RejectsInvalidInputsWith422AndAnUnknownTemplateWith404()
    {
        var world = await factory.SeedLedgerWorldAsync("TplPost422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await http.SystemTemplateAsync("INTEREST_EXPENSE");
        var url = $"{AccountingTemplatesRoot}/{template.Id()}/post";

        using var empty = await http.PostAsJsonAsync(url, new { });
        using var invalid = await http.PostAsJsonAsync(url, new
        {
            amount = 1,
            posting_date = "2026-03-31",
            description = new string('x', 501),
            status = "approved",
            post_to_ledgers = new[] { "01", "02", "03", "99" },
            fiscal_period_id = Guid.Empty,
        });
        using var wrongTypes = await http.PostAsJsonAsync(url, new { amount = 1, posting_date = "not a date", fiscal_period_id = "x", post_to_ledgers = "01" });
        using var missing = await http.PostAsJsonAsync($"{AccountingTemplatesRoot}/{Guid.NewGuid()}/post", new { amount = 1, posting_date = "2026-03-31" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["amount", "posting_date"], (await empty.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        var errors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        Assert.Equal(["description", "fiscal_period_id", "post_to_ledgers", "post_to_ledgers.3", "status"], errors.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        var wrongErrors = (await wrongTypes.ReadJsonAsync()).GetProperty("errors");
        Assert.True(wrongErrors.TryGetProperty("posting_date", out _));
        Assert.True(wrongErrors.TryGetProperty("fiscal_period_id", out _));
        Assert.True(wrongErrors.TryGetProperty("post_to_ledgers", out _));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Templates_OfAnotherTenantAreInvisible()
    {
        var world = await factory.SeedLedgerWorldAsync("TplIsolation");
        var other = await factory.SeedLedgerWorldAsync("TplIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherHttp.CreateTemplateAsync(TemplateBody("FOREIGN_ONLY"));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{AccountingTemplatesRoot}/{foreign.Id()}";

        var list = await http.ReadDataAsync(AccountingTemplatesRoot);
        using var show = await http.GetAtAsync(url);
        using var update = await http.PutAsJsonAsync(url, new { category = "payroll" });
        using var delete = await http.DeleteAtAsync(url);
        using var preview = await http.PostAsJsonAsync(url + "/preview", new { amount = 1 });
        using var post = await http.PostAsJsonAsync(url + "/post", new { amount = 1, posting_date = "2026-03-31" });

        Assert.DoesNotContain(list.EnumerateArray(), r => string.Equals(r.GetProperty("code").GetString(), "FOREIGN_ONLY", StringComparison.Ordinal));
        Assert.All(new[] { show, update, delete, preview, post }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedLedgerWorldAsync("TplAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await owner.CreateTemplateAsync(TemplateBody("ACCESS"));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var item = $"{AccountingTemplatesRoot}/{template.Id()}";
        var body = TemplateBody("NEW_ONE");

        using var anonymousList = await anonymous.GetAtAsync(AccountingTemplatesRoot);
        using var anonymousShow = await anonymous.GetAtAsync(item);
        using var anonymousStore = await anonymous.PostAsJsonAsync(AccountingTemplatesRoot, body);
        using var deniedList = await denied.GetAtAsync(AccountingTemplatesRoot);
        using var deniedShow = await denied.GetAtAsync(item);
        using var deniedStore = await denied.PostAsJsonAsync(AccountingTemplatesRoot, body);
        using var readerList = await reader.GetAtAsync(AccountingTemplatesRoot);
        using var readerShow = await reader.GetAtAsync(item);
        using var readerStore = await reader.PostAsJsonAsync(AccountingTemplatesRoot, body);
        using var readerPut = await reader.PutAsJsonAsync(item, body);
        using var readerDelete = await reader.DeleteAtAsync(item);
        using var readerPreview = await reader.PostAsJsonAsync(item + "/preview", new { amount = 1 });
        using var readerPost = await reader.PostAsJsonAsync(item + "/post", new { amount = 1, posting_date = "2026-03-31" });

        Assert.All(new[] { anonymousList, anonymousShow, anonymousStore }, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.All(new[] { deniedList, deniedShow, deniedStore }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.All(new[] { readerStore, readerPut, readerDelete, readerPreview, readerPost }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var item = $"{AccountingTemplatesRoot}/{Guid.CreateVersion7()}";

        using var create = await client.PostAsJsonAsync(AccountingTemplatesRoot, new { });
        using var update = await client.PutAsJsonAsync(item, new { });
        using var delete = await client.DeleteAtAsync(item);
        using var preview = await client.PostAsJsonAsync(item + "/preview", new { });
        using var post = await client.PostAsJsonAsync(item + "/post", new { });

        Assert.All(new[] { create, update, delete, preview, post }, r => Assert.Equal(419, (int)r.StatusCode));
    }
}
