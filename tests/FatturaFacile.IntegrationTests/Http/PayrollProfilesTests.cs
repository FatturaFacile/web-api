// <copyright file="PayrollProfilesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The employee profiles, the family allowance rates and the construction parameters of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollProfilesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>A profile is saved field by field, listed and read back with the IBAN warnings.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Profile_IsSaved_Listed_AndRead()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollProfiles");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var cleo = await factory.SeedEmployeeAsync(world.Tenant, "Cleo", "Neri");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var missing = await owner.GetAsync($"{Root}/employee-profiles/{anna}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var saved = await owner.PutAsJsonAsync($"{Root}/employee-profiles/{anna}", new
        {
            social_security_number = "756.1234.5678.97",
            iban = "CH9300762011623852957",
            qr_iban = "CH4431999123000889012",
            street = "Via Roma",
            house_number = "5",
            postal_code = "6900",
            city = "Lugano",
            gender = "F",
            residence_permit = "B",
            residence_country = "CH",
            residence_canton = "TI",
            work_canton = "TI",
            civil_status = "single",
            church_tax = true,
            pay_type = "hourly",
            salary_installments_per_year = 13,
            hourly_wage = 31.5,
            weekly_hours = 42.5,
            holiday_weeks = 5,
            is_fixed_term_contract = true,
            is_withholding_tax_subject = true,
            withholding_tax_code = "A0N",
            withholding_tax_rate_percent = 7.25,
            non_occupational_accident_rate_percent = 1.5,
            occupational_accident_rate_percent = 0.5,
            daily_sickness_rate_percent = 0.7,
            family_allowance_fund_rate_percent = 1.1,
            pension_fund_employee_rate_percent = 5,
            regional_surcharge_rate_percent = 0.3,
            municipal_surcharge_rate_percent = 0.2,
            collective_agreement_code = "LMV",
            contract_level = "L3",
            inps_qualification = "Q1",
            region_code = "03",
            municipality_code = "A001",
            birth_place = "Milano",
            italian_tax_code = "VRDNNA85A41F205Z",
            frontier_regime = "old",
            frontier_status_valid_from = "2020-01-01",
            frontier_commune_in_zone = true,
            frontier_returns_daily = false,
            frontier_apply_80_percent_basis = true,
            waive_retiree_allowance = true,
            extrapolate_qst_to_full_time = true,
            other_employment_fte_percent = 20,
            qst_rate_determining_percent = 80,
            swiss_permit_type = "G",
            swiss_permit_number = "G-1",
            swiss_permit_valid_until = "2030-01-01",
            spouse_work_status = "employed",
            religion_code = "rc",
            single_parent_concubinage = true,
            ccl_zone = "Z1",
        });
        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(anna.ToString(), data.GetProperty("employee_id").GetString());
        Assert.Equal("CH9300762011623852957", data.GetProperty("iban").GetString());
        Assert.Equal(0, data.GetProperty("iban_warnings").GetArrayLength());
        Assert.Equal("hourly", data.GetProperty("pay_type").GetString());
        Assert.Equal("31.50", data.GetProperty("hourly_wage").GetString());
        Assert.Equal("42.50", data.GetProperty("weekly_hours").GetString());
        Assert.Equal("7.25", data.GetProperty("withholding_tax_rate_percent").GetString());
        Assert.Equal(13, data.GetProperty("salary_installments_per_year").GetInt32());
        Assert.True(data.GetProperty("church_tax").GetBoolean());
        Assert.False(data.GetProperty("frontier_returns_daily").GetBoolean());
        Assert.Equal("2020-01-01", data.GetProperty("frontier_status_valid_from").GetString());
        Assert.False(data.GetProperty("is_generic").GetBoolean());

        var stored = await factory.ReadProfileAsync(anna);
        Assert.Equal("Milano", stored.BirthPlace);
        Assert.Equal("G-1", stored.SwissPermitNumber);
        Assert.True(stored.SingleParentConcubinage);
        Assert.Equal(20m, stored.OtherEmploymentFtePercent);

        using var partial = await owner.PutAsJsonAsync($"{Root}/employee-profiles/{anna}", new { street = (string?)null, iban = "CH0000000000000000000", church_tax = false });
        var partialData = (await partial.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, partial.StatusCode);
        Assert.Equal(JsonValueKind.Null, partialData.GetProperty("street").ValueKind);
        Assert.Equal("Lugano", partialData.GetProperty("city").GetString());
        Assert.False(partialData.GetProperty("church_tax").GetBoolean());
        Assert.Equal("iban_checksum_invalid", partialData.GetProperty("iban_warnings")[0].GetString());

        using var created = await owner.PutAsJsonAsync($"{Root}/employee-profiles/{ben}", new { });
        var createdData = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal("monthly", createdData.GetProperty("pay_type").GetString());
        Assert.Equal("CH", createdData.GetProperty("residence_country").GetString());
        Assert.Equal(12, createdData.GetProperty("salary_installments_per_year").GetInt32());
        Assert.Equal("40.00", createdData.GetProperty("weekly_hours").GetString());
        Assert.Equal(JsonValueKind.Null, createdData.GetProperty("hourly_wage").ValueKind);

        using var show = await owner.GetAsync($"{Root}/employee-profiles/{anna}");
        using var all = await owner.GetAsync($"{Root}/employee-profiles");
        using var narrowed = await owner.GetAsync($"{Root}/employee-profiles?employee_id={ben}");
        using var unknown = await owner.GetAsync($"{Root}/employee-profiles/{Guid.NewGuid()}");
        using var unknownSave = await owner.PutAsJsonAsync($"{Root}/employee-profiles/{Guid.NewGuid()}", new { });
        using var noProfile = await owner.GetAsync($"{Root}/employee-profiles/{cleo}");
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal("Lugano", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("city").GetString());
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await narrowed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownSave.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noProfile.StatusCode);

        using var forbiddenList = await member.GetAsync($"{Root}/employee-profiles");
        using var forbiddenSave = await member.PutAsJsonAsync($"{Root}/employee-profiles/{anna}", new { });
        using var unauthorized = await anonymous.GetAsync($"{Root}/employee-profiles");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenSave.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>A profile with values that break the rules is refused with every error.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Profile_IsRefused_WhenTheValuesAreInvalid()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollProfileRules");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var wrong = await owner.PutAsJsonAsync($"{Root}/employee-profiles/{anna}", new
        {
            social_security_number = "123",
            iban = new string('9', 35),
            qr_iban = "CH9300762011623852957",
            street = new string('s', 256),
            gender = "X",
            residence_permit = "Z",
            residence_country = "CHE",
            residence_canton = "XX",
            work_canton = "XX",
            pay_type = "daily",
            salary_installments_per_year = 15,
            hourly_wage = -1,
            weekly_hours = 81,
            holiday_weeks = 13,
            is_withholding_tax_subject = true,
            withholding_tax_rate_percent = 101,
            non_occupational_accident_rate_percent = -1,
            italian_tax_code = "abc",
            frontier_regime = "other",
            swiss_permit_type = "Z",
            other_employment_fte_percent = 101,
            region_code = new string('r', 11),
        });
        var errors = await wrong.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        foreach (var field in new[]
        {
            "social_security_number", "iban", "qr_iban", "street", "gender", "residence_permit", "residence_country", "residence_canton", "work_canton",
            "pay_type", "salary_installments_per_year", "hourly_wage", "weekly_hours", "holiday_weeks", "withholding_tax_code", "withholding_tax_rate_percent",
            "non_occupational_accident_rate_percent", "italian_tax_code", "frontier_regime", "swiss_permit_type", "other_employment_fte_percent", "region_code",
        })
        {
            Assert.True(errors.HasError(field), field);
        }

        using var typed = await owner.PutAsJsonAsync($"{Root}/employee-profiles/{anna}", new { church_tax = "maybe", hourly_wage = "x", holiday_weeks = "y", is_withholding_tax_subject = true, withholding_tax_code = "bad" });
        using var nulls = await owner.PutAsJsonAsync($"{Root}/employee-profiles/{anna}", new { church_tax = (bool?)null, pay_type = (string?)null, hourly_wage = (decimal?)null, residence_country = (string?)null });
        var typedErrors = await typed.ReadJsonAsync();
        var nullErrors = await nulls.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True(typedErrors.HasError("church_tax"));
        Assert.True(typedErrors.HasError("hourly_wage"));
        Assert.True(typedErrors.HasError("holiday_weeks"));
        Assert.True(typedErrors.HasError("withholding_tax_code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        Assert.True(nullErrors.HasError("church_tax"));
        Assert.True(nullErrors.HasError("pay_type"));
        Assert.True(nullErrors.HasError("hourly_wage"));
        Assert.True(nullErrors.HasError("residence_country"));
    }

    /// <summary>The family allowance rates of the company are created, changed and deleted; the shared rows are read only.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task FamilyAllowanceRates_AreManaged_AndSharedRowsAreReadOnly()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollRates");
        await factory.SeedRateAsync(tenantId: null, "TI", "2020-01-01", 230m, 290m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var created = await owner.PostAsJsonAsync($"{Root}/family-allowance-rates", new { canton = "TI", valid_from = "2026-01-01", child_allowance = 250, education_allowance = 300.5 });
        var createdData = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal("TI", createdData.GetProperty("canton").GetString());
        Assert.Equal("2026-01-01", createdData.GetProperty("valid_from").GetString());
        Assert.Equal("250.00", createdData.GetProperty("child_allowance").GetString());
        Assert.Equal("300.50", createdData.GetProperty("education_allowance").GetString());
        Assert.False(createdData.GetProperty("is_generic").GetBoolean());
        var id = createdData.GetProperty("id").GetString();

        using var list = await owner.GetAsync($"{Root}/family-allowance-rates?per_page=200");
        var rows = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray()
            .Where(r => string.Equals(r.GetProperty("canton").GetString(), "TI", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(3, rows.Length);
        Assert.Equal("2026-01-01", rows[0].GetProperty("valid_from").GetString());
        var shared = rows[2].GetProperty("id").GetString();
        Assert.True(rows[2].GetProperty("is_generic").GetBoolean());

        using var updated = await owner.PutAsJsonAsync($"{Root}/family-allowance-rates/{id}", new { canton = "ZH", valid_from = "2026-02-01", child_allowance = 260, education_allowance = 310 });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("ZH", (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("canton").GetString());

        using var sharedUpdate = await owner.PutAsJsonAsync($"{Root}/family-allowance-rates/{shared}", new { canton = "TI", valid_from = "2020-01-01", child_allowance = 250, education_allowance = 300 });
        using var sharedDelete = await owner.DeleteAsync($"{Root}/family-allowance-rates/{shared}");
        using var unknownUpdate = await owner.PutAsJsonAsync($"{Root}/family-allowance-rates/{Guid.NewGuid()}", new { canton = "TI", valid_from = "2020-01-01", child_allowance = 250, education_allowance = 300 });
        using var unknownDelete = await owner.DeleteAsync($"{Root}/family-allowance-rates/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.Forbidden, sharedUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, sharedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownDelete.StatusCode);

        using var empty = await owner.PostAsJsonAsync($"{Root}/family-allowance-rates", new { });
        using var low = await owner.PostAsJsonAsync($"{Root}/family-allowance-rates", new { canton = "XX", valid_from = "01/01/2026", child_allowance = 100, education_allowance = 100 });
        var emptyErrors = await empty.ReadJsonAsync();
        var lowErrors = await low.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyErrors.HasError("canton"));
        Assert.True(emptyErrors.HasError("valid_from"));
        Assert.True(emptyErrors.HasError("child_allowance"));
        Assert.True(emptyErrors.HasError("education_allowance"));
        Assert.True(lowErrors.HasError("canton"));
        Assert.True(lowErrors.HasError("valid_from"));
        Assert.True(lowErrors.HasError("child_allowance"));
        Assert.True(lowErrors.HasError("education_allowance"));

        using var deleted = await owner.DeleteAsync($"{Root}/family-allowance-rates/{id}");
        using var after = await owner.GetAsync($"{Root}/family-allowance-rates?per_page=200");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(27, (await after.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var forbiddenList = await member.GetAsync($"{Root}/family-allowance-rates");
        using var forbiddenCreate = await member.PostAsJsonAsync($"{Root}/family-allowance-rates", new { });
        using var forbiddenDelete = await member.DeleteAsync($"{Root}/family-allowance-rates/{id}");
        using var unauthorized = await anonymous.GetAsync($"{Root}/family-allowance-rates");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The construction parameters are saved by agreement and date, replaced on a second save, and drive the hours balance.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task ConstructionParameters_AreSaved_AndReplaced()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollConstructionParameters");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var body = new
        {
            agreement_code = "LMV",
            valid_from = "2026-01-01",
            annual_hours = 1800,
            accounting_year_start_month = 10,
            // Dictionaries, so the keys travel as written: the serializer camel-cases the names of anonymous objects
            minimum_wages = new Dictionary<string, object> { ["A"] = new Dictionary<string, object> { ["Qualified"] = new { monthly = 5000, hourly = 28.5 } } },
            source = "CCL 2026 table",
        };

        using var first = await owner.PostAsJsonAsync($"{Root}/construction/parameters", body);
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        using var second = await owner.PostAsJsonAsync($"{Root}/construction/parameters", new
        {
            agreement_code = "LMV",
            valid_from = "2026-01-01",
            annual_hours = 1900.5,
            accounting_year_start_month = 4,
            minimum_wages = new { },
            source = "CCL 2026 corrected",
        });
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("LMV", firstData.GetProperty("agreement_code").GetString());
        Assert.Equal("1800.00", firstData.GetProperty("annual_hours").GetString());
        Assert.Equal(10, firstData.GetProperty("accounting_year_start_month").GetInt32());
        Assert.Equal(5000m, firstData.GetProperty("minimum_wages").GetProperty("A").GetProperty("Qualified").GetProperty("monthly").GetDecimal());
        Assert.Equal(28.5m, firstData.GetProperty("minimum_wages").GetProperty("A").GetProperty("Qualified").GetProperty("hourly").GetDecimal());
        Assert.False(firstData.GetProperty("is_generic").GetBoolean());
        Assert.Equal(firstData.GetProperty("id").GetString(), secondData.GetProperty("id").GetString());
        Assert.Equal("1900.50", secondData.GetProperty("annual_hours").GetString());
        Assert.Empty(secondData.GetProperty("minimum_wages").EnumerateObject());

        using var hours = await owner.GetAsync($"{Root}/construction/hours?agreement_code=LMV&accounting_year=2026");
        var hoursData = (await hours.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("1900.50", hoursData.GetProperty("annual_hours").GetString());
        Assert.Equal(4, hoursData.GetProperty("accounting_year_start_month").GetInt32());

        using var empty = await owner.PostAsJsonAsync($"{Root}/construction/parameters", new { });
        using var wrong = await owner.PostAsJsonAsync($"{Root}/construction/parameters", new
        {
            agreement_code = new string('c', 31),
            valid_from = "x",
            annual_hours = 3001,
            accounting_year_start_month = 13,
            minimum_wages = new Dictionary<string, object> { ["A"] = new Dictionary<string, object> { ["Qualified"] = new { monthly = -1 } }, ["B"] = 5 },
            source = "abc",
        });
        using var longSource = await owner.PostAsJsonAsync($"{Root}/construction/parameters", new { agreement_code = "LMV", valid_from = "2026-01-01", annual_hours = 0, accounting_year_start_month = 0, minimum_wages = "x", source = new string('s', 2001) });
        var emptyErrors = await empty.ReadJsonAsync();
        var wrongErrors = await wrong.ReadJsonAsync();
        var longErrors = await longSource.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var field in new[] { "agreement_code", "valid_from", "annual_hours", "accounting_year_start_month", "minimum_wages", "source" })
        {
            Assert.True(emptyErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.True(wrongErrors.HasError("agreement_code"));
        Assert.True(wrongErrors.HasError("valid_from"));
        Assert.True(wrongErrors.HasError("annual_hours"));
        Assert.True(wrongErrors.HasError("accounting_year_start_month"));
        Assert.True(wrongErrors.HasError("minimum_wages.A.Qualified.monthly"));
        Assert.True(wrongErrors.HasError("minimum_wages.A.Qualified.hourly"));
        Assert.True(wrongErrors.HasError("source"));
        Assert.True(longErrors.HasError("annual_hours"));
        Assert.True(longErrors.HasError("accounting_year_start_month"));
        Assert.True(longErrors.HasError("minimum_wages"));
        Assert.True(longErrors.HasError("source"));

        using var forbidden = await member.PostAsJsonAsync($"{Root}/construction/parameters", body);
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Root}/construction/parameters", body);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
