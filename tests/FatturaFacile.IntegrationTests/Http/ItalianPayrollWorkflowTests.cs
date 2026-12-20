// <copyright file="ItalianPayrollWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The validation, export, payslip import, F24, payment and TFR routes of the Italian payroll over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ItalianPayrollWorkflowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ItalianPayrollTestSupport.Root;
    private const string AdaCode = "RSSMRA85T10A562S";
    private const string LeoCode = "BNCLCU90A01H501Z";
    private const string AdaIban = "IT60X0542811101000000123456";
    private const string LeoIban = "DE89370400440532013000";
    private const string DebtorIban = "GB82WEST12345698765432";

    /// <summary>A month goes from the attendance to the payment, and the employee reads the payslip that was imported.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Month_GoesFromAttendanceToPayment()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayFlow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberUser = await factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == world.MemberEmail)).Id);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 3);
        var ada = await factory.SeedEmployeeAsync(world.Tenant, "Ada", "Rossi");
        var leo = await factory.SeedEmployeeAsync(world.Tenant, "Leo", "Bianchi");
        await factory.SetIdentityAsync(ada, AdaCode, AdaIban, memberUser);
        await factory.SetIdentityAsync(leo, taxCode: null, LeoIban, userId: null);
        await factory.SeedTimeAsync(world.Tenant, memberUser, new DateOnly(2026, 3, 2), 480);

        using var early = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { consultant_format = "zucchetti", company_code = "AB12" });
        using var failed = await owner.PostAsJsonAsync($"{Root}/periods/{period}/validate", new { });
        var failedReport = (await failed.ReadJsonAsync()).GetProperty("data");
        var stillOpen = await factory.PeriodAsync(period);
        await factory.SetIdentityAsync(leo, LeoCode, LeoIban, userId: null);
        using var validated = await owner.PostAsJsonAsync($"{Root}/periods/{period}/validate", new { fringe_benefits = new[] { new { employee_id = ada, amount = 50.5m } } });
        var report = (await validated.ReadJsonAsync()).GetProperty("data");
        using var shown = await owner.GetAsync($"{Root}/periods/{period}");

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, failed.StatusCode);
        Assert.False(failedReport.GetProperty("valid").GetBoolean());
        Assert.Equal(1, failedReport.GetProperty("errors").GetInt32());
        Assert.Equal(1, failedReport.GetProperty("warnings").GetInt32());
        Assert.Equal(2, failedReport.GetProperty("employees_checked").GetInt32());
        Assert.Equal(480, failedReport.GetProperty("worked_minutes").GetInt32());
        Assert.Contains(failedReport.GetProperty("issues").EnumerateArray(), i => string.Equals(i.GetProperty("code").GetString(), "missing_tax_code", StringComparison.Ordinal));
        Assert.Equal("attendance_open", stillOpen.Status);
        Assert.Equal(HttpStatusCode.OK, validated.StatusCode);
        Assert.True(report.GetProperty("valid").GetBoolean());
        Assert.Equal("50.50", report.GetProperty("fringe_benefits_total").GetString());
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("validated", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("validated_at").ValueKind);
        Assert.Equal(0, data.GetProperty("validation_report").GetProperty("errors").GetInt32());

        using var mapping = await owner.PutAsJsonAsync($"{Root}/causal-mappings", new { consultant_format = "zucchetti", mappings = new[] { new { causal_code = "ORD", external_code = "01" } } });
        await factory.SeedLeaveAsync(world.Tenant, ada, "vacation", new DateOnly(2026, 3, 5), new DateOnly(2026, 3, 9), 8m);
        await factory.SeedLeaveAsync(world.Tenant, leo, "sick", new DateOnly(2026, 2, 27), new DateOnly(2026, 3, 2), 8m);
        await factory.SeedLeaveAsync(world.Tenant, leo, "paternity", new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 11), 8m);
        await factory.SeedLeaveAsync(world.Tenant, leo, "vacation", new DateOnly(2026, 3, 12), new DateOnly(2026, 3, 12), 0m);
        using var exported = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { consultant_format = "zucchetti", company_code = "AB12" });
        var csv = (await exported.Content.ReadAsStringAsync()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var adaNumber = await EmployeeNumberAsync(ada);
        var leoNumber = await EmployeeNumberAsync(leo);
        var exportedPeriod = await factory.PeriodAsync(period);

        Assert.Equal(HttpStatusCode.OK, mapping.StatusCode);
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        Assert.Equal("text/csv", exported.Content.Headers.ContentType?.MediaType);
        Assert.Equal("attendance-zucchetti-2026-03.csv", exported.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Equal("AZIENDA;MATRICOLA;COGNOME_NOME;DATA;CAUSALE;ORE", csv[0]);
        Assert.Contains($"AB12;{adaNumber};Ada Rossi;02/03/2026;01;8,00", csv);
        foreach (var day in new[] { "05", "06", "09" })
        {
            Assert.Contains($"AB12;{adaNumber};Ada Rossi;{day}/03/2026;FER;8,00", csv);
        }

        Assert.Contains($"AB12;{leoNumber};Leo Bianchi;02/03/2026;MAL;8,00", csv);
        Assert.Contains($"AB12;{leoNumber};Leo Bianchi;12/03/2026;FER;8,00", csv);
        Assert.Equal(7, csv.Length);
        Assert.Equal("exported_to_cdl", exportedPeriod.Status);
        Assert.Equal("zucchetti", exportedPeriod.ExportFormat);
        Assert.Equal(64, exportedPeriod.ExportChecksum?.Length);
        Assert.NotNull(exportedPeriod.ExportedAt);

        var bundle = Pdf($"Cedolino {AdaCode}", "pagina 2", $"Cedolino {LeoCode}", "unknown person");
        using var imported = await UploadAsync(owner, $"{Root}/periods/{period}/cedolini", bundle);
        var result = (await imported.ReadJsonAsync()).GetProperty("data");
        var distributions = await factory.DistributionsAsync(period);
        using var mine = await member.GetAsync($"{Root}/my-payslips");
        var payslip = (await mine.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        using var opened = await member.PostAsJsonAsync($"{Root}/my-payslips/{payslip.GetProperty("id").GetString()}/open", new { document_kind = "cedolino", biometric_confirmed = true });
        var pdf = await opened.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, imported.StatusCode);
        Assert.Equal(4, result.GetProperty("total_pages").GetInt32());
        Assert.Equal(3, result.GetProperty("matched_pages").GetInt32());
        Assert.Equal(2, result.GetProperty("employees_matched").GetInt32());
        Assert.Equal(4, result.GetProperty("unmatched").EnumerateArray().Single().GetProperty("page").GetInt32());
        Assert.Equal(2, distributions.Count);
        Assert.All(distributions, d => Assert.NotNull(d.CedolinoPdfDocumentId));
        Assert.Equal("cedolini_imported", (await factory.PeriodAsync(period)).Status);
        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);
        Assert.StartsWith("%PDF", Encoding.ASCII.GetString(pdf, 0, 4), StringComparison.Ordinal);
        Assert.True(payslip.GetProperty("has_cedolino").GetBoolean());

        using var audit = await owner.GetAsync($"{Root}/periods/{period}/download-audit");
        using var auditAda = await owner.GetAsync($"{Root}/periods/{period}/download-audit?employee_id={ada}");
        using var auditLeo = await owner.GetAsync($"{Root}/periods/{period}/download-audit?employee_id={leo}");
        var row = (await audit.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        Assert.Equal("Ada Rossi", row.GetProperty("employee_name").GetString());
        Assert.Equal("cedolino", row.GetProperty("document_kind").GetString());
        Assert.True(row.GetProperty("biometric_confirmed").GetBoolean());
        Assert.Equal(1, (await auditAda.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await auditLeo.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var noFigures = await owner.GetAsync($"{Root}/periods/{period}/f24");
        using var unpaid = await owner.PostAsync($"{Root}/periods/{period}/mark-paid", content: null);
        await factory.SeedImportAsync(world.Tenant, period);
        using var f24 = await owner.GetAsync($"{Root}/periods/{period}/f24");
        var summary = (await f24.ReadJsonAsync()).GetProperty("data");
        var lines = summary.GetProperty("lines").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.NotFound, noFigures.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unpaid.StatusCode);
        Assert.True((await unpaid.ReadJsonAsync()).HasError("period"));
        Assert.Equal("2026-04-16", summary.GetProperty("due_date").GetString());
        Assert.Equal("1720.00", summary.GetProperty("total").GetString());
        Assert.Equal(["1001", "3802/3848", "DM10", "INAIL"], [.. lines.Select(l => l.GetProperty("tax_code").GetString()!)]);
        Assert.Equal(["400.00", "100.00", "1200.00", "20.00"], [.. lines.Select(l => l.GetProperty("amount").GetString()!)]);
        Assert.Equal("03/2026", lines[0].GetProperty("reference_period").GetString());

        await factory.SetNetAsync(period, ada, 1100.5m);
        await factory.SetNetAsync(period, leo, 1099.5m);
        using var sepa = await owner.PostAsJsonAsync($"{Root}/periods/{period}/sepa", new { debtor_name = "Fattura Facile Srl", debtor_iban = DebtorIban, debtor_bic = "NWBKGB2L", execution_date = Tomorrow() });
        var xml = await sepa.Content.ReadAsStringAsync();
        using var paid = await owner.PostAsync($"{Root}/periods/{period}/mark-paid", content: null);
        using var paidAgain = await owner.PostAsync($"{Root}/periods/{period}/mark-paid", content: null);
        var paidData = (await paid.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, sepa.StatusCode);
        Assert.Equal("application/xml", sepa.Content.Headers.ContentType?.MediaType);
        Assert.Equal("sepa-2026-03.xml", sepa.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Contains(AdaIban, xml, StringComparison.Ordinal);
        Assert.Contains(LeoIban, xml, StringComparison.Ordinal);
        Assert.Contains(DebtorIban, xml, StringComparison.Ordinal);
        Assert.Contains("1100.50", xml, StringComparison.Ordinal);
        Assert.Contains("1099.50", xml, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
        Assert.Equal("paid", paidData.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, paidData.GetProperty("paid_at").ValueKind);
        Assert.True(paidData.GetProperty("accounting_imported").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, paidAgain.StatusCode);
        Assert.Equal(paidData.GetProperty("paid_at").GetString(), (await paidAgain.ReadJsonAsync()).GetProperty("data").GetProperty("paid_at").GetString());
    }

    /// <summary>The validation reports the open time entries and the employees without attendance, and refuses what cannot be checked.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Validate_ReportsTheFindings_AndRefusesBadRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayValidate");
        var other = await factory.SeedPurchasesWorldAsync("ItPayValidateOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var user = await factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == world.MemberEmail)).Id);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 4);
        var ada = await factory.SeedEmployeeAsync(world.Tenant, "Ada", "Rossi");
        var left = await factory.SeedEmployeeAsync(world.Tenant, "Old", "Timer", hired: "2018-01-01", terminated: "2026-03-31");
        var onLeave = await factory.SeedEmployeeAsync(world.Tenant, "Eva", "Verdi");
        await factory.SetIdentityAsync(ada, AdaCode, iban: null, user);
        await factory.SetIdentityAsync(onLeave, "VRDVEA80A41H501X", iban: null, userId: Guid.NewGuid());
        var idle = await factory.SeedEmployeeAsync(world.Tenant, "Zed", "Neri");
        await factory.SetIdentityAsync(idle, "NREZDD80A01H501Q", iban: null, userId: Guid.NewGuid());
        await factory.SeedTimeAsync(world.Tenant, user, new DateOnly(2026, 4, 6), 60, open: true);
        await factory.SeedLeaveAsync(world.Tenant, onLeave, "vacation", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 3), 8m);

        using var checkedMonth = await owner.PostAsync($"{Root}/periods/{period}/validate", content: null);
        var report = (await checkedMonth.ReadJsonAsync()).GetProperty("data");
        var codes = report.GetProperty("issues").EnumerateArray().Select(i => i.GetProperty("code").GetString()).ToArray();
        using var strange = await owner.PostAsJsonAsync($"{Root}/periods/{period}/validate", new { fringe_benefits = new[] { new { employee_id = left, amount = 1 } } });
        using var bad = await owner.PostAsJsonAsync($"{Root}/periods/{period}/validate", new { fringe_benefits = new object[] { new { }, new { employee_id = ada, amount = -1 } } });
        using var typed = await owner.PostAsJsonAsync($"{Root}/periods/{period}/validate", new { fringe_benefits = new[] { new { employee_id = "x", amount = "y" } } });
        using var notArray = await owner.PostAsJsonAsync($"{Root}/periods/{period}/validate", new { fringe_benefits = "none" });
        await factory.SetPayrollStatusAsync(period, "cedolini_imported");
        using var locked = await owner.PostAsJsonAsync($"{Root}/periods/{period}/validate", new { });
        using var missing = await owner.PostAsJsonAsync($"{Root}/periods/{Guid.NewGuid()}/validate", new { });
        using var foreign = await otherOwner.PostAsJsonAsync($"{Root}/periods/{period}/validate", new { });

        Assert.Equal(HttpStatusCode.OK, checkedMonth.StatusCode);
        Assert.False(report.GetProperty("valid").GetBoolean());
        Assert.Equal(3, report.GetProperty("employees_checked").GetInt32());
        Assert.Equal(["no_attendance", "open_time_entry"], codes.Order(StringComparer.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strange.StatusCode);
        Assert.True((await strange.ReadJsonAsync()).HasError("fringe_benefits.0.employee_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        var badErrors = await bad.ReadJsonAsync();
        Assert.True(badErrors.HasError("fringe_benefits.0.employee_id"));
        Assert.True(badErrors.HasError("fringe_benefits.0.amount"));
        Assert.True(badErrors.HasError("fringe_benefits.1.amount"));
        var typedErrors = await typed.ReadJsonAsync();
        Assert.True(typedErrors.HasError("fringe_benefits.0.employee_id"));
        Assert.True(typedErrors.HasError("fringe_benefits.0.amount"));
        Assert.True((await notArray.ReadJsonAsync()).HasError("fringe_benefits"));
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        await AssertGuardedAsync(HttpMethod.Post, $"{Root}/periods/{period}/validate", reader, member, anonymous);
    }

    /// <summary>The export refuses bad bodies and wrong states, and the consultant codes fall back to the internal causal.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Export_RefusesBadRequests_AndKeepsUnmappedCodes()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayExport");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var user = await factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == world.MemberEmail)).Id);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 5);
        var ada = await factory.SeedEmployeeAsync(world.Tenant, "Ada", "Rossi");
        await factory.SetIdentityAsync(ada, AdaCode, iban: null, user);
        await factory.SeedTimeAsync(world.Tenant, user, new DateOnly(2026, 5, 4), 90);
        await factory.SeedTimeAsync(world.Tenant, user, new DateOnly(2026, 5, 5), 0);
        await factory.SetPayrollStatusAsync(period, "validated");

        using var empty = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { });
        using var badCode = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { consultant_format = "other", company_code = "ABCDEFG" });
        using var symbols = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { consultant_format = "inaz", company_code = "A-1" });
        using var typed = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { consultant_format = 5, company_code = true });
        using var inaz = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { consultant_format = "inaz", company_code = "Z9" });
        using var again = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { consultant_format = "gis", company_code = "Z9" });
        var csv = (await inaz.Content.ReadAsStringAsync()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var number = await EmployeeNumberAsync(ada);
        await factory.SetPayrollStatusAsync(period, "paid");
        using var late = await owner.PostAsJsonAsync($"{Root}/periods/{period}/export", new { consultant_format = "inaz", company_code = "Z9" });
        using var missing = await owner.PostAsJsonAsync($"{Root}/periods/{Guid.NewGuid()}/export", new { consultant_format = "inaz", company_code = "Z9" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("consultant_format"));
        Assert.True((await empty.ReadJsonAsync()).HasError("company_code"));
        Assert.True((await badCode.ReadJsonAsync()).HasError("consultant_format"));
        Assert.True((await badCode.ReadJsonAsync()).HasError("company_code"));
        Assert.True((await symbols.ReadJsonAsync()).HasError("company_code"));
        Assert.True((await typed.ReadJsonAsync()).HasError("consultant_format"));
        Assert.Equal(HttpStatusCode.OK, inaz.StatusCode);
        Assert.Equal([$"Z9;{number};Ada Rossi;04/05/2026;ORD;1,50"], csv.Skip(1));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal("gis", (await factory.PeriodAsync(period)).ExportFormat);
        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        await AssertGuardedAsync(HttpMethod.Post, $"{Root}/periods/{period}/export", reader, member, anonymous, new { consultant_format = "inaz", company_code = "Z9" });
    }

    /// <summary>The payslip import refuses bad files and wrong states, replaces a payslip and leaves the state when no page matches.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Cedolini_RefuseBadFiles_ReplaceAndKeepTheState()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayCedolini");
        var other = await factory.SeedPurchasesWorldAsync("ItPayCedoliniOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 6);
        var ada = await factory.SeedEmployeeAsync(world.Tenant, "Ada", "Rossi");
        await factory.SetIdentityAsync(ada, AdaCode, iban: null, userId: null);
        var route = $"{Root}/periods/{period}/cedolini";
        var bundle = Pdf($"Cedolino {AdaCode}");

        using var early = await UploadAsync(owner, route, bundle);
        await factory.SetPayrollStatusAsync(period, "exported_to_cdl");
        using var none = await owner.PostAsync(route, new MultipartFormDataContent { { new StringContent("x"), "other" } });
        using var text = await UploadAsync(owner, route, "plain"u8.ToArray());
        using var empty = await UploadAsync(owner, route, []);
        using var broken = await UploadAsync(owner, route, "%PDF-1.7 broken"u8.ToArray());
        using var strangers = await UploadAsync(owner, route, Pdf("nobody here"));
        var afterStrangers = await factory.PeriodAsync(period);
        using var first = await UploadAsync(owner, route, bundle);
        var firstDocument = (await factory.DistributionsAsync(period)).Single().CedolinoPdfDocumentId;
        using var second = await UploadAsync(owner, route, bundle);
        var secondDocument = (await factory.DistributionsAsync(period)).Single().CedolinoPdfDocumentId;
        using var missing = await UploadAsync(owner, $"{Root}/periods/{Guid.NewGuid()}/cedolini", bundle);
        using var foreign = await UploadAsync(otherOwner, route, bundle);
        await factory.SetPayrollStatusAsync(period, "paid");
        using var paid = await UploadAsync(owner, route, bundle);

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True((await none.ReadJsonAsync()).HasError("bundle_pdf"));
        Assert.True((await text.ReadJsonAsync()).HasError("bundle_pdf"));
        Assert.True((await empty.ReadJsonAsync()).HasError("bundle_pdf"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);
        Assert.True((await broken.ReadJsonAsync()).HasError("bundle_pdf"));
        Assert.Equal(HttpStatusCode.OK, strangers.StatusCode);
        Assert.Equal(0, (await strangers.ReadJsonAsync()).GetProperty("data").GetProperty("employees_matched").GetInt32());
        Assert.Equal("exported_to_cdl", afterStrangers.Status);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.NotNull(firstDocument);
        Assert.NotEqual(firstDocument, secondDocument);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, paid.StatusCode);

        using var forbidden = await reader.PostAsync(route, new MultipartFormDataContent { { new ByteArrayContent(bundle), "bundle_pdf", "bundle.pdf" } });
        using var denied = await member.PostAsync(route, new MultipartFormDataContent { { new ByteArrayContent(bundle), "bundle_pdf", "bundle.pdf" } });
        using var unauthorized = await anonymous.PostAsync(route, new MultipartFormDataContent { { new ByteArrayContent(bundle), "bundle_pdf", "bundle.pdf" } });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The audit, F24 and payment routes refuse strangers, unknown months and bad filters.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task AuditF24AndPayment_RefuseBadRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayReads");
        var other = await factory.SeedPurchasesWorldAsync("ItPayReadsOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 7);
        var unknown = Guid.NewGuid();

        using var emptyAudit = await owner.GetAsync($"{Root}/periods/{period}/download-audit");
        using var badFilter = await owner.GetAsync($"{Root}/periods/{period}/download-audit?employee_id=nope");
        using var missingAudit = await owner.GetAsync($"{Root}/periods/{unknown}/download-audit");
        using var missingF24 = await owner.GetAsync($"{Root}/periods/{unknown}/f24");
        using var foreignAudit = await otherOwner.GetAsync($"{Root}/periods/{period}/download-audit");
        using var foreignF24 = await otherOwner.GetAsync($"{Root}/periods/{period}/f24");
        using var missingPaid = await owner.PostAsync($"{Root}/periods/{unknown}/mark-paid", content: null);
        using var openPaid = await owner.PostAsync($"{Root}/periods/{period}/mark-paid", content: null);
        await factory.SetPayrollStatusAsync(period, "cedolini_imported");
        using var noFigures = await owner.PostAsync($"{Root}/periods/{period}/mark-paid", content: null);

        Assert.Equal(0, (await emptyAudit.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.True((await badFilter.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.NotFound, missingAudit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingF24.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAudit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignF24.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPaid.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, openPaid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFigures.StatusCode);

        foreach (var path in new[] { $"{Root}/periods/{period}/download-audit", $"{Root}/periods/{period}/f24" })
        {
            using var denied = await member.GetAsync(path);
            using var unauthorized = await anonymous.GetAsync(path);
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        }

        using var readerPaid = await reader.PostAsync($"{Root}/periods/{period}/mark-paid", content: null);
        using var memberPaid = await member.PostAsync($"{Root}/periods/{period}/mark-paid", content: null);
        using var anonymousPaid = await anonymous.PostAsync($"{Root}/periods/{period}/mark-paid", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, readerPaid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberPaid.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousPaid.StatusCode);
    }

    /// <summary>The SEPA file refuses bad bodies, wrong states, months without salaries and employees without a valid IBAN.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Sepa_RefusesWhatCannotBePaid()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPaySepa");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 8);
        var ada = await factory.SeedEmployeeAsync(world.Tenant, "Ada", "Rossi");
        var leo = await factory.SeedEmployeeAsync(world.Tenant, "Leo", "Bianchi");
        await factory.SetIdentityAsync(ada, AdaCode, AdaIban, userId: null);
        await factory.SetIdentityAsync(leo, LeoCode, iban: "IT00X0000000000000000000000", userId: null);
        var route = $"{Root}/periods/{period}/sepa";
        var body = new { debtor_name = "Fattura Facile Srl", debtor_iban = DebtorIban, execution_date = Tomorrow() };

        using var early = await owner.PostAsJsonAsync(route, body);
        await factory.SetPayrollStatusAsync(period, "cedolini_imported");
        using var noSalaries = await owner.PostAsJsonAsync(route, body);
        _ = await factory.SeedDistributionAsync(world.Tenant, period, ada, cedolino: null, cu: null, net: 900m);
        _ = await factory.SeedDistributionAsync(world.Tenant, period, leo, cedolino: null, cu: null, net: 800m);
        _ = await factory.SeedDistributionAsync(world.Tenant, period, Guid.NewGuid(), cedolino: null, cu: null, net: 700m);
        using var noIban = await owner.PostAsJsonAsync(route, body);
        var noIbanErrors = await noIban.ReadJsonAsync();
        using var empty = await owner.PostAsJsonAsync(route, new { });
        using var bad = await owner.PostAsJsonAsync(route, new { debtor_name = new string('x', 71), debtor_iban = "IT00", debtor_bic = "BCIT", execution_date = "2020-01-01" });
        using var typed = await owner.PostAsJsonAsync(route, new { debtor_name = 5, debtor_iban = true, execution_date = "tomorrow" });
        using var missing = await owner.PostAsJsonAsync($"{Root}/periods/{Guid.NewGuid()}/sepa", body);

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSalaries.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noIban.StatusCode);
        Assert.True(noIbanErrors.HasError("period"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var field in new[] { "debtor_name", "debtor_iban", "execution_date" })
        {
            Assert.True((await empty.ReadJsonAsync()).HasError(field), field);
        }

        var badErrors = await bad.ReadJsonAsync();
        foreach (var field in new[] { "debtor_name", "debtor_iban", "debtor_bic", "execution_date" })
        {
            Assert.True(badErrors.HasError(field), field);
        }

        var typedErrors = await typed.ReadJsonAsync();
        foreach (var field in new[] { "debtor_name", "debtor_iban", "execution_date" })
        {
            Assert.True(typedErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        await AssertGuardedAsync(HttpMethod.Post, route, reader, member, anonymous, body);
    }

    /// <summary>The TFR ledger adds up the accruals of the year, revalues them with the index and refuses bad filters.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task TfrLedger_AddsUpTheYear_AndRevaluesIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayTfr");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var may = await factory.SeedPeriodAsync(world.Tenant, 2026, 5);
        var june = await factory.SeedPeriodAsync(world.Tenant, 2026, 6);
        await factory.SeedImportAsync(world.Tenant, may, tfr: 200m, fund: 50m);
        await factory.SeedImportAsync(world.Tenant, june, tfr: 100m, fund: 0m);
        var entity = Guid.NewGuid();

        using var plain = await owner.GetAsync($"{Root}/tfr-ledger?year=2026");
        using var indexed = await owner.GetAsync($"{Root}/tfr-ledger?year=2026&foi_percent=2");
        using var deflation = await owner.GetAsync($"{Root}/tfr-ledger?year=2026&foi_percent=-3");
        using var filtered = await owner.GetAsync($"{Root}/tfr-ledger?year=2026&legal_entity_id={entity}");
        using var previous = await owner.GetAsync($"{Root}/tfr-ledger?year=2025");
        var withIndex = (await indexed.ReadJsonAsync()).GetProperty("data");
        var months = withIndex.GetProperty("months").EnumerateArray().ToArray();
        var totals = withIndex.GetProperty("totals");
        var withoutIndex = (await plain.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(12, months.Length);
        Assert.Equal(2026, withIndex.GetProperty("year").GetInt32());
        Assert.Equal("2", withIndex.GetProperty("foi_percent").GetString());
        Assert.Equal("3", withIndex.GetProperty("revaluation_rate_percent").GetString());
        Assert.Equal("0.00", months[0].GetProperty("accrual").GetString());
        Assert.Equal(JsonValueKind.Null, months[0].GetProperty("period_id").ValueKind);
        Assert.Equal(may.ToString(), months[4].GetProperty("period_id").GetString());
        Assert.Equal("200.00", months[4].GetProperty("accrual").GetString());
        Assert.Equal("50.00", months[4].GetProperty("transferred_to_fund").GetString());
        Assert.Equal("150.00", months[4].GetProperty("retained_in_company").GetString());
        Assert.Equal("150.00", months[4].GetProperty("cumulative_retained").GetString());
        Assert.Equal("2.63", months[4].GetProperty("revaluation").GetString());
        Assert.Equal("0.45", months[4].GetProperty("substitute_tax").GetString());
        Assert.Equal("2.18", months[4].GetProperty("net_revaluation").GetString());
        Assert.Equal("250.00", months[5].GetProperty("cumulative_retained").GetString());
        Assert.Equal("1.50", months[5].GetProperty("revaluation").GetString());
        Assert.Equal("300.00", totals.GetProperty("accrual").GetString());
        Assert.Equal("250.00", totals.GetProperty("retained_in_company").GetString());
        Assert.Equal("4.13", totals.GetProperty("revaluation").GetString());
        Assert.Equal("0.71", totals.GetProperty("substitute_tax").GetString());
        Assert.Equal("3.42", totals.GetProperty("net_revaluation").GetString());
        Assert.Equal(JsonValueKind.Null, withoutIndex.GetProperty("foi_percent").ValueKind);
        Assert.Equal(JsonValueKind.Null, withoutIndex.GetProperty("revaluation_rate_percent").ValueKind);
        Assert.Equal(JsonValueKind.Null, withoutIndex.GetProperty("totals").GetProperty("revaluation").ValueKind);
        Assert.Equal("300.00", withoutIndex.GetProperty("totals").GetProperty("accrual").GetString());
        Assert.Equal("1.5", (await deflation.ReadJsonAsync()).GetProperty("data").GetProperty("revaluation_rate_percent").GetString());
        Assert.Equal("0.00", (await filtered.ReadJsonAsync()).GetProperty("data").GetProperty("totals").GetProperty("accrual").GetString());
        Assert.Equal("0.00", (await previous.ReadJsonAsync()).GetProperty("data").GetProperty("totals").GetProperty("accrual").GetString());

        using var noYear = await owner.GetAsync($"{Root}/tfr-ledger");
        using var lowYear = await owner.GetAsync($"{Root}/tfr-ledger?year=1999");
        using var typedYear = await owner.GetAsync($"{Root}/tfr-ledger?year=abc&legal_entity_id=x&foi_percent=y");
        using var highIndex = await owner.GetAsync($"{Root}/tfr-ledger?year=2026&foi_percent=31");
        using var denied = await member.GetAsync($"{Root}/tfr-ledger?year=2026");
        using var unauthorized = await anonymous.GetAsync($"{Root}/tfr-ledger?year=2026");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.True((await noYear.ReadJsonAsync()).HasError("year"));
        Assert.True((await lowYear.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typedYear.StatusCode);
        Assert.True((await highIndex.ReadJsonAsync()).HasError("foi_percent"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private static string Tomorrow() => DateTime.UtcNow.AddDays(2).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    private static byte[] Pdf(params string[] pages)
    {
        using var builder = new PdfDocumentBuilder();
        var font = builder.AddStandard14Font(Standard14Font.Helvetica);
        foreach (var text in pages)
        {
            _ = builder.AddPage(PageSize.A4).AddText(text, 12, new PdfPoint(25, 700), font);
        }

        return builder.Build();
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string path, byte[] content)
    {
        using var form = new MultipartFormDataContent { { new ByteArrayContent(content), "bundle_pdf", "bundle.pdf" } };
        return await client.PostAsync(path, form);
    }

    private static async Task AssertGuardedAsync(HttpMethod method, string path, HttpClient reader, HttpClient member, HttpClient anonymous, object? body = null)
    {
        using var forbidden = await Send(reader, method, path, body);
        using var denied = await Send(member, method, path, body);
        using var unauthorized = await Send(anonymous, method, path, body);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private static async Task<HttpResponseMessage> Send(HttpClient client, HttpMethod method, string path, object? body)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body ?? new { }) };
        return await client.SendAsync(request);
    }

    private Task<string> EmployeeNumberAsync(Guid employeeId) =>
        factory.InGlobalScopeAsync(db => db.Set<Employee>().IgnoreQueryFilters().Where(e => e.Id == employeeId).Select(e => e.EmployeeNumber).SingleAsync());
}
