// <copyright file="PayrollComplianceDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The withholding tax statements, the Swissdec declaration and the withholding tax tariffs over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollComplianceDocumentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>A statement is shown while it is open and closed once for a canton.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Statements_AreShown_AndClosedOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollStatementsClose");
        var other = await factory.SeedPurchasesWorldAsync("PayrollStatementsCloseOther");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        await factory.SeedProfileAsync(world.Tenant, anna, p => p.WorkCanton = "ZH");
        await factory.SeedProfileAsync(world.Tenant, ben, p => p.WorkCanton = "BE");
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 1), PayrollRunStatuses.Final, 5_000m, ("9050", -300m));
        _ = await factory.SeedPayslipAsync(world.Tenant, ben, (2026, 1), PayrollRunStatuses.Final, 4_000m, ("9050", -200m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 2), PayrollRunStatuses.Draft, 9_999m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var everyone = await owner.GetAsync($"{Root}/withholding-statements?year=2026&period_type=monthly&period=1");
        var all = (await everyone.ReadJsonAsync()).GetProperty("data");
        using var zurich = await owner.GetAsync($"{Root}/withholding-statements?year=2026&period_type=quarterly&period=1&canton=ZH");
        var zurichStatement = (await zurich.ReadJsonAsync()).GetProperty("data");
        using var february = await owner.GetAsync($"{Root}/withholding-statements?year=2026&period_type=monthly&period=2&canton=ZH");

        Assert.Equal(HttpStatusCode.OK, everyone.StatusCode);
        Assert.Equal(2, all.GetProperty("employees").GetArrayLength());
        Assert.Equal("9000.00", all.GetProperty("total_gross_salary").GetString());
        Assert.Equal("open", all.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, all.GetProperty("canton").ValueKind);
        Assert.Equal(JsonValueKind.Null, all.GetProperty("id").ValueKind);
        Assert.Equal(1, zurichStatement.GetProperty("employees").GetArrayLength());
        Assert.Equal("5000.00", zurichStatement.GetProperty("total_gross_salary").GetString());
        Assert.Equal("ZH", zurichStatement.GetProperty("canton").GetString());
        Assert.Equal(0, (await february.ReadJsonAsync()).GetProperty("data").GetProperty("employees").GetArrayLength());

        using var closed = await owner.PostAsJsonAsync($"{Root}/withholding-statements", new { year = 2026, period_type = "quarterly", period = 1, canton = "ZH" });
        var statement = (await closed.ReadJsonAsync()).GetProperty("data");
        using var closedAgain = await owner.PostAsJsonAsync($"{Root}/withholding-statements", new { year = 2026, period_type = "quarterly", period = 1, canton = "ZH" });
        using var otherCanton = await owner.PostAsJsonAsync($"{Root}/withholding-statements", new { year = 2026, period_type = "quarterly", period = 1, canton = "BE" });
        using var shown = await owner.GetAsync($"{Root}/withholding-statements?year=2026&period_type=quarterly&period=1&canton=ZH");
        var reopened = (await shown.ReadJsonAsync()).GetProperty("data");
        using var stillOpen = await owner.GetAsync($"{Root}/withholding-statements?year=2026&period_type=quarterly&period=1&canton=TI");
        using var foreignShown = await otherOwner.GetAsync($"{Root}/withholding-statements?year=2026&period_type=quarterly&period=1&canton=ZH");
        using var foreignClose = await otherOwner.PostAsJsonAsync($"{Root}/withholding-statements", new { year = 2026, period_type = "quarterly", period = 1, canton = "ZH" });

        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal("closed", statement.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, statement.GetProperty("closed_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, statement.GetProperty("id").ValueKind);
        Assert.Equal("5000.00", statement.GetProperty("total_gross_salary").GetString());
        Assert.Equal(HttpStatusCode.Conflict, closedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, otherCanton.StatusCode);
        Assert.Equal("closed", reopened.GetProperty("status").GetString());
        Assert.Equal(statement.GetProperty("id").GetString(), reopened.GetProperty("id").GetString());
        Assert.Equal("open", (await stillOpen.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("open", (await foreignShown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, foreignClose.StatusCode);
    }

    /// <summary>The statement routes refuse bad periods and strangers.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Statements_RejectBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollStatementErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var none = await owner.GetAsync($"{Root}/withholding-statements");
        using var badCanton = await owner.GetAsync($"{Root}/withholding-statements?year=2026&period_type=annual&period=1&canton=XX");
        using var badPeriod = await owner.GetAsync($"{Root}/withholding-statements?year=2026&period_type=monthly&period=13");
        using var noBody = await owner.PostAsync($"{Root}/withholding-statements", content: null);
        using var typed = await owner.PostAsJsonAsync($"{Root}/withholding-statements", new { year = "now", period_type = 5, period = "x", canton = 7 });
        using var noCanton = await owner.PostAsJsonAsync($"{Root}/withholding-statements", new { year = 2026, period_type = "annual", period = 1 });
        using var forbiddenShow = await member.GetAsync($"{Root}/withholding-statements?year=2026&period_type=annual&period=1");
        using var forbiddenClose = await member.PostAsJsonAsync($"{Root}/withholding-statements", new { year = 2026, period_type = "annual", period = 1, canton = "ZH" });
        using var unauthorized = await anonymous.GetAsync($"{Root}/withholding-statements?year=2026&period_type=annual&period=1");

        var noneErrors = await none.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True(noneErrors.HasError("year"));
        Assert.True(noneErrors.HasError("period_type"));
        Assert.True(noneErrors.HasError("period"));
        Assert.True((await badCanton.ReadJsonAsync()).HasError("canton"));
        Assert.True((await badPeriod.ReadJsonAsync()).HasError("period"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True((await noCanton.ReadJsonAsync()).HasError("canton"));
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenClose.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The Swissdec declaration is shown, checked and recorded, never as certified.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Swissdec_IsShown_Checked_AndRecorded()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollSwissdec");
        var other = await factory.SeedPurchasesWorldAsync("PayrollSwissdecOther");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 1), PayrollRunStatuses.Final, 5_000m, ("9050", -300m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 2), PayrollRunStatuses.Final, 5_100.5m);
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 3), PayrollRunStatuses.Draft, 9_999m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var declaration = await owner.GetAsync($"{Root}/swissdec/declaration?year=2026");
        var shown = (await declaration.ReadJsonAsync()).GetProperty("data");
        using var older = await owner.GetAsync($"{Root}/swissdec/declaration?year=2026&version=5.0");
        using var status = await owner.GetAsync($"{Root}/swissdec/status");
        var certification = (await status.ReadJsonAsync()).GetProperty("data");
        using var missingNumber = await owner.GetAsync($"{Root}/swissdec/readiness?year=2026");
        var readiness = (await missingNumber.ReadJsonAsync()).GetProperty("data");
        await factory.UpdateEmployeeAsync(anna, e => e.SwissAhvNumber = "756.1234.5678.97");
        using var withNumber = await owner.GetAsync($"{Root}/swissdec/readiness?year=2026&version=5.0");
        var complete = (await withNumber.ReadJsonAsync()).GetProperty("data");
        using var emptyYear = await owner.GetAsync($"{Root}/swissdec/readiness?year=2025");
        var emptyReadiness = (await emptyYear.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, declaration.StatusCode);
        Assert.Equal("6.0", shown.GetProperty("version").GetString());
        Assert.Equal(1, shown.GetProperty("employee_count").GetInt32());
        Assert.Equal("10100.50", shown.GetProperty("total_gross_salary").GetString());
        Assert.False(shown.GetProperty("certified").GetBoolean());
        Assert.Equal(2, shown.GetProperty("employees")[0].GetProperty("months_paid").GetInt32());
        Assert.Equal("5.0", (await older.ReadJsonAsync()).GetProperty("data").GetProperty("version").GetString());
        Assert.False(certification.GetProperty("certified").GetBoolean());
        Assert.Equal("record_only", certification.GetProperty("mode").GetString());
        Assert.Equal(2, certification.GetProperty("supported_versions").GetArrayLength());
        Assert.False(readiness.GetProperty("ready").GetBoolean());
        Assert.False(readiness.GetProperty("certified").GetBoolean());
        Assert.False(Check(readiness, "ahv_numbers"));
        Assert.True(Check(readiness, "final_payslips"));
        Assert.True(Check(complete, "ahv_numbers"));
        Assert.Equal("5.0", complete.GetProperty("version").GetString());
        Assert.False(emptyReadiness.GetProperty("ready").GetBoolean());
        Assert.False(Check(emptyReadiness, "final_payslips"));

        using var transmitted = await owner.PostAsJsonAsync($"{Root}/swissdec/transmissions", new { year = 2026 });
        var receipt = (await transmitted.ReadJsonAsync()).GetProperty("data");
        using var again = await owner.PostAsJsonAsync($"{Root}/swissdec/transmissions", new { year = 2026, version = "5.0" });
        using var emptyTransmission = await owner.PostAsJsonAsync($"{Root}/swissdec/transmissions", new { year = 2025 });
        using var foreignTransmission = await otherOwner.PostAsJsonAsync($"{Root}/swissdec/transmissions", new { year = 2026 });

        Assert.Equal(HttpStatusCode.OK, transmitted.StatusCode);
        Assert.StartsWith("SD-2026-", receipt.GetProperty("declaration_id").GetString(), StringComparison.Ordinal);
        Assert.Equal("recorded", receipt.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, receipt.GetProperty("received_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.NotEqual(receipt.GetProperty("declaration_id").GetString(), (await again.ReadJsonAsync()).GetProperty("data").GetProperty("declaration_id").GetString());
        Assert.Equal(HttpStatusCode.Conflict, emptyTransmission.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, foreignTransmission.StatusCode);
    }

    /// <summary>The Swissdec routes refuse bad requests and strangers.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Swissdec_RejectsBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollSwissdecErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var noYear = await owner.GetAsync($"{Root}/swissdec/declaration");
        using var badVersion = await owner.GetAsync($"{Root}/swissdec/readiness?year=2026&version=4.0");
        using var noBody = await owner.PostAsync($"{Root}/swissdec/transmissions", content: null);
        using var typed = await owner.PostAsJsonAsync($"{Root}/swissdec/transmissions", new { year = "this", version = 6 });
        using var forbidden = await member.GetAsync($"{Root}/swissdec/status");
        using var forbiddenTransmission = await member.PostAsJsonAsync($"{Root}/swissdec/transmissions", new { year = 2026 });
        using var unauthorized = await anonymous.GetAsync($"{Root}/swissdec/status");

        Assert.True((await noYear.ReadJsonAsync()).HasError("year"));
        Assert.True((await badVersion.ReadJsonAsync()).HasError("version"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenTransmission.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>A tariff file is imported from JSON, a form field or an upload, and a new import replaces the old rows.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Tariffs_AreImported_AndSummarised()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollTariffs");
        var other = await factory.SeedPurchasesWorldAsync("PayrollTariffsOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var file = string.Join("\r\n", Row("TI", "A0N", "20260101", 0), Row("TI", "A0N", "20260101", 1000), Row("TI", "B1Y", "20260101", 0), "03 deleted record");

        using var empty = await owner.GetAsync($"{Root}/withholding-tax-tariffs");
        using var imported = await owner.PostAsJsonAsync($"{Root}/withholding-tax-tariffs/import", new { content = file });
        using var summary = await owner.GetAsync($"{Root}/withholding-tax-tariffs");
        var first = (await summary.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var replaced = await owner.PostAsJsonAsync($"{Root}/withholding-tax-tariffs/import", new { content = Row("TI", "A0N", "20260101", 0) });
        using var form = await owner.PostAsync($"{Root}/withholding-tax-tariffs/import", new FormUrlEncodedContent([new KeyValuePair<string, string>("content", Row("ZH", "A0N", "20250101", 0))]));
        using var upload = new MultipartFormDataContent { { new StringContent(Row("BE", "H1N", "20260101", 0) + "\r\n" + Row("BE", "H2N", "20260101", 0), Encoding.UTF8), "file", "tariffs.txt" } };
        using var uploaded = await owner.PostAsync($"{Root}/withholding-tax-tariffs/import", upload);
        using var again = await owner.GetAsync($"{Root}/withholding-tax-tariffs");
        var rows = (await again.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var foreign = await otherOwner.GetAsync($"{Root}/withholding-tax-tariffs");

        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, imported.StatusCode);
        Assert.Equal(3, (await imported.ReadJsonAsync()).GetProperty("data").GetProperty("imported").GetInt32());
        Assert.Equal("TI", first.Single().GetProperty("canton").GetString());
        Assert.Equal("2026-01-01", first.Single().GetProperty("valid_from").GetString());
        Assert.Equal(2, first.Single().GetProperty("tariff_codes").GetInt32());
        Assert.Equal(3, first.Single().GetProperty("rows").GetInt32());
        Assert.Equal(1, (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("imported").GetInt32());
        Assert.Equal(HttpStatusCode.OK, form.StatusCode);
        Assert.Equal(2, (await uploaded.ReadJsonAsync()).GetProperty("data").GetProperty("imported").GetInt32());
        Assert.Equal(["BE", "TI", "ZH"], [.. rows.Select(r => r.GetProperty("canton").GetString()!)]);
        Assert.Equal(1, rows.Single(r => string.Equals(r.GetProperty("canton").GetString(), "TI", StringComparison.Ordinal)).GetProperty("rows").GetInt32());
        Assert.Equal(2, rows.Single(r => string.Equals(r.GetProperty("canton").GetString(), "BE", StringComparison.Ordinal)).GetProperty("rows").GetInt32());
        Assert.Equal(0, (await foreign.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>The tariff routes refuse empty and unreadable files and strangers.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Tariffs_RejectBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollTariffErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var noContent = await owner.PostAsJsonAsync($"{Root}/withholding-tax-tariffs/import", new { });
        using var typed = await owner.PostAsJsonAsync($"{Root}/withholding-tax-tariffs/import", new { content = 5 });
        using var brokenJson = await owner.PostAsync($"{Root}/withholding-tax-tariffs/import", new StringContent("{", Encoding.UTF8, "application/json"));
        using var emptyForm = await owner.PostAsync($"{Root}/withholding-tax-tariffs/import", new FormUrlEncodedContent([]));
        using var garbage = await owner.PostAsJsonAsync($"{Root}/withholding-tax-tariffs/import", new { content = "this is not a tariff file" });
        using var forbiddenList = await member.GetAsync($"{Root}/withholding-tax-tariffs");
        using var forbiddenImport = await member.PostAsJsonAsync($"{Root}/withholding-tax-tariffs/import", new { content = "x" });
        using var unauthorized = await anonymous.GetAsync($"{Root}/withholding-tax-tariffs");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noContent.StatusCode);
        Assert.True((await noContent.ReadJsonAsync()).HasError("content"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, brokenJson.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyForm.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, garbage.StatusCode);
        Assert.True((await garbage.ReadJsonAsync()).HasError("content"));
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenImport.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private static bool Check(JsonElement readiness, string code) =>
        readiness.GetProperty("checks").EnumerateArray().Single(c => string.Equals(c.GetProperty("code").GetString(), code, StringComparison.Ordinal)).GetProperty("passed").GetBoolean();

    private static string Row(string canton, string code, string validFrom, int incomeFrom) =>
        "0601" + canton + code.PadRight(10) + validFrom + (incomeFrom * 100).ToString("000000000", System.Globalization.CultureInfo.InvariantCulture) + "00000010000000000025001250";
}
