// <copyright file="PayrollFrontierProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The frontier profile, the border municipalities and the Art. 165 simulation of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollFrontierProfileTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root;

    /// <summary>A profile that is not stored yet is reported with its anomalies; the others have no access.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Profile_WithoutPayrollData_ReportsTheAnomalies()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollProfileShow");
        var employee = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var foreign = await factory.SeedEmployeeAsync(world.Foreign, "Fritz", "Fremd");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await owner.GetAsync($"{Root}/employees/{employee}/frontier-profile?year=2026");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var missing = await owner.GetAsync($"{Root}/employees/{Guid.NewGuid()}/frontier-profile");
        using var otherCompany = await owner.GetAsync($"{Root}/employees/{foreign}/frontier-profile");
        using var forbidden = await member.GetAsync($"{Root}/employees/{employee}/frontier-profile");
        using var unauthorized = await anonymous.GetAsync($"{Root}/employees/{employee}/frontier-profile");
        using var badYear = await owner.GetAsync($"{Root}/employees/{employee}/frontier-profile?year=2023");
        using var badType = await owner.GetAsync($"{Root}/employees/{employee}/frontier-profile?year=abc");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Anna Verdi", data.GetProperty("employee_name").GetString());
        Assert.Equal("CH", data.GetProperty("residence_country").GetString());
        Assert.True(data.GetProperty("returns_daily").GetBoolean());
        Assert.False(data.GetProperty("apply_80_percent_basis").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("municipality").ValueKind);
        var eligibility = data.GetProperty("eligibility");
        Assert.Equal("not_covered", eligibility.GetProperty("suggested_regime").GetString());
        Assert.Equal("not_covered", eligibility.GetProperty("effective_regime").GetString());
        Assert.True(eligibility.GetProperty("regime_matches").GetBoolean());
        Assert.Equal(
            ["residence_not_italy", "canton_not_border", "municipality_unverified"],
            eligibility.GetProperty("issues").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCompany.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.True((await badYear.ReadJsonAsync()).HasError("year"));
        Assert.True((await badType.ReadJsonAsync()).HasError("year"));
    }

    /// <summary>Saving the profile stores the fields, finds the municipality in the zone and classifies the worker.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Profile_IsSaved_AndClassified()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollProfileSave");
        var employee = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        await factory.SeedProfileAsync(world.Tenant, employee, profile => profile.ResidenceCountry = "IT");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var saved = await owner.PutAsJsonAsync($"{Root}/employees/{employee}/frontier-profile", new
        {
            year = 2026,
            regime = "old",
            status_valid_from = "2020-01-01",
            continuous_employment_since = "2019-05-01",
            employment_interrupted = false,
            residence_municipality_istat = "013075",
            returns_daily = true,
            work_canton = "ti",
            swiss_permit_type = "G",
            apply_80_percent_basis = true,
        });
        var data = (await saved.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("TI", data.GetProperty("work_canton").GetString());
        Assert.Equal("013075", data.GetProperty("residence_municipality_istat").GetString());
        Assert.Equal("Como", data.GetProperty("municipality").GetProperty("name").GetString());
        Assert.Equal("CO", data.GetProperty("municipality").GetProperty("province").GetString());
        Assert.Equal(5d, data.GetProperty("municipality").GetProperty("distance_km").GetDouble());
        Assert.True(data.GetProperty("municipality").GetProperty("in_border_zone").GetBoolean());
        Assert.Equal("G", data.GetProperty("permit_type").GetString());
        Assert.Equal("old", data.GetProperty("regime").GetString());
        Assert.Equal("2020-01-01", data.GetProperty("status_valid_from").GetString());
        Assert.Equal("2019-05-01", data.GetProperty("continuous_employment_since").GetString());
        Assert.True(data.GetProperty("apply_80_percent_basis").GetBoolean());
        var eligibility = data.GetProperty("eligibility");
        Assert.Equal("old", eligibility.GetProperty("suggested_regime").GetString());
        Assert.Equal("old", eligibility.GetProperty("effective_regime").GetString());
        Assert.Equal(0, eligibility.GetProperty("issues").GetArrayLength());

        var stored = await factory.ReadProfileAsync(employee);
        Assert.Equal("TI", stored.WorkCanton);
        Assert.Equal("IT", stored.ResidenceCountry);
        Assert.True(stored.FrontierCommuneInZone);
        Assert.Equal(new DateOnly(2019, 5, 1), stored.FrontierContinuousSince);

        using var partial = await owner.PutAsJsonAsync($"{Root}/employees/{employee}/frontier-profile", new { year = 2026, returns_daily = false });
        var changed = (await partial.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("old", changed.GetProperty("regime").GetString());
        Assert.Equal("TI", changed.GetProperty("work_canton").GetString());
        Assert.False(changed.GetProperty("returns_daily").GetBoolean());
        Assert.Equal(
            ["not_daily_return", "regime_mismatch"],
            changed.GetProperty("eligibility").GetProperty("issues").EnumerateArray().Select(x => x.GetString()));

        using var cleared = await owner.PutAsJsonAsync($"{Root}/employees/{employee}/frontier-profile", new { regime = (string?)null, residence_municipality_istat = (string?)null, work_canton = (string?)null });
        var emptied = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, emptied.GetProperty("regime").ValueKind);
        Assert.Equal(JsonValueKind.Null, emptied.GetProperty("municipality").ValueKind);
        Assert.Equal(JsonValueKind.Null, emptied.GetProperty("work_canton").ValueKind);
        Assert.Null((await factory.ReadProfileAsync(employee)).FrontierCommuneInZone);
    }

    /// <summary>The first save of an employee without payroll data creates the profile.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Profile_IsCreated_OnTheFirstSave()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollProfileCreate");
        var employee = await factory.SeedEmployeeAsync(world.Tenant, "Bruno", "Neri");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var saved = await owner.PutAsJsonAsync($"{Root}/employees/{employee}/frontier-profile", new { work_canton = "GR", swiss_permit_type = "B", employment_interrupted = true });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var stored = await factory.ReadProfileAsync(employee);
        Assert.Equal("GR", stored.WorkCanton);
        Assert.Equal("B", stored.SwissPermitType);
        Assert.True(stored.FrontierEmploymentInterrupted);
    }

    /// <summary>The profile body is validated and only writers may save it.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Profile_Save_IsValidated_AndProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollProfileInvalid");
        var employee = await factory.SeedEmployeeAsync(world.Tenant, "Carla", "Blu");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var url = $"{Root}/employees/{employee}/frontier-profile";

        using var invalid = await owner.PutAsJsonAsync(url, new
        {
            year = 1999,
            regime = "bogus",
            status_valid_from = "01/02/2020",
            employment_interrupted = (bool?)null,
            residence_municipality_istat = "12",
            returns_daily = "maybe",
            work_canton = "T1",
            swiss_permit_type = "01234567890",
        });
        using var missing = await owner.PutAsJsonAsync($"{Root}/employees/{Guid.NewGuid()}/frontier-profile", new { work_canton = "TI" });
        using var forbidden = await member.PutAsJsonAsync(url, new { work_canton = "TI" });
        using var unauthorized = await anonymous.PutAsJsonAsync(url, new { work_canton = "TI" });
        var errors = await invalid.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "year", "regime", "status_valid_from", "employment_interrupted", "residence_municipality_istat", "returns_daily", "work_canton", "swiss_permit_type" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The border municipalities are the shared list and the ones of the company, searched by name or ISTAT code.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Municipalities_AreListed_AndSearched()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollMunicipalitiesList");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var all = (await (await owner.GetAsync($"{Root}/frontier-workers/border-municipalities")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var byName = (await (await owner.GetAsync($"{Root}/frontier-workers/border-municipalities?search=COMO")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var byCode = (await (await owner.GetAsync($"{Root}/frontier-workers/border-municipalities?search=012133")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var tooLong = await owner.GetAsync($"{Root}/frontier-workers/border-municipalities?search={new string('s', 121)}");
        using var forbidden = await member.GetAsync($"{Root}/frontier-workers/border-municipalities");
        using var unauthorized = await anonymous.GetAsync($"{Root}/frontier-workers/border-municipalities");

        Assert.Contains("Como", all.Select(x => x.GetProperty("name").GetString()));
        Assert.Contains("Varese", all.Select(x => x.GetProperty("name").GetString()));
        var como = Assert.Single(byName, x => string.Equals(x.GetProperty("istat_code").GetString(), "013075", StringComparison.Ordinal));
        Assert.True(como.GetProperty("is_generic").GetBoolean());
        Assert.False(como.GetProperty("verified").GetBoolean());
        Assert.True(como.GetProperty("in_border_zone").GetBoolean());
        Assert.Equal(5d, como.GetProperty("distance_km").GetDouble());
        Assert.Equal("Varese", Assert.Single(byCode).GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("search"));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>A company adds a municipality, updates it by its code and may shadow a shared one; the shared rows are never changed.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Municipality_IsSaved_ByTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollMunicipalitySave");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{Root}/frontier-workers/border-municipalities";

        using var created = await owner.PostAsJsonAsync(url, new { istat_code = "012001", name = "Test Comune", province = "va", distance_km = 3.25m, in_border_zone = false });
        var row = (await created.ReadJsonAsync()).GetProperty("data");
        using var updated = await owner.PostAsJsonAsync(url, new { istat_code = "012001", name = "Test Comune Nuovo" });
        var again = (await updated.ReadJsonAsync()).GetProperty("data");
        using var shadow = await owner.PostAsJsonAsync(url, new { istat_code = "013075", name = "Como custom" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("012001", row.GetProperty("istat_code").GetString());
        Assert.Equal("va", row.GetProperty("province").GetString());
        Assert.Equal(3.3d, row.GetProperty("distance_km").GetDouble());
        Assert.False(row.GetProperty("in_border_zone").GetBoolean());
        Assert.False(row.GetProperty("is_generic").GetBoolean());
        Assert.False(row.GetProperty("verified").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, updated.StatusCode);
        Assert.Equal(row.GetProperty("id").GetString(), again.GetProperty("id").GetString());
        Assert.Equal("Test Comune Nuovo", again.GetProperty("name").GetString());
        Assert.True(again.GetProperty("in_border_zone").GetBoolean());
        Assert.Equal(JsonValueKind.Null, again.GetProperty("province").ValueKind);
        Assert.Single(await factory.ReadMunicipalitiesAsync("012001"));
        Assert.Equal(HttpStatusCode.Created, shadow.StatusCode);
        var como = await factory.ReadMunicipalitiesAsync("013075");
        Assert.Equal(2, como.Count);
        Assert.Contains(como, m => m.TenantId is null && string.Equals(m.Name, "Como", StringComparison.Ordinal));
        Assert.Contains(como, m => m.TenantId == world.Tenant && string.Equals(m.Name, "Como custom", StringComparison.Ordinal) && string.Equals(m.Source, "company", StringComparison.Ordinal));

        var listed = (await (await owner.GetAsync($"{url}?search=como")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(2, listed.Count(x => string.Equals(x.GetProperty("istat_code").GetString(), "013075", StringComparison.Ordinal)));
    }

    /// <summary>The municipality body is validated and only writers may save it.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Municipality_Save_IsValidated_AndProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollMunicipalityInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var url = $"{Root}/frontier-workers/border-municipalities";

        using var empty = await owner.PostAsJsonAsync(url, new { });
        using var invalid = await owner.PostAsJsonAsync(url, new { istat_code = "12", name = new string('n', 121), province = "ABC", distance_km = 1000, in_border_zone = (bool?)null });
        using var forbidden = await member.PostAsJsonAsync(url, new { istat_code = "012001", name = "Comune" });
        using var unauthorized = await anonymous.PostAsJsonAsync(url, new { istat_code = "012001", name = "Comune" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = await empty.ReadJsonAsync();
        Assert.True(required.HasError("istat_code"));
        Assert.True(required.HasError("name"));
        var errors = await invalid.ReadJsonAsync();
        foreach (var field in new[] { "istat_code", "name", "province", "distance_km", "in_border_zone" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The simulation calculates the credit from the figures given and saves nothing.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Simulation_CalculatesTheCredit()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollSimulation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{Root}/frontier-workers/tax-simulations/art165";

        using var response = await owner.PostAsJsonAsync(url, new { year = 2026, gross_income_chf = 50000, social_contributions_chf = 3000, swiss_tax_paid_chf = 4000, exchange_rate = 1.05m });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var withOther = await owner.PostAsJsonAsync(url, new { year = 2026, gross_income_chf = "50000", social_contributions_chf = 3000, swiss_tax_paid_chf = 4000, exchange_rate = 1.05m, other_income_eur = 1000 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("employee_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("frozen").ValueKind);
        Assert.Equal("request", data.GetProperty("exchange_rate_source").GetString());
        Assert.Equal("new", data.GetProperty("regime").GetString());
        Assert.True(data.GetProperty("applicable").GetBoolean());
        Assert.Equal("1.050000", data.GetProperty("exchange_rate").GetString());
        Assert.Equal("52500.00", data.GetProperty("income").GetProperty("gross_eur").GetString());
        Assert.Equal("10000.00", data.GetProperty("franchigia_eur").GetString());
        Assert.Equal("39350.00", data.GetProperty("taxable_base_eur").GetString());
        Assert.Equal("5000.00", data.GetProperty("swiss_tax").GetProperty("theoretical_100_chf").GetString());
        Assert.Equal("80", data.GetProperty("swiss_tax").GetProperty("share_percent").GetString());
        Assert.Equal("4200.00", data.GetProperty("swiss_tax").GetProperty("paid_eur").GetString());
        Assert.Equal("10412.50", data.GetProperty("irpef").GetProperty("gross_due_eur").GetString());
        var brackets = data.GetProperty("irpef").GetProperty("brackets").EnumerateArray().ToArray();
        Assert.Equal(3, brackets.Length);
        Assert.Equal("6440.00", brackets[0].GetProperty("amount_eur").GetString());
        Assert.Equal("3972.50", brackets[1].GetProperty("amount_eur").GetString());
        Assert.Equal(JsonValueKind.Null, brackets[2].GetProperty("to").ValueKind);
        Assert.Equal("43", brackets[2].GetProperty("rate_percent").GetString());
        Assert.Equal("4200.00", data.GetProperty("credit_art165_eur").GetString());
        Assert.Equal("6212.50", data.GetProperty("residual_irpef_eur").GetString());
        Assert.Equal("0.00", data.GetProperty("excess_credit_eur").GetString());
        Assert.Equal(0, data.GetProperty("warnings").GetArrayLength());
        Assert.Equal("10762.50", (await withOther.ReadJsonAsync()).GetProperty("data").GetProperty("irpef").GetProperty("gross_due_eur").GetString());
    }

    /// <summary>The simulation body is validated and only readers of the payroll may simulate.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Simulation_IsValidated_AndProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollSimulationInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var url = $"{Root}/frontier-workers/tax-simulations/art165";

        using var empty = await owner.PostAsJsonAsync(url, new { });
        using var invalid = await owner.PostAsJsonAsync(url, new { year = 2023, gross_income_chf = -1, social_contributions_chf = 1.234, swiss_tax_paid_chf = "x", exchange_rate = 0, other_income_eur = 1.234 });
        using var forbidden = await member.PostAsJsonAsync(url, new { year = 2026, gross_income_chf = 1, social_contributions_chf = 1, swiss_tax_paid_chf = 1, exchange_rate = 1 });
        using var unauthorized = await anonymous.PostAsJsonAsync(url, new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = await empty.ReadJsonAsync();
        foreach (var field in new[] { "year", "gross_income_chf", "social_contributions_chf", "swiss_tax_paid_chf", "exchange_rate" })
        {
            Assert.True(required.HasError(field), field);
        }

        var errors = await invalid.ReadJsonAsync();
        foreach (var field in new[] { "year", "gross_income_chf", "social_contributions_chf", "swiss_tax_paid_chf", "exchange_rate", "other_income_eur" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
