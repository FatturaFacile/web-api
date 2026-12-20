// <copyright file="ItalianPayrollSelfTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The payslips of the employee of the caller over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ItalianPayrollSelfTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ItalianPayrollTestSupport.Root + "/my-payslips";

    /// <summary>The employee lists the payslips handed over, the newest first, and opens them.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task MyPayslips_AreListed_AndOpened()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPaySelf");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var employee = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Rossi");
        var colleague = await factory.SeedEmployeeAsync(world.Tenant, "Luca", "Bianchi");
        await factory.LinkEmployeeAsync(employee, world.Owner);
        var march = await factory.SeedPeriodAsync(world.Tenant, 2026, 3);
        var february = await factory.SeedPeriodAsync(world.Tenant, 2026, 2);
        var open = await factory.SeedPeriodAsync(world.Tenant, 2026, 4);
        var latest = await factory.SeedDistributionAsync(world.Tenant, march, employee, "PAYSLIP-MARCH", cu: "CU-2025", net: 1500.5m);
        var earlier = await factory.SeedDistributionAsync(world.Tenant, february, employee, "PAYSLIP-FEBRUARY", cu: null, net: 1400m);
        _ = await factory.SeedDistributionAsync(world.Tenant, open, employee, cedolino: null, cu: null, net: 10m);
        var theirs = await factory.SeedDistributionAsync(world.Tenant, march, colleague, "PAYSLIP-THEIRS", cu: null);

        using var listed = await owner.GetAsync(Root);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var payslip = await owner.PostAsJsonAsync($"{Root}/{latest}/open", new { document_kind = "cedolino", biometric_confirmed = true });
        using var certification = await owner.PostAsJsonAsync($"{Root}/{latest}/open", new { document_kind = "cu" });
        using var again = await owner.PostAsJsonAsync($"{Root}/{latest}/open", new { document_kind = "cedolino" });
        using var noCertification = await owner.PostAsJsonAsync($"{Root}/{earlier}/open", new { document_kind = "cu" });
        using var foreign = await owner.PostAsJsonAsync($"{Root}/{theirs}/open", new { document_kind = "cedolino" });
        using var after = await owner.GetAsync(Root);
        var audits = await factory.AuditsAsync(world.Tenant);
        var stored = (await factory.DistributionsAsync(march)).Single(d => d.Id == latest);

        Assert.Equal(2, rows.Length);
        Assert.Equal(latest.ToString(), rows[0].GetProperty("id").GetString());
        Assert.Equal(march.ToString(), rows[0].GetProperty("payroll_period_id").GetString());
        Assert.Equal(3, rows[0].GetProperty("month").GetInt32());
        Assert.Equal("1500.50", rows[0].GetProperty("net_amount").GetString());
        Assert.True(rows[0].GetProperty("has_cedolino").GetBoolean());
        Assert.True(rows[0].GetProperty("has_cu").GetBoolean());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, rows[0].GetProperty("viewed_at").ValueKind);
        Assert.False(rows[1].GetProperty("has_cu").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, payslip.StatusCode);
        Assert.Equal("application/pdf", payslip.Content.Headers.ContentType?.MediaType);
        Assert.Equal("cedolino-2026-03.pdf", payslip.Content.Headers.ContentDisposition?.FileNameStar ?? payslip.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal("PAYSLIP-MARCH", Encoding.UTF8.GetString(await payslip.Content.ReadAsByteArrayAsync()));
        Assert.Equal("CU-2025", Encoding.UTF8.GetString(await certification.Content.ReadAsByteArrayAsync()));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noCertification.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(3, audits.Count);
        Assert.Single(audits, a => a.BiometricConfirmed);
        Assert.All(audits, a => Assert.Equal(latest, a.DistributionId));
        Assert.Contains(audits, a => string.Equals(a.DocumentKind, "cu", StringComparison.Ordinal));
        Assert.NotNull(stored.ViewedByEmployeeAt);
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, (await after.ReadJsonAsync()).GetProperty("data")[0].GetProperty("viewed_at").ValueKind);
    }

    /// <summary>A payslip whose file is gone, a bad body, a user without an employee record and strangers are refused.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task MyPayslips_RefuseBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPaySelfErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var employee = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Rossi");
        var period = await factory.SeedPeriodAsync(world.Tenant, 2026, 3);
        var lost = await factory.SeedDistributionAsync(world.Tenant, period, employee, ItalianPayrollTestSupport.LostFile, cu: null);

        using var noEmployeeList = await owner.GetAsync(Root);
        using var noEmployeeOpen = await owner.PostAsJsonAsync($"{Root}/{lost}/open", new { document_kind = "cedolino" });
        await factory.LinkEmployeeAsync(employee, world.Owner);
        using var gone = await owner.PostAsJsonAsync($"{Root}/{lost}/open", new { document_kind = "cedolino" });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/open", new { document_kind = "cedolino" });
        using var empty = await owner.PostAsJsonAsync($"{Root}/{lost}/open", new { });
        using var invalid = await owner.PostAsJsonAsync($"{Root}/{lost}/open", new { document_kind = "other" });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{lost}/open", new { document_kind = "cedolino", biometric_confirmed = "maybe" });
        using var memberList = await member.GetAsync(Root);
        using var unauthorized = await anonymous.GetAsync(Root);
        using var unauthorizedOpen = await anonymous.PostAsJsonAsync($"{Root}/{lost}/open", new { document_kind = "cedolino" });

        Assert.Equal(HttpStatusCode.Forbidden, noEmployeeList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noEmployeeOpen.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("document_kind"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True((await typed.ReadJsonAsync()).HasError("biometric_confirmed"));
        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorizedOpen.StatusCode);
        Assert.Empty(await factory.AuditsAsync(world.Tenant));
    }
}
