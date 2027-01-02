// <copyright file="ScreenApiRoutesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ScreenApiRoutesTests(IamAccessFactory factory) : IClassFixture<IamAccessFactory>
{
    [Fact]
    public async Task KpiSummary_OfACompanyWithoutInvoicesIsZero()
    {
        var world = await factory.SeedAdminWorldAsync("kpi-summary");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAsync("/api/v1/dashboard/kpi-summary");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("CHF", data.GetProperty("kpis").GetProperty("active_currency").GetString());
        Assert.Equal(0, data.GetProperty("kpis").GetProperty("invoices_count").GetInt32());
        Assert.Equal(world.TenantId, data.GetProperty("tenant").GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task Frontalieri_ListsTheFlaggedMembers()
    {
        var world = await factory.SeedAdminWorldAsync("frontalieri");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var profile = new AttEmployeeProfile { UserId = world.MemberId, IsCrossBorderCommuter = true };
            profile.AssignTenant(world.TenantId);
            _ = ctx.Add(profile);
            return await ctx.SaveChangesAsync();
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await owner.GetAsync("/api/v1/hr/frontalieri");
        using var forbidden = await member.GetAsync("/api/v1/hr/frontalieri");
        var worker = Assert.Single((await response.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.Equal(world.MemberId, worker.GetProperty("user_id").GetGuid());
        Assert.Equal(world.MemberEmail, worker.GetProperty("email").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task WithholdingTaxes_OfASwissCompanyNameTheCanton()
    {
        var world = await factory.SeedAdminWorldAsync("withholding");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAsync("/api/v1/hr/withholding-taxes");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("TI", data.GetProperty("canton").GetString());
        Assert.NotEqual(JsonValueKind.Undefined, data.GetProperty("swiss_withholding_limit").ValueKind);
    }

    [Fact]
    public async Task AutoMatch_ProcessesTheOpenStatementLines()
    {
        var world = await factory.SeedPurchasesWorldAsync("ScreenAutoMatch");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var camt = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(12.50m, "unknown payment"));
        _ = await owner.ImportStatementAsync(camt, "0");

        using var response = await owner.PostAsync("/api/v1/treasury/reconciliation/auto-match", content: null);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, data.GetProperty("processed_transactions").GetInt32());
        Assert.Equal(0, data.GetProperty("matched_invoices").GetInt32());
    }

    [Fact]
    public async Task TenantDocumentQuota_IsSetByThePlatformAdministrator()
    {
        var world = await factory.SeedAdminWorldAsync("quota");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{AdminTestSupport.Base}/tenants/{world.TenantId}/document-quota";

        using var set = await admin.PutAsJsonAsync(path, new { document_quota_points = 25 });
        using var missing = await admin.PutAsJsonAsync(path, new { });
        using var forbidden = await owner.PutAsJsonAsync(path, new { document_quota_points = 1 });
        using var unknown = await admin.PutAsJsonAsync($"{AdminTestSupport.Base}/tenants/{Guid.NewGuid()}/document-quota", new { document_quota_points = 1 });
        using var cleared = await admin.PutAsJsonAsync(path, new { document_quota_points = (int?)null });

        Assert.Equal("25.0", (await set.ReadJsonAsync()).GetProperty("data").GetProperty("limit").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.False((await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("enabled").GetBoolean());
    }
}
