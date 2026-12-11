// <copyright file="ReturnsSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The return window, the reason codes and the reverse logistics configuration.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = Root + "/settings";

    private const string Reasons = Root + "/reason-codes";

    private const string Config = Root + "/reverse-logistics/config";

    [Fact]
    public async Task Settings_StartWithTheDefaultWindowAndReasonCodesAndAreNotSeededTwice()
    {
        var world = await factory.SeedReturnsWorldAsync("RetSettingsDefault");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.GetAtAsync(Settings);
        using var second = await client.GetAtAsync(Settings);
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        var codes = data.GetProperty("reason_codes").EnumerateArray().Select(r => r.GetProperty("code").GetString()!).ToList();

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(30, data.GetProperty("return_window_days").GetInt32());
        Assert.Equal(11, codes.Count);
        Assert.Equal(codes.Order(StringComparer.Ordinal), codes);
        Assert.Contains("warranty_defect", codes);
        Assert.Equal(11, (await second.ReadJsonAsync()).GetProperty("data").GetProperty("reason_codes").GetArrayLength());
        var defective = data.GetProperty("reason_codes").EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), "defective", StringComparison.Ordinal));
        Assert.Equal((true, true, "Defective or not working"), (defective.GetProperty("is_defect").GetBoolean(), defective.GetProperty("is_active").GetBoolean(), defective.GetProperty("label").GetString()));
    }

    [Fact]
    public async Task Settings_ChangeTheWindowAndValidateIt()
    {
        var world = await factory.SeedReturnsWorldAsync("RetSettingsWindow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<string[]> KeysAsync(object body)
        {
            using var response = await client.PutAsJsonAsync(Settings, body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            return await response.ErrorKeysAsync();
        }

        using var changed = await client.PutAsJsonAsync(Settings, new { return_window_days = 90 });
        var changedData = (await changed.ReadJsonAsync()).GetProperty("data");
        using var again = await client.GetAtAsync(Settings);
        using var zero = await client.PutAsJsonAsync(Settings, new { return_window_days = 0 });

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(90, changedData.GetProperty("return_window_days").GetInt32());
        Assert.Equal(11, changedData.GetProperty("reason_codes").GetArrayLength());
        Assert.Equal(90, (await again.ReadJsonAsync()).GetProperty("data").GetProperty("return_window_days").GetInt32());
        Assert.Equal(0, (await zero.ReadJsonAsync()).GetProperty("data").GetProperty("return_window_days").GetInt32());
        Assert.Equal(["return_window_days"], await KeysAsync(new { }));
        Assert.Equal(["return_window_days"], await KeysAsync(new { return_window_days = -1 }));
        Assert.Equal(["return_window_days"], await KeysAsync(new { return_window_days = 3651 }));
        Assert.Equal(["return_window_days"], await KeysAsync(new { return_window_days = "soon" }));
    }

    [Fact]
    public async Task ReasonCodes_AreCreatedChangedListedAndRemoved()
    {
        var world = await factory.SeedReturnsWorldAsync("RetReasons");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Reasons, new { code = "bad_packaging", label = "Bad packaging", is_defect = true });
        var reason = (await created.ReadJsonAsync()).GetProperty("data");
        var id = reason.Id();
        using var duplicate = await client.PostAsJsonAsync(Reasons, new { code = "bad_packaging", label = "Again" });
        using var changed = await client.PutAsJsonAsync($"{Reasons}/{id}", new { code = "ignored", label = "Poor packaging", is_defect = false, is_active = false });
        var changedData = (await changed.ReadJsonAsync()).GetProperty("data");
        using var labelOnly = await client.PutAsJsonAsync($"{Reasons}/{id}", new { label = "Poor packing" });
        var labelData = (await labelOnly.ReadJsonAsync()).GetProperty("data");
        using var all = await client.GetAtAsync(Reasons);
        using var active = await client.GetAtAsync(Reasons + "?active=true");
        using var inactive = await client.GetAtAsync(Reasons + "?active=0");
        using var removed = await client.DeleteAtAsync($"{Reasons}/{id}");
        using var removedAgain = await client.DeleteAtAsync($"{Reasons}/{id}");
        using var missing = await client.PutAsJsonAsync($"{Reasons}/{Guid.NewGuid()}", new { label = "Nothing" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("bad_packaging", "Bad packaging", true, true), (reason.GetProperty("code").GetString(), reason.GetProperty("label").GetString(), reason.GetProperty("is_defect").GetBoolean(), reason.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(["code"], await duplicate.ErrorKeysAsync());
        Assert.Equal(("bad_packaging", "Poor packaging", false, false), (changedData.GetProperty("code").GetString(), changedData.GetProperty("label").GetString(), changedData.GetProperty("is_defect").GetBoolean(), changedData.GetProperty("is_active").GetBoolean()));
        Assert.Equal(("Poor packing", false), (labelData.GetProperty("label").GetString(), labelData.GetProperty("is_active").GetBoolean()));
        Assert.Equal(12, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(11, (await active.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(12, (await inactive.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.True((await removed.ReadJsonAsync()).GetProperty("data").GetProperty("deleted").GetBoolean());
        Assert.Equal((HttpStatusCode.NotFound, "return_reason_not_found"), (removedAgain.StatusCode, await removedAgain.ProblemCodeAsync()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ReasonCodes_ValidateTheirFields()
    {
        var world = await factory.SeedReturnsWorldAsync("RetReasonsInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Reasons, new { });
        using var pattern = await client.PostAsJsonAsync(Reasons, new { code = "Bad-Code", label = new string('l', 121), is_defect = "maybe" });
        using var list = await client.GetAtAsync(Reasons);
        var id = (await list.ReadJsonAsync()).GetProperty("data")[0].Id();
        using var blank = await client.PutAsJsonAsync($"{Reasons}/{id}", new { label = " " });
        using var wrongType = await client.PutAsJsonAsync($"{Reasons}/{id}", new { is_active = "no" });

        Assert.Equal(["code", "label"], await empty.ErrorKeysAsync());
        Assert.Equal(["code", "is_defect", "label"], await pattern.ErrorKeysAsync());
        Assert.Equal(["label"], await blank.ErrorKeysAsync());
        Assert.Equal(["is_active"], await wrongType.ErrorKeysAsync());
    }

    [Fact]
    public async Task ReverseLogisticsConfig_GivesTheRulesTheActiveReasonsTheGradesAndTheTaxRules()
    {
        var world = await factory.SeedReturnsWorldAsync("RetConfig");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostAsJsonAsync(Reasons, new { code = "custom_reason", label = "Custom reason" });
        using var other = await client.PostAsJsonAsync(Reasons, new { code = "retired", label = "Retired", is_active = false });

        using var response = await client.GetAtAsync(Config);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var reasons = data.GetProperty("reason_codes").EnumerateArray().ToDictionary(r => r.GetProperty("code").GetString()!, r => r.GetProperty("label").GetString()!);
        var grades = data.GetProperty("grades").EnumerateArray().ToList();
        var settings = data.GetProperty("settings");
        var rules = data.GetProperty("tax_rules");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Created, other.StatusCode);
        Assert.Equal((30, 730, 10m, 15, 20m, 35m), (settings.GetProperty("return_window_days").GetInt32(), settings.GetProperty("warranty_window_days").GetInt32(), settings.GetProperty("default_restocking_fee_percent").GetDecimal(), settings.GetProperty("advance_replacement_sla_days").GetInt32(), settings.GetProperty("outlet_devaluation_grade_b_percent").GetDecimal(), settings.GetProperty("outlet_devaluation_grade_c_percent").GetDecimal()));
        Assert.Equal(12, reasons.Count);
        Assert.Equal("Custom reason", reasons["custom_reason"]);
        Assert.Equal("DOA (Dead On Arrival)", reasons["doa"]);
        Assert.DoesNotContain("retired", reasons.Keys);
        Assert.Equal(["grade_a", "grade_b", "grade_c", "scrap_or_supplier"], grades.Select(g => g.GetProperty("code").GetString()));
        Assert.Equal(["restock_primary", "convert_b_stock", "convert_b_stock", "return_to_supplier"], grades.Select(g => g.GetProperty("default_disposition").GetString()));
        Assert.Equal([0m, 20m, 35m, 100m], grades.Select(g => g.GetProperty("default_devaluation_percent").GetDecimal()));
        Assert.Contains("A —", grades[0].GetProperty("label").GetString(), StringComparison.Ordinal);
        Assert.Contains("DPR 633/72", rules.GetProperty("it_art26_summary").GetString(), StringComparison.Ordinal);
        Assert.Contains("N2.2", rules.GetProperty("it_art26_n2_2_explanation").GetString(), StringComparison.Ordinal);
        Assert.Contains("Art. 41", rules.GetProperty("ch_art41_summary").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Settings_AreReadByAnyoneWithAccessAndWrittenByTheWritersOnly()
    {
        var world = await factory.SeedReturnsWorldAsync("RetSettingsAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = (await (await owner.GetAtAsync(Reasons)).ReadJsonAsync()).GetProperty("data")[0].Id();

        async Task<HttpStatusCode[]> TryAsync(HttpClient client) =>
        [
            (await client.GetAtAsync(Settings)).StatusCode,
            (await client.GetAtAsync(Reasons)).StatusCode,
            (await client.GetAtAsync(Config)).StatusCode,
            (await client.PutAsJsonAsync(Settings, new { return_window_days = 10 })).StatusCode,
            (await client.PostAsJsonAsync(Reasons, new { code = "x_reason", label = "X" })).StatusCode,
            (await client.PutAsJsonAsync($"{Reasons}/{id}", new { label = "Renamed" })).StatusCode,
            (await client.DeleteAtAsync($"{Reasons}/{id}")).StatusCode,
        ];

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(HttpStatusCode.Forbidden, 7), await TryAsync(denied));
        Assert.Equal(Enumerable.Repeat(HttpStatusCode.Unauthorized, 7), await TryAsync(anonymous));
        using var untouched = await owner.GetAtAsync(Settings);
        Assert.Equal(30, (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("return_window_days").GetInt32());
        Assert.Equal(JsonValueKind.Array, (await (await owner.GetAtAsync(Reasons)).ReadJsonAsync()).GetProperty("data").ValueKind);
    }
}
