// <copyright file="RebateContributionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The contributions of the rebate agreements: planning, listing, changing and removing them, the lock of the ones already accrued, the
/// validation, the access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RebateContributionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Agreements = "/api/v1/rebates/agreements";
    private const string Contributions = "/api/v1/rebates/contributions";

    [Fact]
    public async Task Store_PlansAContribution_AndTheListOrdersThemByDueDate()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcPlan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await CreateAgreementAsync(client, world.Tenant, "RC-1");

        using var late = await client.PostAsJsonAsync($"{Agreements}/{agreement}/contributions", new { kind = "listing", description = "Listing", amount = 300.555, due_on = "2027-09-01" });
        using var early = await client.PostAsJsonAsync($"{Agreements}/{agreement}/contributions", new { kind = "marketing", description = "Flyer", amount = 10, due_on = "2027-02-01" });
        using var list = await client.GetAtAsync($"{Agreements}/{agreement}/contributions");

        Assert.Equal(HttpStatusCode.Created, late.StatusCode);
        var created = await late.ReportDataAsync();
        Assert.Equal((agreement.ToString(), "listing", "Listing", 300.56m, "2027-09-01", "planned"), (created.GetProperty("agreement_id").GetString(), created.GetProperty("kind").GetString(), created.GetProperty("description").GetString(), created.GetProperty("amount").GetDecimal(), created.GetProperty("due_on").GetString(), created.GetProperty("status").GetString()));
        Assert.Equal(JsonValueKind.Null, created.GetProperty("accrual_id").ValueKind);
        Assert.Equal(HttpStatusCode.Created, early.StatusCode);
        var rows = (await list.ReportDataAsync()).EnumerateArray().Select(c => c.GetProperty("description").GetString()!).ToArray();
        Assert.Equal(["Flyer", "Listing"], rows);
    }

    [Fact]
    public async Task Store_RefusesMissingAndInvalidFields_AndUnknownAgreements()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await CreateAgreementAsync(client, world.Tenant, "RC-2");
        var path = $"{Agreements}/{agreement}/contributions";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var invalid = await client.PostAsJsonAsync(path, new { kind = "gift", description = new string('d', 201), amount = 0, due_on = "2027-02-30" });
        using var big = await client.PostAsJsonAsync(path, new { kind = "listing", description = "Big", amount = 10_000_000_000_000, due_on = "2027-02-01" });
        using var typed = await client.PostAsJsonAsync(path, new { kind = 5, description = "T", amount = "lots", due_on = "2027-02-01" });
        using var unknown = await client.PostAsJsonAsync($"{Agreements}/{Guid.NewGuid()}/contributions", new { kind = "listing", description = "X", amount = 1, due_on = "2027-02-01" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("kind", "description", "amount", "due_on");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("kind", "description", "amount", "due_on");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, big.StatusCode);
        (await big.ReadJsonAsync()).AssertErrors("amount");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("kind", "amount");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndRefusesInvalidValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await CreateAgreementAsync(client, world.Tenant, "RC-3");
        var id = await PlanAsync(client, agreement);

        using var changed = await client.PutAsJsonAsync($"{Contributions}/{id}", new { kind = "co_marketing", description = "Campaign", amount = 99.999, due_on = "2027-12-01" });
        using var untouched = await client.PutAsJsonAsync($"{Contributions}/{id}", new { });
        using var partial = await client.PutAsJsonAsync($"{Contributions}/{id}", new { description = "Renamed" });
        using var invalid = await client.PutAsJsonAsync($"{Contributions}/{id}", new { kind = "gift", description = new string('d', 201), amount = -1, due_on = "never" });
        using var nulls = await client.PutAsJsonAsync($"{Contributions}/{id}", new { kind = (string?)null, description = (string?)null, amount = (decimal?)null, due_on = (string?)null });
        using var unknown = await client.PutAsJsonAsync($"{Contributions}/{Guid.NewGuid()}", new { description = "X" });

        var data = await changed.ReportDataAsync();
        Assert.Equal(("co_marketing", "Campaign", 100m, "2027-12-01"), (data.GetProperty("kind").GetString(), data.GetProperty("description").GetString(), data.GetProperty("amount").GetDecimal(), data.GetProperty("due_on").GetString()));
        Assert.Equal("Campaign", (await untouched.ReportDataAsync()).GetProperty("description").GetString());
        var renamed = await partial.ReportDataAsync();
        Assert.Equal(("Renamed", "co_marketing", 100m), (renamed.GetProperty("description").GetString(), renamed.GetProperty("kind").GetString(), renamed.GetProperty("amount").GetDecimal()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("kind", "description", "amount", "due_on");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("kind", "description", "amount", "due_on");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Destroy_RemovesAPlannedContribution_AndAccruedOnesAreLocked()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await CreateAgreementAsync(client, world.Tenant, "RC-4");
        var planned = await PlanAsync(client, agreement);
        var accrued = await PlanAsync(client, agreement);
        await SetStatusAsync(accrued, RebateContributionStatuses.Accrued);

        using var deleted = await client.DeleteAtAsync($"{Contributions}/{planned}");
        using var again = await client.DeleteAtAsync($"{Contributions}/{planned}");
        using var lockedDelete = await client.DeleteAtAsync($"{Contributions}/{accrued}");
        using var lockedUpdate = await client.PutAsJsonAsync($"{Contributions}/{accrued}", new { description = "Changed" });
        using var list = await client.GetAtAsync($"{Agreements}/{agreement}/contributions");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedDelete.StatusCode);
        (await lockedDelete.ReadJsonAsync()).AssertErrors("contribution");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedUpdate.StatusCode);
        (await lockedUpdate.ReadJsonAsync()).AssertErrors("contribution");
        var rows = (await list.ReportDataAsync()).EnumerateArray().ToArray();
        Assert.Equal((1, "accrued"), (rows.Length, rows[0].GetProperty("status").GetString()));
    }

    [Fact]
    public async Task Contributions_AreIsolatedBetweenCompanies_AndNeedAccessToTheRebatesModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcAccess");
        var other = await factory.SeedInvoicingWorldAsync("RcAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "RcDenied", TenantRoles.Member, "deny:rebates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var agreement = await CreateAgreementAsync(client, world.Tenant, "RC-5");
        var id = await PlanAsync(client, agreement);
        var path = $"{Agreements}/{agreement}/contributions";
        var body = new { kind = "listing", description = "X", amount = 1, due_on = "2027-02-01" };

        using var crossList = await foreign.GetAtAsync(path);
        using var crossStore = await foreign.PostAsJsonAsync(path, body);
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Contributions}/{id}", new { description = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Contributions}/{id}");
        using var deniedList = await denied.GetAtAsync(path);
        using var readerList = await reader.GetAtAsync(path);
        using var readerStore = await reader.PostAsJsonAsync(path, body);
        using var readerUpdate = await reader.PutAsJsonAsync($"{Contributions}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Contributions}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, crossList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossStore.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> PlanAsync(HttpClient client, Guid agreement)
    {
        using var response = await client.PostAsJsonAsync($"{Agreements}/{agreement}/contributions", new { kind = "marketing", description = "Flyer", amount = 10, due_on = "2027-02-01" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private async Task<Guid> CreateAgreementAsync(HttpClient client, Guid tenant, string code)
    {
        var contact = await factory.AddContactAsync(tenant, "Supplier " + code, "supplier");
        using var response = await client.PostAsJsonAsync(Agreements, new { code, name = code, direction = "purchase", contact_id = contact, starts_on = "2027-01-01", ends_on = "2027-12-31", rebate_type = "marketing_contribution" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private Task SetStatusAsync(Guid contribution, string status) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<RebateContribution>().IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == contribution);
            ctx.Entry(row!).Property(c => c.Status).CurrentValue = status;
            return await ctx.SaveChangesAsync();
        });
}
