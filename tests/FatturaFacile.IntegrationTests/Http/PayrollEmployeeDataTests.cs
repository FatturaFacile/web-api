// <copyright file="PayrollEmployeeDataTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The absences, the children of the employees and the annual legal parameters of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollEmployeeDataTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>An absence is recorded, changed, listed by period and deleted.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Absences_AreRecorded_Changed_Listed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollAbsences");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var created = await owner.PostAsJsonAsync($"{Root}/absences", new { employee_id = anna, absence_type = "sickness", start_date = "2026-03-02", end_date = "2026-03-06", note = "Flu" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetString();
        using var changed = await owner.PutAsJsonAsync($"{Root}/absences/{id}", new { employee_id = anna, absence_type = "accident", start_date = "2026-03-02", end_date = "2026-03-10", percent = 50 });
        var changedData = (await changed.ReadJsonAsync()).GetProperty("data");
        using var cleared = await owner.PutAsJsonAsync($"{Root}/absences/{id}", new { employee_id = anna, absence_type = "accident", start_date = "2026-03-02", end_date = "2026-03-10", note = (string?)null });
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(anna.ToString(), data.GetProperty("employee_id").GetString());
        Assert.Equal("sickness", data.GetProperty("absence_type").GetString());
        Assert.Equal("2026-03-02", data.GetProperty("start_date").GetString());
        Assert.Equal("100.00", data.GetProperty("percent").GetString());
        Assert.Equal("Flu", data.GetProperty("note").GetString());
        Assert.False(data.GetProperty("is_generic").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("accident", changedData.GetProperty("absence_type").GetString());
        Assert.Equal("50.00", changedData.GetProperty("percent").GetString());
        Assert.Equal("Flu", changedData.GetProperty("note").GetString());
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("note").ValueKind);
        Assert.Equal("50.00", clearedData.GetProperty("percent").GetString());

        using var inMarch = await owner.GetAsync($"{Root}/absences?employee_id={anna}&year=2026&month=3");
        using var inApril = await owner.GetAsync($"{Root}/absences?employee_id={anna}&year=2026&month=4");
        using var inYear = await owner.GetAsync($"{Root}/absences?year=2026");
        using var otherYear = await owner.GetAsync($"{Root}/absences?year=2025");
        using var otherEmployee = await owner.GetAsync($"{Root}/absences?employee_id={Guid.NewGuid()}");
        using var all = await owner.GetAsync($"{Root}/absences?per_page=1");
        Assert.Equal(1, (await inMarch.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await inApril.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await inYear.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await otherYear.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await otherEmployee.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);

        using var empty = await owner.PostAsJsonAsync($"{Root}/absences", new { });
        var errors = await empty.ReadJsonAsync();
        using var invalid = await owner.PostAsJsonAsync($"{Root}/absences", new { employee_id = anna, absence_type = "holiday", start_date = "2026-03-06", end_date = "2026-03-02", percent = 101, note = new string('n', 256) });
        var invalidErrors = await invalid.ReadJsonAsync();
        using var lowPercent = await owner.PostAsJsonAsync($"{Root}/absences", new { employee_id = anna, absence_type = "sickness", start_date = "2026-03-02", end_date = "2026-03-02", percent = 0 });
        using var nullPercent = await owner.PostAsJsonAsync($"{Root}/absences", new { employee_id = anna, absence_type = "sickness", start_date = "2026-03-02", end_date = "2026-03-02", percent = (decimal?)null });
        using var badTypes = await owner.PostAsJsonAsync($"{Root}/absences", new { employee_id = "x", absence_type = 5, start_date = "03/02/2026", end_date = "x", percent = "x" });
        using var unknownEmployee = await owner.PostAsJsonAsync($"{Root}/absences", new { employee_id = Guid.NewGuid(), absence_type = "sickness", start_date = "2026-03-02", end_date = "2026-03-02" });
        var unknownErrors = await unknownEmployee.ReadJsonAsync();
        using var unknownAbsence = await owner.PutAsJsonAsync($"{Root}/absences/{Guid.NewGuid()}", new { employee_id = anna, absence_type = "sickness", start_date = "2026-03-02", end_date = "2026-03-02" });
        using var badFilters = await owner.GetAsync($"{Root}/absences?employee_id=x");
        using var badYear = await owner.GetAsync($"{Root}/absences?year=1999");
        using var badMonth = await owner.GetAsync($"{Root}/absences?year=2026&month=13");
        using var forbiddenWrite = await member.PostAsJsonAsync($"{Root}/absences", new { employee_id = anna, absence_type = "sickness", start_date = "2026-03-02", end_date = "2026-03-02" });
        using var forbiddenRead = await member.GetAsync($"{Root}/absences");
        using var unauthorized = await anonymous.GetAsync($"{Root}/absences");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(errors.HasError("employee_id"));
        Assert.True(errors.HasError("absence_type"));
        Assert.True(errors.HasError("start_date"));
        Assert.True(errors.HasError("end_date"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidErrors.HasError("absence_type"));
        Assert.True(invalidErrors.HasError("end_date"));
        Assert.True(invalidErrors.HasError("percent"));
        Assert.True(invalidErrors.HasError("note"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lowPercent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullPercent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownEmployee.StatusCode);
        Assert.True(unknownErrors.HasError("employee_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknownAbsence.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilters.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        using var forbiddenDelete = await member.DeleteAsync($"{Root}/absences/{id}");
        using var deleted = await owner.DeleteAsync($"{Root}/absences/{id}");
        using var again = await owner.DeleteAsync($"{Root}/absences/{id}");
        using var afterDelete = await owner.GetAsync($"{Root}/absences?employee_id={anna}");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, (await afterDelete.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>The child of an employee is recorded, changed, listed and deleted.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Children_AreRecorded_Changed_Listed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollChildren");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var created = await owner.PostAsJsonAsync($"{Root}/children", new { employee_id = anna, first_name = "Luca", last_name = "Verdi", date_of_birth = "2015-05-05", in_education = true, education_end_date = "2030-07-01" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetString();
        using var second = await owner.PostAsJsonAsync($"{Root}/children", new { employee_id = ben, first_name = "Mia", date_of_birth = "2018-01-01" });
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");
        using var changed = await owner.PutAsJsonAsync($"{Root}/children/{id}", new { employee_id = anna, first_name = "Luca", date_of_birth = "2015-05-06", allowance_eligible = false });
        var changedData = (await changed.ReadJsonAsync()).GetProperty("data");
        using var cleared = await owner.PutAsJsonAsync($"{Root}/children/{id}", new { employee_id = anna, first_name = "Luca", date_of_birth = "2015-05-06", in_education = false, last_name = (string?)null, education_end_date = (string?)null });
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");
        using var ofAnna = await owner.GetAsync($"{Root}/children?employee_id={anna}");
        using var everyone = await owner.GetAsync($"{Root}/children");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Luca", data.GetProperty("first_name").GetString());
        Assert.Equal("2015-05-05", data.GetProperty("date_of_birth").GetString());
        Assert.True(data.GetProperty("in_education").GetBoolean());
        Assert.Equal("2030-07-01", data.GetProperty("education_end_date").GetString());
        Assert.True(data.GetProperty("allowance_eligible").GetBoolean());
        Assert.False(data.GetProperty("is_generic").GetBoolean());
        Assert.False(secondData.GetProperty("in_education").GetBoolean());
        Assert.Equal(JsonValueKind.Null, secondData.GetProperty("last_name").ValueKind);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("2015-05-06", changedData.GetProperty("date_of_birth").GetString());
        Assert.False(changedData.GetProperty("allowance_eligible").GetBoolean());
        Assert.True(changedData.GetProperty("in_education").GetBoolean());
        Assert.Equal("Verdi", changedData.GetProperty("last_name").GetString());
        Assert.False(clearedData.GetProperty("in_education").GetBoolean());
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("last_name").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("education_end_date").ValueKind);
        Assert.Equal(1, (await ofAnna.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await everyone.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var empty = await owner.PostAsJsonAsync($"{Root}/children", new { });
        var errors = await empty.ReadJsonAsync();
        using var invalid = await owner.PostAsJsonAsync($"{Root}/children", new { employee_id = anna, first_name = new string('f', 101), last_name = new string('l', 101), date_of_birth = "2999-01-01", in_education = (bool?)null, allowance_eligible = (bool?)null });
        var invalidErrors = await invalid.ReadJsonAsync();
        using var blank = await owner.PostAsJsonAsync($"{Root}/children", new { employee_id = anna, first_name = string.Empty, date_of_birth = "2015-05-05" });
        using var badTypes = await owner.PostAsJsonAsync($"{Root}/children", new { employee_id = anna, first_name = "Luca", date_of_birth = "x", in_education = "x" });
        using var unknownEmployee = await owner.PostAsJsonAsync($"{Root}/children", new { employee_id = Guid.NewGuid(), first_name = "Luca", date_of_birth = "2015-05-05" });
        var unknownErrors = await unknownEmployee.ReadJsonAsync();
        using var unknownChild = await owner.PutAsJsonAsync($"{Root}/children/{Guid.NewGuid()}", new { employee_id = anna, first_name = "Luca", date_of_birth = "2015-05-05" });
        using var badFilter = await owner.GetAsync($"{Root}/children?employee_id=x");
        using var forbiddenWrite = await member.PostAsJsonAsync($"{Root}/children", new { employee_id = anna, first_name = "Luca", date_of_birth = "2015-05-05" });
        using var forbiddenRead = await member.GetAsync($"{Root}/children");
        using var unauthorized = await anonymous.GetAsync($"{Root}/children");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(errors.HasError("employee_id"));
        Assert.True(errors.HasError("first_name"));
        Assert.True(errors.HasError("date_of_birth"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidErrors.HasError("first_name"));
        Assert.True(invalidErrors.HasError("last_name"));
        Assert.True(invalidErrors.HasError("date_of_birth"));
        Assert.True(invalidErrors.HasError("in_education"));
        Assert.True(invalidErrors.HasError("allowance_eligible"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownEmployee.StatusCode);
        Assert.True(unknownErrors.HasError("employee_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknownChild.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        using var forbiddenDelete = await member.DeleteAsync($"{Root}/children/{id}");
        using var deleted = await owner.DeleteAsync($"{Root}/children/{id}");
        using var again = await owner.DeleteAsync($"{Root}/children/{id}");
        using var afterDelete = await owner.GetAsync($"{Root}/children?employee_id={anna}");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, (await afterDelete.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>The annual parameters of a company are saved per country and year and never shown to another company.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task AnnualParameters_AreSaved_PerCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollAnnualParameters");
        var other = await factory.SeedPurchasesWorldAsync("PayrollAnnualParametersOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var saved = await owner.PutAsJsonAsync($"{Root}/annual-parameters/ch/2026", new { parameters = new { avs_rate = 5.3, alv_ceiling = 148200 }, legal_reference = "Ordinance" });
        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        using var again = await owner.PutAsJsonAsync($"{Root}/annual-parameters/CH/2026", new { parameters = new { avs_rate = 5.4 } });
        var againData = (await again.ReadJsonAsync()).GetProperty("data");
        using var italy = await owner.PutAsJsonAsync($"{Root}/annual-parameters/IT/2025", new { parameters = new { irpef_first = 23 }, legal_reference = (string?)null });
        using var listed = await owner.GetAsync($"{Root}/annual-parameters");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Where(r => !r.GetProperty("is_generic").GetBoolean()).ToArray();
        using var otherList = await otherOwner.GetAsync($"{Root}/annual-parameters");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("CH", data.GetProperty("country").GetString());
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal(5.3m, data.GetProperty("parameters").GetProperty("avs_rate").GetDecimal());
        Assert.Equal("Ordinance", data.GetProperty("legal_reference").GetString());
        Assert.False(data.GetProperty("is_generic").GetBoolean());
        Assert.Equal(5.4m, againData.GetProperty("parameters").GetProperty("avs_rate").GetDecimal());
        Assert.False(againData.GetProperty("parameters").TryGetProperty("alv_ceiling", out _));
        Assert.Equal("Ordinance", againData.GetProperty("legal_reference").GetString());
        Assert.Equal(HttpStatusCode.OK, italy.StatusCode);
        Assert.Equal(2, rows.Length);
        Assert.Equal(2026, rows[0].GetProperty("year").GetInt32());
        Assert.Equal("IT", rows[1].GetProperty("country").GetString());
        Assert.All((await otherList.ReadJsonAsync()).GetProperty("data").EnumerateArray(), r => Assert.True(r.GetProperty("is_generic").GetBoolean()));

        using var empty = await owner.PutAsJsonAsync($"{Root}/annual-parameters/CH/2026", new { parameters = new { } });
        using var missing = await owner.PutAsJsonAsync($"{Root}/annual-parameters/CH/2026", new { });
        using var notNumbers = await owner.PutAsJsonAsync($"{Root}/annual-parameters/CH/2026", new { parameters = new { avs_rate = "x" } });
        using var blankName = await owner.PutAsJsonAsync($"{Root}/annual-parameters/CH/2026", new Dictionary<string, object> { ["parameters"] = new Dictionary<string, decimal> { [" "] = 1m } });
        using var longReference = await owner.PutAsJsonAsync($"{Root}/annual-parameters/CH/2026", new { parameters = new { avs_rate = 1 }, legal_reference = new string('r', 256) });
        using var badCountry = await owner.PutAsJsonAsync($"{Root}/annual-parameters/CHE/2026", new { parameters = new { avs_rate = 1 } });
        using var digits = await owner.PutAsJsonAsync($"{Root}/annual-parameters/1A/2026", new { parameters = new { avs_rate = 1 } });
        using var badYear = await owner.PutAsJsonAsync($"{Root}/annual-parameters/CH/1999", new { parameters = new { avs_rate = 1 } });
        using var forbiddenWrite = await member.PutAsJsonAsync($"{Root}/annual-parameters/CH/2026", new { parameters = new { avs_rate = 1 } });
        using var forbiddenRead = await member.GetAsync($"{Root}/annual-parameters");
        using var unauthorized = await anonymous.GetAsync($"{Root}/annual-parameters");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notNumbers.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blankName.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longReference.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCountry.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, digits.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
