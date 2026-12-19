// <copyright file="PayrollCertificatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The salary certificates of the closed payroll runs over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollCertificatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>The certificates of a year are generated from the closed runs, listed, shown, printed and replaced.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Certificates_AreGenerated_FromTheClosedRuns()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollCertificates");
        var other = await factory.SeedPurchasesWorldAsync("PayrollCertificatesOther");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi", hired: "2026-03-16");
        await factory.UpdateEmployeeAsync(anna, e => e.BaseAnnualSalary = 120_000m);
        await factory.UpdateEmployeeAsync(ben, e => e.BaseAnnualSalary = 60_000m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var bonus = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = anna, wage_type_code = "1100", year = 2026, month = 3, amount = 500, note = "Bonus" });
        using var calculated = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 3 });
        var run = (await calculated.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var april = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 4 });
        using var approved = await owner.PostAsync($"{Root}/runs/{run}/approve", content: null);
        using var closed = await owner.PostAsync($"{Root}/runs/{run}/finalize", content: null);

        using var generated = await owner.PostAsJsonAsync($"{Root}/salary-certificates/generate", new { year = 2026 });
        using var listed = await owner.GetAsync($"{Root}/salary-certificates?year=2026&month=3");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var annaRow = rows.Single(r => string.Equals(r.GetProperty("employee_id").GetString(), anna.ToString(), StringComparison.Ordinal));
        var benRow = rows.Single(r => string.Equals(r.GetProperty("employee_id").GetString(), ben.ToString(), StringComparison.Ordinal));
        using var slips = await owner.GetAsync($"{Root}/payslips?employee_id={anna}");
        var slipId = (await slips.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString();
        using var slip = await owner.GetAsync($"{Root}/payslips/{slipId}");
        var lines = (await slip.ReadJsonAsync()).GetProperty("data").GetProperty("lines").EnumerateArray().ToArray();
        var pension = lines.Where(l => string.Equals(l.GetProperty("wage_type_code").GetString(), "9040", StringComparison.Ordinal)).Sum(l => Math.Abs(decimal.Parse(l.GetProperty("amount").GetString()!, System.Globalization.CultureInfo.InvariantCulture)));

        Assert.Equal(HttpStatusCode.OK, generated.StatusCode);
        Assert.Equal(2, (await generated.ReadJsonAsync()).GetProperty("data").GetProperty("generated").GetInt32());
        Assert.Equal(2, rows.Length);
        Assert.Equal("10000.00", annaRow.GetProperty("box1_salary").GetString());
        Assert.Equal("500.00", annaRow.GetProperty("box3_irregular").GetString());
        Assert.Equal("10500.00", annaRow.GetProperty("box8_gross").GetString());
        Assert.Equal("672.00", annaRow.GetProperty("box9_social_contributions").GetString());
        Assert.Equal(pension.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), annaRow.GetProperty("box10_pension").GetString());
        Assert.Equal((10500m - 672m - pension).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), annaRow.GetProperty("box11_net").GetString());
        Assert.Equal("2026-01-01", annaRow.GetProperty("period_from").GetString());
        Assert.Equal("2026-12-31", annaRow.GetProperty("period_to").GetString());
        Assert.Equal("2026-03-16", benRow.GetProperty("period_from").GetString());
        Assert.False(annaRow.GetProperty("is_generic").GetBoolean());

        using var byEmployee = await owner.GetAsync($"{Root}/salary-certificates?employee_id={ben}");
        using var otherYear = await owner.GetAsync($"{Root}/salary-certificates?year=2025");
        Assert.Single((await byEmployee.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(0, (await otherYear.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        var id = annaRow.GetProperty("id").GetString();
        using var shown = await owner.GetAsync($"{Root}/salary-certificates/{id}");
        using var pdf = await owner.GetAsync($"{Root}/salary-certificates/{id}/pdf");
        var bytes = await pdf.Content.ReadAsByteArrayAsync();
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("10500.00", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("box8_gross").GetString());
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4));

        using var again = await owner.PostAsJsonAsync($"{Root}/salary-certificates/generate", new { year = 2026 });
        using var afterAgain = await owner.GetAsync($"{Root}/salary-certificates?year=2026");
        using var oldShown = await owner.GetAsync($"{Root}/salary-certificates/{id}");
        using var otherList = await otherOwner.GetAsync($"{Root}/salary-certificates");
        using var foreignShow = await otherOwner.GetAsync($"{Root}/salary-certificates/{id}");
        using var foreignPdf = await otherOwner.GetAsync($"{Root}/salary-certificates/{id}/pdf");
        Assert.Equal(2, (await again.ReadJsonAsync()).GetProperty("data").GetProperty("generated").GetInt32());
        Assert.Equal(2, (await afterAgain.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, oldShown.StatusCode);
        Assert.Equal(0, (await otherList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPdf.StatusCode);
        Assert.Equal(HttpStatusCode.Created, bonus.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, april.StatusCode);
    }

    /// <summary>A year without a closed run generates nothing and keeps the certificates it has; bad requests and strangers are refused.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Certificates_RejectBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollCertificateErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var unknown = Guid.NewGuid();

        using var empty = await owner.GetAsync($"{Root}/salary-certificates");
        using var nothing = await owner.PostAsJsonAsync($"{Root}/salary-certificates/generate", new { year = 2024 });
        using var noBody = await owner.PostAsync($"{Root}/salary-certificates/generate", content: null);
        using var badYear = await owner.PostAsJsonAsync($"{Root}/salary-certificates/generate", new { year = 1999 });
        using var textYear = await owner.PostAsJsonAsync($"{Root}/salary-certificates/generate", new { year = "last" });
        using var badListYear = await owner.GetAsync($"{Root}/salary-certificates?year=2101");
        using var badListMonth = await owner.GetAsync($"{Root}/salary-certificates?month=13");
        using var badEmployee = await owner.GetAsync($"{Root}/salary-certificates?employee_id=abc");
        using var unknownShow = await owner.GetAsync($"{Root}/salary-certificates/{unknown}");
        using var unknownPdf = await owner.GetAsync($"{Root}/salary-certificates/{unknown}/pdf");
        using var forbiddenList = await member.GetAsync($"{Root}/salary-certificates");
        using var forbiddenGenerate = await member.PostAsJsonAsync($"{Root}/salary-certificates/generate", new { year = 2026 });
        using var forbiddenShow = await member.GetAsync($"{Root}/salary-certificates/{unknown}");
        using var unauthorized = await anonymous.GetAsync($"{Root}/salary-certificates");
        using var unauthorizedGenerate = await anonymous.PostAsJsonAsync($"{Root}/salary-certificates/generate", new { year = 2026 });

        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, nothing.StatusCode);
        Assert.Equal(0, (await nothing.ReadJsonAsync()).GetProperty("data").GetProperty("generated").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.True((await noBody.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, textYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badListYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badListMonth.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownPdf.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenGenerate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenShow.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorizedGenerate.StatusCode);
    }
}
