// <copyright file="PayrollPayslipPortalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The delivery of the payslips and the anonymous route that opens them over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollPayslipPortalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root;

    /// <summary>A delivered payslip is opened with its token and the birth date; wrong dates lock the link, a new delivery replaces it and it expires.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Payslip_IsOpened_WithTokenAndBirthDate()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollPortal");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var cleo = await factory.SeedEmployeeAsync(world.Tenant, "Cleo", "Neri");
        await factory.SeedProfileAsync(world.Tenant, anna, p => p.BirthDate = new DateOnly(1990, 5, 17));
        await factory.SeedProfileAsync(world.Tenant, cleo, p => p.BirthDate = new DateOnly(1985, 1, 2));
        var run = await factory.SeedRunAsync(world.Tenant, (2026, 3), PayrollRunStatuses.Final, (anna, 5_000m, 500m, 4_500m), (ben, 4_000m, 400m, 3_600m), (cleo, 3_000m, 300m, 2_700m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var delivered = await owner.PostAsync($"{Root}/payroll/runs/{run}/deliver-payslips", content: null);
        var deliveries = (await delivered.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var annaToken = TokenOf(deliveries, anna);
        var benToken = TokenOf(deliveries, ben);
        var cleoToken = TokenOf(deliveries, cleo);
        var stored = await factory.InGlobalScopeAsync(async db => await db.Set<PayrollPayslipLink>().IgnoreQueryFilters().Select(l => l.TokenHash).ToListAsync());

        Assert.Equal(HttpStatusCode.OK, delivered.StatusCode);
        Assert.Equal(3, stored.Count);
        Assert.DoesNotContain(annaToken, stored);
        Assert.All(stored, hash => Assert.Equal(64, hash.Length));

        using var opened = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{annaToken}", new { birth_date = "1990-05-17" });
        var payslip = (await opened.ReadJsonAsync()).GetProperty("data");
        using var wrongDate = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{annaToken}", new { birth_date = "1990-05-18" });
        using var openedAgain = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{annaToken}", new { birth_date = "1990-05-17" });
        using var noProfile = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{benToken}", new { birth_date = "1990-05-17" });
        using var unknownToken = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/not-a-token", new { birth_date = "1990-05-17" });
        using var noDate = await anonymous.PostAsync($"{Root}/portal/payslips/{annaToken}", content: null);
        using var badDate = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{annaToken}", new { birth_date = "17/05/1990" });

        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);
        Assert.Equal(anna.ToString(), payslip.GetProperty("employee_id").GetString());
        Assert.Equal("5000.00", payslip.GetProperty("gross_salary").GetString());
        Assert.Equal(HttpStatusCode.NotFound, wrongDate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, openedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noProfile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownToken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDate.StatusCode);
        Assert.True((await noDate.ReadJsonAsync()).HasError("birth_date"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var wrong = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{cleoToken}", new { birth_date = "2000-01-01" });
            Assert.Equal(HttpStatusCode.NotFound, wrong.StatusCode);
        }

        using var locked = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{cleoToken}", new { birth_date = "1985-01-02" });
        Assert.Equal(HttpStatusCode.NotFound, locked.StatusCode);

        using var redelivered = await owner.PostAsync($"{Root}/payroll/runs/{run}/deliver-payslips", content: null);
        var newToken = TokenOf((await redelivered.ReadJsonAsync()).GetProperty("data").EnumerateArray(), anna);
        using var oldLink = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{annaToken}", new { birth_date = "1990-05-17" });
        using var newLink = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{newToken}", new { birth_date = "1990-05-17" });
        Assert.NotEqual(annaToken, newToken);
        Assert.Equal(HttpStatusCode.NotFound, oldLink.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLink.StatusCode);

        _ = await factory.InGlobalScopeAsync(async db =>
        {
            foreach (var link in await db.Set<PayrollPayslipLink>().IgnoreQueryFilters().ToListAsync())
            {
                link.ExpiresAt = DateTime.UtcNow.AddDays(-1);
            }

            _ = await db.SaveChangesAsync();
            return true;
        });
        using var expired = await anonymous.PostAsJsonAsync($"{Root}/portal/payslips/{newToken}", new { birth_date = "1990-05-17" });
        Assert.Equal(HttpStatusCode.NotFound, expired.StatusCode);
    }

    /// <summary>A payslip of an employee without a work e-mail gets no link.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Delivery_WithoutEmail_GetsNoLink()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollPortalNoEmail");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        await factory.UpdateEmployeeAsync(anna, e => e.WorkEmail = string.Empty);
        var run = await factory.SeedRunAsync(world.Tenant, (2026, 3), PayrollRunStatuses.Final, (anna, 5_000m, 500m, 4_500m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delivered = await owner.PostAsync($"{Root}/payroll/runs/{run}/deliver-payslips", content: null);
        var delivery = (await delivered.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();

        Assert.Equal("no_email", delivery.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, delivery.GetProperty("portal_token").ValueKind);
    }

    private static string TokenOf(IEnumerable<JsonElement> deliveries, Guid employee) =>
        deliveries.Single(d => string.Equals(d.GetProperty("employee_id").GetString(), employee.ToString(), StringComparison.Ordinal)).GetProperty("portal_token").GetString()!;
}
