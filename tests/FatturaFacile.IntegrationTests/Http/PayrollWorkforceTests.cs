// <copyright file="PayrollWorkforceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The variable inputs, the legal parameters, the frontier overview and nights, the hiring simulations and the payslips of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollWorkforceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>An input is recorded, merged by employee, wage type and month, changed, listed and deleted.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Inputs_AreRecorded_Changed_Listed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollInputs");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var created = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = anna, wage_type_code = "1100", year = 2026, month = 3, quantity = 2, rate = 10, note = "Overtime" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetString();
        using var merged = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = anna, wage_type_code = "1100", year = 2026, month = 3, quantity = 3, rate = 10 });
        var mergedData = (await merged.ReadJsonAsync()).GetProperty("data");
        using var current = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = anna, wage_type_code = "1200", amount = 50 });
        var currentData = (await current.ReadJsonAsync()).GetProperty("data");
        var currentId = currentData.GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(anna.ToString(), data.GetProperty("employee_id").GetString());
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal(3, data.GetProperty("month").GetInt32());
        Assert.Equal("2.0000", data.GetProperty("quantity").GetString());
        Assert.Equal("10.0000", data.GetProperty("rate").GetString());
        Assert.Equal("20.00", data.GetProperty("amount").GetString());
        Assert.Equal("Overtime", data.GetProperty("note").GetString());
        Assert.False(data.GetProperty("is_generic").GetBoolean());
        Assert.Equal(id, mergedData.GetProperty("id").GetString());
        Assert.Equal("30.00", mergedData.GetProperty("amount").GetString());
        Assert.Equal("Overtime", mergedData.GetProperty("note").GetString());
        Assert.Equal(DateTime.UtcNow.Year, currentData.GetProperty("year").GetInt32());
        Assert.Equal("50.00", currentData.GetProperty("amount").GetString());

        using var amount = await owner.PutAsJsonAsync($"{Root}/inputs/{id}", new { employee_id = anna, wage_type_code = "1100", amount = 99 });
        var amountData = (await amount.ReadJsonAsync()).GetProperty("data");
        using var quantity = await owner.PutAsJsonAsync($"{Root}/inputs/{id}", new { employee_id = anna, wage_type_code = "1100", quantity = 4, note = (string?)null });
        var quantityData = (await quantity.ReadJsonAsync()).GetProperty("data");
        using var moved = await owner.PutAsJsonAsync($"{Root}/inputs/{id}", new { employee_id = anna, wage_type_code = "1100", year = 2026, month = 4 });
        var movedData = (await moved.ReadJsonAsync()).GetProperty("data");
        using var clash = await owner.PutAsJsonAsync($"{Root}/inputs/{currentId}", new { employee_id = anna, wage_type_code = "1100", year = 2026, month = 4 });
        var clashErrors = await clash.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, amount.StatusCode);
        Assert.Equal("99.00", amountData.GetProperty("amount").GetString());
        Assert.Equal("3.0000", amountData.GetProperty("quantity").GetString());
        Assert.Equal("40.00", quantityData.GetProperty("amount").GetString());
        Assert.Equal(JsonValueKind.Null, quantityData.GetProperty("note").ValueKind);
        Assert.Equal(4, movedData.GetProperty("month").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        Assert.True(clashErrors.HasError("wage_type_code"));

        using var inApril = await owner.GetAsync($"{Root}/inputs?employee_id={anna}&year=2026&month=4");
        using var inMarch = await owner.GetAsync($"{Root}/inputs?year=2026&month=3");
        using var inYear = await owner.GetAsync($"{Root}/inputs?year=2026");
        using var all = await owner.GetAsync($"{Root}/inputs?per_page=1");
        using var otherEmployee = await owner.GetAsync($"{Root}/inputs?employee_id={Guid.NewGuid()}");
        Assert.Equal(1, (await inApril.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await inMarch.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(DateTime.UtcNow.Year == 2026 ? 2 : 1, (await inYear.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(0, (await otherEmployee.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var deleted = await owner.DeleteAsync($"{Root}/inputs/{id}");
        using var deletedAgain = await owner.DeleteAsync($"{Root}/inputs/{id}");
        using var afterDelete = await owner.GetAsync($"{Root}/inputs?employee_id={anna}&year=2026&month=4");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(0, (await afterDelete.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var empty = await owner.PostAsJsonAsync($"{Root}/inputs", new { });
        var errors = await empty.ReadJsonAsync();
        using var invalid = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = anna, wage_type_code = "1234567", year = 1999, month = 13, quantity = 2_000_000_000, note = new string('n', 256) });
        var invalidErrors = await invalid.ReadJsonAsync();
        using var badTypes = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = "x", wage_type_code = 5, year = "x", quantity = "x", rate = "x", amount = "x" });
        using var nullQuantity = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = anna, wage_type_code = "1300", quantity = (decimal?)null });
        using var unknownEmployee = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = Guid.NewGuid(), wage_type_code = "1100" });
        var unknownErrors = await unknownEmployee.ReadJsonAsync();
        using var unknownInput = await owner.PutAsJsonAsync($"{Root}/inputs/{Guid.NewGuid()}", new { employee_id = anna, wage_type_code = "1100" });
        using var badFilters = await owner.GetAsync($"{Root}/inputs?employee_id=x");
        using var badYear = await owner.GetAsync($"{Root}/inputs?year=1999");
        using var badMonth = await owner.GetAsync($"{Root}/inputs?month=13");
        using var forbiddenWrite = await member.PostAsJsonAsync($"{Root}/inputs", new { employee_id = anna, wage_type_code = "1100" });
        using var forbiddenRead = await member.GetAsync($"{Root}/inputs");
        using var unauthorized = await anonymous.GetAsync($"{Root}/inputs");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(errors.HasError("employee_id"));
        Assert.True(errors.HasError("wage_type_code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidErrors.HasError("wage_type_code"));
        Assert.True(invalidErrors.HasError("year"));
        Assert.True(invalidErrors.HasError("month"));
        Assert.True(invalidErrors.HasError("quantity"));
        Assert.True(invalidErrors.HasError("note"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullQuantity.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownEmployee.StatusCode);
        Assert.True(unknownErrors.HasError("employee_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknownInput.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilters.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The legal parameters are saved by topic and year for the company and listed latest year first.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task LegalParameters_AreSaved_PerCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollLegal");
        var other = await factory.SeedPurchasesWorldAsync("PayrollLegalOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var saved = await owner.PutAsJsonAsync($"{Root}/legal-parameters/ahv/2026", new { parameters = new { employee_rate = 5.3, employer_rate = 5.3 }, source = "AHVG art. 5" });
        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        using var again = await owner.PutAsJsonAsync($"{Root}/legal-parameters/AHV/2026", new { parameters = new { employee_rate = 5.4 }, source = "AHVV 2026" });
        var againData = (await again.ReadJsonAsync()).GetProperty("data");
        using var alv = await owner.PutAsJsonAsync($"{Root}/legal-parameters/alv/2025", new { parameters = new { ceiling = 148200 }, source = "AVIG art. 3" });
        using var listed = await owner.GetAsync($"{Root}/legal-parameters");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Where(r => !r.GetProperty("is_generic").GetBoolean()).ToArray();
        using var otherList = await otherOwner.GetAsync($"{Root}/legal-parameters");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("ahv", data.GetProperty("topic").GetString());
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal(5.3m, data.GetProperty("parameters").GetProperty("employee_rate").GetDecimal());
        Assert.Equal("AHVG art. 5", data.GetProperty("source").GetString());
        Assert.False(data.GetProperty("is_generic").GetBoolean());
        Assert.Equal(5.4m, againData.GetProperty("parameters").GetProperty("employee_rate").GetDecimal());
        Assert.False(againData.GetProperty("parameters").TryGetProperty("employer_rate", out _));
        Assert.Equal("AHVV 2026", againData.GetProperty("source").GetString());
        Assert.Equal(HttpStatusCode.OK, alv.StatusCode);
        Assert.Equal(2, rows.Length);
        Assert.Equal(2026, rows[0].GetProperty("year").GetInt32());
        Assert.Equal("alv", rows[1].GetProperty("topic").GetString());
        Assert.All((await otherList.ReadJsonAsync()).GetProperty("data").EnumerateArray(), r => Assert.True(r.GetProperty("is_generic").GetBoolean()));

        using var unknownTopic = await owner.PutAsJsonAsync($"{Root}/legal-parameters/pizza/2026", new { parameters = new { rate = 1 }, source = "Somewhere" });
        using var empty = await owner.PutAsJsonAsync($"{Root}/legal-parameters/ahv/2026", new { parameters = new { } });
        var emptyErrors = await empty.ReadJsonAsync();
        using var missing = await owner.PutAsJsonAsync($"{Root}/legal-parameters/ahv/2026", new { });
        using var shortSource = await owner.PutAsJsonAsync($"{Root}/legal-parameters/ahv/2026", new { parameters = new { rate = 1 }, source = "abc" });
        using var notNumbers = await owner.PutAsJsonAsync($"{Root}/legal-parameters/ahv/2026", new { parameters = new { rate = "x" }, source = "Somewhere" });
        using var badYear = await owner.PutAsJsonAsync($"{Root}/legal-parameters/ahv/1999", new { parameters = new { rate = 1 }, source = "Somewhere" });
        using var forbiddenWrite = await member.PutAsJsonAsync($"{Root}/legal-parameters/ahv/2026", new { parameters = new { rate = 1 }, source = "Somewhere" });
        using var forbiddenRead = await member.GetAsync($"{Root}/legal-parameters");
        using var unauthorized = await anonymous.GetAsync($"{Root}/legal-parameters");
        Assert.Equal(HttpStatusCode.NotFound, unknownTopic.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyErrors.HasError("parameters"));
        Assert.True(emptyErrors.HasError("source"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortSource.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notNumbers.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The overview lists the workers residing in Italy and the nights are saved by year.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task FrontierWorkers_AreListed_AndTheirNightsSaved()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollFrontierOverview");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        await factory.SeedProfileAsync(world.Tenant, anna, profile => profile.ResidenceCountry = "IT");
        await factory.SeedProfileAsync(world.Tenant, ben, profile => profile.ResidenceCountry = "CH");
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 3), "Final", 5000m, ("1000", 5000m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 4), "Draft", 4000m, ("1000", 4000m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var before = await owner.GetAsync($"{Root}/frontier-workers?year=2026");
        var overview = (await before.ReadJsonAsync()).GetProperty("data");
        var worker = Assert.Single(overview.GetProperty("workers").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.Equal(2026, overview.GetProperty("year").GetInt32());
        Assert.Equal(anna.ToString(), worker.GetProperty("employee_id").GetString());
        Assert.Equal("Anna Verdi", worker.GetProperty("employee_name").GetString());
        Assert.Equal(0, worker.GetProperty("nights_away").GetInt32());
        Assert.Equal(1, worker.GetProperty("payslip_count").GetInt32());
        Assert.Equal("5000.00", worker.GetProperty("gross_salary").GetString());
        Assert.True(worker.TryGetProperty("regime", out _));
        Assert.True(worker.TryGetProperty("issues", out _));

        using var over = await owner.PutAsJsonAsync($"{Root}/frontier-workers/{anna}/nights", new { year = 2026, nights_away = 120 });
        var overData = (await over.ReadJsonAsync()).GetProperty("data");
        using var within = await owner.PutAsJsonAsync($"{Root}/frontier-workers/{anna}/nights", new { year = 2026, nights_away = 10 });
        var withinData = (await within.ReadJsonAsync()).GetProperty("data");
        using var after = await owner.GetAsync($"{Root}/frontier-workers?year=2026&version=6.0");
        var afterWorker = Assert.Single((await after.ReadJsonAsync()).GetProperty("data").GetProperty("workers").EnumerateArray());
        using var otherYear = await owner.GetAsync($"{Root}/frontier-workers?year=2025");
        Assert.Equal(HttpStatusCode.OK, over.StatusCode);
        Assert.Equal(120, overData.GetProperty("nights_away").GetInt32());
        Assert.False(overData.GetProperty("within_limit").GetBoolean());
        Assert.True(overData.GetProperty("maximum_nights_away").GetInt32() < 120);
        Assert.True(withinData.GetProperty("within_limit").GetBoolean());
        Assert.Equal(10, afterWorker.GetProperty("nights_away").GetInt32());
        Assert.Equal(0, Assert.Single((await otherYear.ReadJsonAsync()).GetProperty("data").GetProperty("workers").EnumerateArray()).GetProperty("nights_away").GetInt32());

        using var unknown = await owner.PutAsJsonAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/nights", new { year = 2026, nights_away = 1 });
        using var empty = await owner.PutAsJsonAsync($"{Root}/frontier-workers/{anna}/nights", new { });
        var errors = await empty.ReadJsonAsync();
        using var outOfRange = await owner.PutAsJsonAsync($"{Root}/frontier-workers/{anna}/nights", new { year = 2023, nights_away = 367 });
        using var badTypes = await owner.PutAsJsonAsync($"{Root}/frontier-workers/{anna}/nights", new { year = "x", nights_away = "x" });
        using var noYear = await owner.GetAsync($"{Root}/frontier-workers");
        using var badVersion = await owner.GetAsync($"{Root}/frontier-workers?year=2026&version=7.0");
        using var forbiddenWrite = await member.PutAsJsonAsync($"{Root}/frontier-workers/{anna}/nights", new { year = 2026, nights_away = 1 });
        using var forbiddenRead = await member.GetAsync($"{Root}/frontier-workers?year=2026");
        using var unauthorized = await anonymous.GetAsync($"{Root}/frontier-workers?year=2026");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(errors.HasError("year"));
        Assert.True(errors.HasError("nights_away"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outOfRange.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badVersion.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>A hiring simulation answers from the gross or from the target net and rejects the wrong combinations.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task HiringSimulations_AreComputed_AndValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollHiring");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var gross = await owner.PostAsJsonAsync($"{Root}/hiring-simulations", new { year = 2026, annual_gross = 90000, date_of_birth = "1985-06-01", fte_ratio = 1, salary_installments_per_year = 13, withholding_tax_rate_percent = 5, pension_fund_employee_rate_percent = 4, residence_country = "CH" });
        var grossData = (await gross.ReadJsonAsync()).GetProperty("data");
        using var target = await owner.PostAsJsonAsync($"{Root}/hiring-simulations", new { year = 2026, target_net_monthly = 6000 });
        var targetData = (await target.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, gross.StatusCode);
        Assert.Equal("90000.00", grossData.GetProperty("annual_gross").GetString());
        Assert.Equal(13, grossData.GetProperty("salary_installments_per_year").GetInt32());
        Assert.Equal("4770.00", grossData.GetProperty("ahv_employee").GetString());
        Assert.Equal("4500.00", grossData.GetProperty("withholding_tax").GetString());
        Assert.Equal("2541.60", grossData.GetProperty("bvg_employee").GetString());
        Assert.Equal(HttpStatusCode.OK, target.StatusCode);
        Assert.InRange(decimal.Parse(targetData.GetProperty("net_monthly").GetString()!, System.Globalization.CultureInfo.InvariantCulture), 6000m, 6000.2m);
        Assert.Contains("gross_solved_from_target_net", targetData.GetProperty("assumptions").EnumerateArray().Select(a => a.GetString()));

        using var empty = await owner.PostAsJsonAsync($"{Root}/hiring-simulations", new { });
        var errors = await empty.ReadJsonAsync();
        using var both = await owner.PostAsJsonAsync($"{Root}/hiring-simulations", new { year = 2026, annual_gross = 90000, target_net_monthly = 5000 });
        using var ranges = await owner.PostAsJsonAsync($"{Root}/hiring-simulations", new { year = 1999, annual_gross = 0, fte_ratio = 2, salary_installments_per_year = 20, withholding_tax_rate_percent = 101, pension_fund_employee_rate_percent = -1, residence_country = "ITA" });
        var rangeErrors = await ranges.ReadJsonAsync();
        using var badTypes = await owner.PostAsJsonAsync($"{Root}/hiring-simulations", new { year = "x", annual_gross = "x", date_of_birth = "x" });
        using var forbidden = await member.PostAsJsonAsync($"{Root}/hiring-simulations", new { year = 2026, annual_gross = 90000 });
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Root}/hiring-simulations", new { year = 2026, annual_gross = 90000 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(errors.HasError("year"));
        Assert.True(errors.HasError("annual_gross"));
        Assert.True(errors.HasError("target_net_monthly"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, both.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ranges.StatusCode);
        Assert.True(rangeErrors.HasError("year"));
        Assert.True(rangeErrors.HasError("annual_gross"));
        Assert.True(rangeErrors.HasError("fte_ratio"));
        Assert.True(rangeErrors.HasError("salary_installments_per_year"));
        Assert.True(rangeErrors.HasError("withholding_tax_rate_percent"));
        Assert.True(rangeErrors.HasError("pension_fund_employee_rate_percent"));
        Assert.True(rangeErrors.HasError("residence_country"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTypes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The payslips are listed with filters, shown with their lines, rendered as PDF and kept apart per company.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Payslips_AreListed_Shown_AndRendered()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollPayslips");
        var other = await factory.SeedPurchasesWorldAsync("PayrollPayslipsOther");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var stranger = await factory.SeedEmployeeAsync(other.Tenant, "Cleo", "Bianchi");
        var march = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 3), "Final", 6000m, ("1000", 6000m), ("2000", -300m));
        _ = await factory.SeedPayslipAsync(world.Tenant, ben, (2026, 4), "Draft", 4000m, ("1000", 4000m));
        var foreign = await factory.SeedPayslipAsync(other.Tenant, stranger, (2026, 3), "Final", 3000m, ("1000", 3000m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var all = await owner.GetAsync($"{Root}/payslips");
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var ofAnna = await owner.GetAsync($"{Root}/payslips?employee_id={anna}");
        using var inApril = await owner.GetAsync($"{Root}/payslips?year=2026&month=4");
        using var inYear = await owner.GetAsync($"{Root}/payslips?year=2025");
        using var paged = await owner.GetAsync($"{Root}/payslips?per_page=1");
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(2, rows.Length);
        Assert.Equal("Ben Rossi", rows[0].GetProperty("employee_name").GetString());
        Assert.Equal("CHF", rows[0].GetProperty("currency").GetString());
        Assert.Equal("4000.00", rows[0].GetProperty("gross_salary").GetString());
        Assert.Equal(1, (await ofAnna.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await inApril.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await inYear.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, paged.StatusCode);

        using var shown = await owner.GetAsync($"{Root}/payslips/{march}");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        var lines = data.GetProperty("lines").EnumerateArray().ToArray();
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("Anna Verdi", data.GetProperty("employee_name").GetString());
        Assert.Equal("6000.00", data.GetProperty("gross_salary").GetString());
        Assert.Equal("0.0000", data.GetProperty("withholding_tax_rate_percent").GetString());
        Assert.Empty(data.GetProperty("warnings").EnumerateArray());
        Assert.Equal(2, lines.Length);
        Assert.Contains(lines, line => string.Equals(line.GetProperty("wage_type_code").GetString(), "2000", StringComparison.Ordinal) && string.Equals(line.GetProperty("amount").GetString(), "-300.00", StringComparison.Ordinal));
        Assert.Equal("earning", lines[0].GetProperty("kind").GetString());

        using var pdf = await owner.GetAsync($"{Root}/payslips/{march}/pdf");
        var bytes = await pdf.Content.ReadAsByteArrayAsync();
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Payslip_2026-03.pdf", pdf.Content.Headers.ContentDisposition?.FileNameStar ?? pdf.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4));

        using var unknown = await owner.GetAsync($"{Root}/payslips/{Guid.NewGuid()}");
        using var unknownPdf = await owner.GetAsync($"{Root}/payslips/{Guid.NewGuid()}/pdf");
        using var foreignShow = await owner.GetAsync($"{Root}/payslips/{foreign}");
        using var foreignPdf = await owner.GetAsync($"{Root}/payslips/{foreign}/pdf");
        using var badFilters = await owner.GetAsync($"{Root}/payslips?employee_id=x");
        using var badYear = await owner.GetAsync($"{Root}/payslips?year=1999");
        using var badMonth = await owner.GetAsync($"{Root}/payslips?month=13");
        using var forbidden = await member.GetAsync($"{Root}/payslips");
        using var forbiddenShow = await member.GetAsync($"{Root}/payslips/{march}");
        using var unauthorized = await anonymous.GetAsync($"{Root}/payslips");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownPdf.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPdf.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilters.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenShow.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
