// <copyright file="LedgerPayrollSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerPayrollSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Show_ATenantThatNeverSavedTheSettingsGetsEmptyOnes()
    {
        var world = await factory.SeedLedgerWorldAsync("PayShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(PayrollSettingsRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("id").ValueKind);
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("salary_expense_account_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("wage_type_accounts").ValueKind);
    }

    [Fact]
    public async Task Update_SavesTheAccountsAndShowReturnsThem()
    {
        var world = await factory.SeedLedgerWorldAsync("PaySave");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var salary = await http.CreateAccountAsync("6000", type: "expense");
        var payable = await http.CreateAccountAsync("2000", type: "liability");
        var advance = await http.CreateAccountAsync("1300", type: "asset");

        using var response = await http.PutAsJsonAsync(PayrollSettingsRoot, new
        {
            salary_expense_account_id = salary.Id(),
            employee_payable_account_id = payable.Id(),
            wage_type_accounts = new Dictionary<string, string> { ["ADVANCE"] = advance.Id() },
        });
        using var shown = await http.GetAtAsync(PayrollSettingsRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var reread = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((salary.Id(), payable.Id()), (data.GetProperty("salary_expense_account_id").GetString(), data.GetProperty("employee_payable_account_id").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("tax_payable_account_id").ValueKind);
        Assert.Equal(advance.Id(), data.GetProperty("wage_type_accounts").GetProperty("ADVANCE").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("id").ValueKind);
        Assert.Equal(data.GetProperty("id").GetString(), reread.GetProperty("id").GetString());
        Assert.Equal(salary.Id(), reread.GetProperty("salary_expense_account_id").GetString());
        Assert.Equal(advance.Id(), reread.GetProperty("wage_type_accounts").GetProperty("ADVANCE").GetString());
    }

    [Fact]
    public async Task Update_AcceptsEveryAccountField()
    {
        var world = await factory.SeedLedgerWorldAsync("PayAll");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var fields = new[] { "salary_expense_account_id", "employer_cost_account_id", "expense_allowance_account_id", "employee_payable_account_id", "social_payable_account_id", "tax_payable_account_id", "non_cash_benefit_account_id", "rounding_account_id" };
        var body = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var i = 0; i < fields.Length; i++)
        {
            var account = await http.CreateAccountAsync(string.Create(CultureInfo.InvariantCulture, $"60{i}0"));
            body[fields[i]] = account.Id();
        }

        using var response = await http.PutAsJsonAsync(PayrollSettingsRoot, body);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.All(fields, field => Assert.Equal(body[field], data.GetProperty(field).GetString()));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatAreSentAndClearsNullOnes()
    {
        var world = await factory.SeedLedgerWorldAsync("PayPartial");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var salary = await http.CreateAccountAsync("6000", type: "expense");
        var tax = await http.CreateAccountAsync("2200", type: "liability");
        var replacement = await http.CreateAccountAsync("6001", type: "expense");
        _ = await http.PutAsJsonAsync(PayrollSettingsRoot, new { salary_expense_account_id = salary.Id(), tax_payable_account_id = tax.Id() });

        using var replaced = await http.PutAsJsonAsync(PayrollSettingsRoot, new { salary_expense_account_id = replacement.Id() });
        using var cleared = await http.PutAsJsonAsync(PayrollSettingsRoot, new { tax_payable_account_id = (string?)null });
        using var untouched = await http.PutAsJsonAsync(PayrollSettingsRoot, new { });
        var afterReplace = (await replaced.ReadJsonAsync()).GetProperty("data");
        var afterClear = (await cleared.ReadJsonAsync()).GetProperty("data");
        var afterEmpty = (await untouched.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((replacement.Id(), tax.Id()), (afterReplace.GetProperty("salary_expense_account_id").GetString(), afterReplace.GetProperty("tax_payable_account_id").GetString()));
        Assert.Equal(JsonValueKind.Null, afterClear.GetProperty("tax_payable_account_id").ValueKind);
        Assert.Equal(replacement.Id(), afterClear.GetProperty("salary_expense_account_id").GetString());
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(replacement.Id(), afterEmpty.GetProperty("salary_expense_account_id").GetString());
    }

    [Fact]
    public async Task Update_SetsReplacesAndClearsTheWageTypeMap()
    {
        var world = await factory.SeedLedgerWorldAsync("PayWage");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var advance = await http.CreateAccountAsync("1300", type: "asset");
        var tfr = await http.CreateAccountAsync("2600", type: "liability");
        _ = await http.PutAsJsonAsync(PayrollSettingsRoot, new { wage_type_accounts = new Dictionary<string, string> { ["ADVANCE"] = advance.Id() } });

        using var replaced = await http.PutAsJsonAsync(PayrollSettingsRoot, new { wage_type_accounts = new Dictionary<string, string> { ["TFR"] = tfr.Id() } });
        using var untouched = await http.PutAsJsonAsync(PayrollSettingsRoot, new { });
        using var cleared = await http.PutAsJsonAsync(PayrollSettingsRoot, new { wage_type_accounts = (object?)null });
        var map = (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("wage_type_accounts");

        Assert.Equal(["TFR"], map.EnumerateObject().Select(p => p.Name));
        Assert.Equal(tfr.Id(), map.GetProperty("TFR").GetString());
        Assert.Equal(tfr.Id(), (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("wage_type_accounts").GetProperty("TFR").GetString());
        Assert.Equal(JsonValueKind.Null, (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("wage_type_accounts").ValueKind);
    }

    [Fact]
    public async Task Update_RejectsUnknownAccountsAndAccountsOfAnotherTenantWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("PayInvalid");
        var other = await factory.SeedLedgerWorldAsync("PayInvalidOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherHttp.CreateAccountAsync("6000", type: "expense");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.PutAsJsonAsync(PayrollSettingsRoot, new { salary_expense_account_id = Guid.NewGuid() });
        using var crossTenant = await http.PutAsJsonAsync(PayrollSettingsRoot, new { rounding_account_id = foreign.Id(), wage_type_accounts = new Dictionary<string, string> { ["TFR"] = foreign.Id() } });
        using var unknownWage = await http.PutAsJsonAsync(PayrollSettingsRoot, new { wage_type_accounts = new Dictionary<string, string> { ["TFR"] = Guid.NewGuid().ToString() } });

        Assert.All(new[] { unknown, crossTenant, unknownWage }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.True((await unknown.ReadJsonAsync()).GetProperty("errors").TryGetProperty("salary_expense_account_id", out _));
        var errors = (await crossTenant.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("rounding_account_id", out _));
        Assert.True(errors.TryGetProperty("wage_type_accounts.TFR", out _));
        Assert.True((await unknownWage.ReadJsonAsync()).GetProperty("errors").TryGetProperty("wage_type_accounts.TFR", out _));
    }

    [Fact]
    public async Task Update_RejectsInvalidFieldTypesWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("PayTypes");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PutAsJsonAsync(PayrollSettingsRoot, new { salary_expense_account_id = "not-a-uuid", tax_payable_account_id = 5, wage_type_accounts = new Dictionary<string, object?> { ["TFR"] = "x", ["NONE"] = null } });
        using var notAnObject = await http.PutAsJsonAsync(PayrollSettingsRoot, new { wage_type_accounts = "x" });
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["salary_expense_account_id", "tax_payable_account_id", "wage_type_accounts.NONE", "wage_type_accounts.TFR"], errors.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnObject.StatusCode);
        Assert.True((await notAnObject.ReadJsonAsync()).GetProperty("errors").TryGetProperty("wage_type_accounts", out _));
    }

    [Fact]
    public async Task Update_WithAnIdempotencyKey_IsReplayed()
    {
        var world = await factory.SeedLedgerWorldAsync("PayIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var salary = await http.CreateAccountAsync("6000", type: "expense");
        var key = "pay-" + Guid.NewGuid().ToString("N");
        using var request = new HttpRequestMessage(HttpMethod.Put, PayrollSettingsRoot) { Content = JsonContent.Create(new { salary_expense_account_id = salary.Id() }) };
        request.Headers.Add("Idempotency-Key", key);
        using var replayRequest = new HttpRequestMessage(HttpMethod.Put, PayrollSettingsRoot) { Content = JsonContent.Create(new { salary_expense_account_id = salary.Id() }) };
        replayRequest.Headers.Add("Idempotency-Key", key);

        using var first = await http.SendAsync(request);
        using var replay = await http.SendAsync(replayRequest);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Settings_OfAnotherTenantAreInvisible()
    {
        var world = await factory.SeedLedgerWorldAsync("PayIsolation");
        var other = await factory.SeedLedgerWorldAsync("PayIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherHttp.CreateAccountAsync("6000", type: "expense");
        _ = await otherHttp.PutAsJsonAsync(PayrollSettingsRoot, new { salary_expense_account_id = foreign.Id() });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(PayrollSettingsRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(JsonValueKind.Null, data.GetProperty("salary_expense_account_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("id").ValueKind);
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedLedgerWorldAsync("PayAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousShow = await anonymous.GetAtAsync(PayrollSettingsRoot);
        using var anonymousUpdate = await anonymous.PutAsJsonAsync(PayrollSettingsRoot, new { });
        using var deniedShow = await denied.GetAtAsync(PayrollSettingsRoot);
        using var deniedUpdate = await denied.PutAsJsonAsync(PayrollSettingsRoot, new { });
        using var readerShow = await reader.GetAtAsync(PayrollSettingsRoot);
        using var readerUpdate = await reader.PutAsJsonAsync(PayrollSettingsRoot, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousShow.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousUpdate.StatusCode);
        Assert.All(new[] { deniedShow, deniedUpdate, readerShow, readerUpdate }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PutAsJsonAsync(PayrollSettingsRoot, new { });

        Assert.Equal(419, (int)response.StatusCode);
    }
}
