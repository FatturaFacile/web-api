// <copyright file="PayrollSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The Swiss and Italian payroll settings and the set up of the payroll over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>A company reads the defaults, changes some fields of the Swiss settings and keeps the others.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task SwissSettings_AreDefaulted_AndChangedPartially()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollSwissSettings");
        var other = await factory.SeedPurchasesWorldAsync("PayrollSwissSettingsOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var defaults = await owner.GetAsync($"{Root}/settings/swiss");
        var initial = (await defaults.ReadJsonAsync()).GetProperty("data");
        using var changed = await owner.PutAsJsonAsync($"{Root}/settings/swiss", new
        {
            ahv_employee_rate_percent = 5.5,
            bvg_employer_share_percent = 60,
            default_work_canton = "ZH",
            uvg_insurer = "Suva",
            withholding_debtor_numbers = new[] { "A1", "B2" },
            alv_annual_ceiling = 150000,
        });
        var saved = (await changed.ReadJsonAsync()).GetProperty("data");
        using var second = await owner.PutAsJsonAsync($"{Root}/settings/swiss", new { uvg_insurer = (string?)null, ahv_member_number = "756.1234" });
        using var unchanged = await owner.PutAsync($"{Root}/settings/swiss", content: null);
        using var shown = await owner.GetAsync($"{Root}/settings/swiss");
        var current = (await shown.ReadJsonAsync()).GetProperty("data");
        using var otherShown = await otherOwner.GetAsync($"{Root}/settings/swiss");
        var otherCurrent = (await otherShown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, defaults.StatusCode);
        Assert.Equal(JsonValueKind.Null, initial.GetProperty("id").ValueKind);
        Assert.Equal("5.3000", initial.GetProperty("ahv_employee_rate_percent").GetString());
        Assert.Equal("148200.00", initial.GetProperty("alv_annual_ceiling").GetString());
        Assert.Equal("50.0000", initial.GetProperty("bvg_employer_share_percent").GetString());
        Assert.Equal("TI", initial.GetProperty("default_work_canton").GetString());
        Assert.Equal(0, initial.GetProperty("withholding_debtor_numbers").GetArrayLength());
        Assert.True(initial.GetProperty("is_generic").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, saved.GetProperty("id").ValueKind);
        Assert.Equal("5.5000", saved.GetProperty("ahv_employee_rate_percent").GetString());
        Assert.Equal("Suva", saved.GetProperty("uvg_insurer").GetString());
        Assert.False(saved.GetProperty("is_generic").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unchanged.StatusCode);
        Assert.Equal("5.5000", current.GetProperty("ahv_employee_rate_percent").GetString());
        Assert.Equal("5.3000", current.GetProperty("ahv_employer_rate_percent").GetString());
        Assert.Equal("60.0000", current.GetProperty("bvg_employer_share_percent").GetString());
        Assert.Equal("150000.00", current.GetProperty("alv_annual_ceiling").GetString());
        Assert.Equal("ZH", current.GetProperty("default_work_canton").GetString());
        Assert.Equal(JsonValueKind.Null, current.GetProperty("uvg_insurer").ValueKind);
        Assert.Equal("756.1234", current.GetProperty("ahv_member_number").GetString());
        Assert.Equal(["A1", "B2"], [.. current.GetProperty("withholding_debtor_numbers").EnumerateArray().Select(n => n.GetString()!)]);
        Assert.Equal("5.3000", otherCurrent.GetProperty("ahv_employee_rate_percent").GetString());
        Assert.Equal(JsonValueKind.Null, otherCurrent.GetProperty("id").ValueKind);

        using var cleared = await owner.PutAsJsonAsync($"{Root}/settings/swiss", new { withholding_debtor_numbers = (string[]?)null });
        Assert.Equal(0, (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("withholding_debtor_numbers").GetArrayLength());
    }

    /// <summary>The Swiss settings refuse the values the rules of the payroll do not allow.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task SwissSettings_RejectBadValues()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollSwissSettingsErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var bad = await owner.PutAsJsonAsync($"{Root}/settings/swiss", new
        {
            ahv_employee_rate_percent = 25,
            alv_annual_ceiling = 0,
            uvg_annual_ceiling = -5,
            bvg_employer_share_percent = 40,
            bvg_risk_rate_percent = 101,
            pensioner_allowance_monthly = -1,
            default_work_canton = "XX",
            ahv_member_number = new string('1', 51),
            uvg_insurer = new string('u', 256),
            withholding_debtor_numbers = new[] { new string('9', 51) },
            ktg_employee_rate_percent = (decimal?)null,
        });
        var errors = await bad.ReadJsonAsync();
        using var typed = await owner.PutAsJsonAsync($"{Root}/settings/swiss", new { ahv_employer_rate_percent = "abc", withholding_debtor_numbers = 5 });
        using var nullCanton = await owner.PutAsJsonAsync($"{Root}/settings/swiss", new { default_work_canton = (string?)null });
        using var forbiddenShow = await member.GetAsync($"{Root}/settings/swiss");
        using var forbiddenUpdate = await member.PutAsJsonAsync($"{Root}/settings/swiss", new { uvg_insurer = "x" });
        using var unauthorized = await anonymous.GetAsync($"{Root}/settings/swiss");
        using var unauthorizedUpdate = await anonymous.PutAsJsonAsync($"{Root}/settings/swiss", new { uvg_insurer = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var field in new[]
        {
            "ahv_employee_rate_percent", "alv_annual_ceiling", "uvg_annual_ceiling", "bvg_employer_share_percent", "bvg_risk_rate_percent",
            "pensioner_allowance_monthly", "default_work_canton", "ahv_member_number", "uvg_insurer", "withholding_debtor_numbers.0", "ktg_employee_rate_percent",
        })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullCanton.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorizedUpdate.StatusCode);
    }

    /// <summary>A company reads the default Italian settings and changes them.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task ItalianSettings_AreDefaulted_ChangedAndValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollItalianSettings");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var defaults = await owner.GetAsync($"{Root}/settings/italian");
        var initial = (await defaults.ReadJsonAsync()).GetProperty("data");
        using var changed = await owner.PutAsJsonAsync($"{Root}/settings/italian", new { inps_company_number = "123456", inail_code = "IN-1", employee_inps_rate_percent = 9.5 });
        using var second = await owner.PutAsJsonAsync($"{Root}/settings/italian", new { inps_office_code = "MI01", inail_code = (string?)null });
        using var unchanged = await owner.PutAsync($"{Root}/settings/italian", content: null);
        using var shown = await owner.GetAsync($"{Root}/settings/italian");
        var current = (await shown.ReadJsonAsync()).GetProperty("data");
        using var bad = await owner.PutAsJsonAsync($"{Root}/settings/italian", new
        {
            inps_company_number = new string('1', 31),
            inps_office_code = new string('1', 31),
            inail_code = new string('1', 31),
            employee_inps_rate_percent = 101,
            employer_inps_rate_percent = -1,
        });
        var errors = await bad.ReadJsonAsync();
        using var forbidden = await member.GetAsync($"{Root}/settings/italian");
        using var forbiddenUpdate = await member.PutAsJsonAsync($"{Root}/settings/italian", new { inail_code = "x" });
        using var unauthorized = await anonymous.GetAsync($"{Root}/settings/italian");

        Assert.Equal(JsonValueKind.Null, initial.GetProperty("id").ValueKind);
        Assert.Equal("9.1900", initial.GetProperty("employee_inps_rate_percent").GetString());
        Assert.Equal("29.0000", initial.GetProperty("employer_inps_rate_percent").GetString());
        Assert.True(initial.GetProperty("is_generic").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unchanged.StatusCode);
        Assert.Equal("123456", current.GetProperty("inps_company_number").GetString());
        Assert.Equal("MI01", current.GetProperty("inps_office_code").GetString());
        Assert.Equal(JsonValueKind.Null, current.GetProperty("inail_code").ValueKind);
        Assert.Equal("9.5000", current.GetProperty("employee_inps_rate_percent").GetString());
        Assert.Equal("29.0000", current.GetProperty("employer_inps_rate_percent").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var field in new[] { "inps_company_number", "inps_office_code", "inail_code", "employee_inps_rate_percent", "employer_inps_rate_percent" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The set up creates the Swiss settings once.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Setup_CreatesTheSettings_Once()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollSetup");
        var stored = await factory.SeedPurchasesWorldAsync("PayrollSetupStored");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var storedOwner = await factory.CreateBearerClientAsync(stored.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var first = await owner.PostAsync($"{Root}/setup", content: null);
        using var second = await owner.PostAsync($"{Root}/setup", content: null);
        using var shown = await owner.GetAsync($"{Root}/settings/swiss");
        using var saved = await storedOwner.PutAsJsonAsync($"{Root}/settings/swiss", new { uvg_insurer = "Suva" });
        using var afterSave = await storedOwner.PostAsync($"{Root}/setup", content: null);
        using var again = await storedOwner.PostAsync($"{Root}/setup", content: null);
        using var kept = await storedOwner.GetAsync($"{Root}/settings/swiss");
        using var forbidden = await member.PostAsync($"{Root}/setup", content: null);
        using var unauthorized = await anonymous.PostAsync($"{Root}/setup", content: null);

        Assert.True((await first.ReadJsonAsync()).GetProperty("data").GetProperty("changed").GetBoolean());
        Assert.False((await second.ReadJsonAsync()).GetProperty("data").GetProperty("changed").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("id").ValueKind);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        // The wage types were still missing; the settings that were saved stay as they are
        Assert.True((await afterSave.ReadJsonAsync()).GetProperty("data").GetProperty("changed").GetBoolean());
        Assert.False((await again.ReadJsonAsync()).GetProperty("data").GetProperty("changed").GetBoolean());
        Assert.Equal("Suva", (await kept.ReadJsonAsync()).GetProperty("data").GetProperty("uvg_insurer").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
