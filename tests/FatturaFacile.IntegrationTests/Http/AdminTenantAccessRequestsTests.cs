// <copyright file="AdminTenantAccessRequestsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdminTenantAccessRequestsTests(IamAccessFactory factory) : IClassFixture<IamAccessFactory>
{
    private const string Requests = AdminTestSupport.Base + "/tenant-access-requests";

    private static long _taxCounter = 1_000_000_000;

    [Fact]
    public async Task EveryRoute_RequiresAnAuthenticatedPlatformAdministrator()
    {
        var world = await factory.SeedAdminWorldAsync("req-auth");
        var id = await factory.SeedAccessRequestAsync(world.RequesterId, taxId: UniqueTaxId());
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var client in new[] { anonymous, owner })
        {
            var expected = ReferenceEquals(client, anonymous) ? HttpStatusCode.Unauthorized : HttpStatusCode.Forbidden;
            using var list = await client.GetAtAsync(Requests);
            using var approve = await client.PostAsJsonAsync($"{Requests}/{id}/approve", new { });
            using var move = await client.PostAsJsonAsync($"{Requests}/{id}/move", new { tenant_id = world.TenantId });
            using var reject = await client.PostAsJsonAsync($"{Requests}/{id}/reject", new { });
            Assert.Equal(expected, list.StatusCode);
            Assert.Equal(expected, approve.StatusCode);
            Assert.Equal(expected, move.StatusCode);
            Assert.Equal(expected, reject.StatusCode);
        }

        Assert.Equal("pending", await factory.ReadAccessRequestAsync(id, r => r.Status));
    }

    [Fact]
    public async Task Index_ListsThePendingRequestsOfVerifiedUsersWithTheirDetails()
    {
        var world = await factory.SeedAdminWorldAsync("req-list");
        var taxId = UniqueTaxId();
        var visible = await factory.SeedAccessRequestAsync(world.RequesterId, "Visible Srl", taxId, "IT");
        _ = await factory.SeedAccessRequestAsync(world.UnverifiedId, "Hidden Srl", UniqueTaxId(), "IT");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var response = await admin.GetAtAsync($"{Requests}?filter_like[requested_company_name]=Visible&per_page=5");
        var body = await response.ReadJsonAsync();
        using var hidden = await admin.GetAtAsync($"{Requests}?filter_like[requested_company_name]=Hidden");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var row = body.GetProperty("data").EnumerateArray().Single(r => string.Equals(r.Id(), visible.ToString(), StringComparison.Ordinal));
        Assert.Equal("pending", row.GetProperty("status").GetString());
        Assert.Equal(taxId, row.GetProperty("requested_tax_id").GetString());
        Assert.Equal("IT", row.GetProperty("requested_country").GetString());
        Assert.Equal(world.RequesterEmail, row.GetProperty("user").GetProperty("email").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, row.GetProperty("user").GetProperty("email_verified_at").ValueKind);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, row.GetProperty("tenant").ValueKind);
        Assert.Equal(5, body.GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Empty((await hidden.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Index_FiltersByStatusAndSupportsTheGridQuery()
    {
        var world = await factory.SeedAdminWorldAsync("req-status");
        var pending = await factory.SeedAccessRequestAsync(world.RequesterId, $"Pending {world.Suffix}", UniqueTaxId(), "CH");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);
        using var rejectResponse = await admin.PostAsJsonAsync($"{Requests}/{await factory.SeedAccessRequestAsync(world.RequesterId, $"Rejected {world.Suffix}", UniqueTaxId())}/reject", new { reason = "no" });

        using var asPending = await admin.GetAtAsync($"{Requests}?filter_like[requested_company_name]={world.Suffix}&sort_by=requested_company_name&sort_dir=desc");
        using var asRejected = await admin.GetAtAsync($"{Requests}?status=rejected&filter_like[requested_company_name]={world.Suffix}");
        using var values = await admin.GetAtAsync($"{Requests}?filter_like[requested_company_name]={world.Suffix}&grid_values=requested_country");

        var pendingRows = (await asPending.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(pending.ToString(), Assert.Single(pendingRows.EnumerateArray()).Id());
        var rejectedRow = Assert.Single((await asRejected.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal("no", rejectedRow.GetProperty("rejection_reason").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Theory]
    [InlineData("status=weird", "status")]
    [InlineData("per_page=4", "per_page")]
    [InlineData("per_page=101", "per_page")]
    [InlineData("per_page=x", "per_page")]
    public async Task Index_RejectsInvalidParameters(string query, string key)
    {
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var response = await admin.GetAtAsync($"{Requests}?{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(key));
    }

    [Fact]
    public async Task Approve_CreatesTheCompanyMakesTheRequesterOwnerAndNotifiesThem()
    {
        var world = await factory.SeedAdminWorldAsync("req-approve");
        var name = $"Brand New {world.Suffix} Srl";
        var id = await factory.SeedAccessRequestAsync(world.RequesterId, name, UniqueTaxId(), "IT");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var response = await admin.PostAsJsonAsync($"{Requests}/{id}/approve", new { });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = body.GetProperty("data");
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.Equal(name, data.GetProperty("tenant").GetProperty("name").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, data.GetProperty("decided_at").ValueKind);
        var created = await factory.FindTenantByNameAsync(name);
        Assert.NotNull(created);
        var membership = Assert.Single(await factory.MembershipsOfAsync(world.RequesterId));
        Assert.Equal(created.Id, membership.TenantId);
        Assert.Equal("owner", membership.Role);
        Assert.Single(factory.Mailer.To(world.RequesterEmail, AuthMailKind.AccessApproved));
    }

    [Fact]
    public async Task Approve_JoinsAnExistingCompanyWithTheRoleSentAndReplaysWithTheSameKey()
    {
        var world = await factory.SeedAdminWorldAsync("req-join");
        var taxId = UniqueTaxId();
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);
        var first = await factory.SeedAccessRequestAsync(world.RequesterId, "First", taxId, "IT");
        using var created = await admin.PostAsJsonAsync($"{Requests}/{first}/approve", new { role = "admin" });
        var company = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("tenant").Id();
        var second = await factory.SeedAccessRequestAsync(world.MemberId, "Second", taxId, "IT");
        var key = Guid.NewGuid().ToString("N");

        using var joined = await admin.SendIdempotentAsync(HttpMethod.Post, $"{Requests}/{second}/approve", new { }, key);
        using var replay = await admin.SendIdempotentAsync(HttpMethod.Post, $"{Requests}/{second}/approve", new { }, key);

        Assert.Equal(company, (await joined.ReadJsonAsync()).GetProperty("data").GetProperty("tenant").Id());
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal("admin", Assert.Single(await factory.MembershipsOfAsync(world.RequesterId)).Role);
        Assert.Equal("member", Assert.Single(await factory.MembershipsOfAsync(world.MemberId), m => string.Equals(m.TenantId.ToString(), company, StringComparison.Ordinal)).Role);
    }

    [Fact]
    public async Task Move_GivesAccessToTheChosenCompany()
    {
        var world = await factory.SeedAdminWorldAsync("req-move");
        var id = await factory.SeedAccessRequestAsync(world.RequesterId, "Wanted", UniqueTaxId(), "IT");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var response = await admin.PostAsJsonAsync($"{Requests}/{id}/move", new { tenant_id = world.OtherTenantId, role = "accountant" });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(world.OtherTenantId.ToString(), body.GetProperty("data").GetProperty("tenant").Id());
        var membership = Assert.Single(await factory.MembershipsOfAsync(world.RequesterId));
        Assert.Equal(world.OtherTenantId, membership.TenantId);
        Assert.Equal("accountant", membership.Role);
        Assert.Equal(world.OtherTenantId, await factory.ReadAccessRequestAsync(id, r => r.TenantId!.Value));
    }

    [Fact]
    public async Task Move_WithInvalidInput_ReturnsTheErrors()
    {
        var world = await factory.SeedAdminWorldAsync("req-move-422");
        var id = await factory.SeedAccessRequestAsync(world.RequesterId, "Wanted", UniqueTaxId(), "IT");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var missing = await admin.PostAsJsonAsync($"{Requests}/{id}/move", new { });
        using var unknown = await admin.PostAsJsonAsync($"{Requests}/{id}/move", new { tenant_id = Guid.NewGuid() });
        using var badRole = await admin.PostAsJsonAsync($"{Requests}/{id}/move", new { tenant_id = world.TenantId, role = "god" });

        Assert.True((await missing.ReadJsonAsync()).HasError("tenant_id"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("tenant_id"));
        Assert.True((await badRole.ReadJsonAsync()).HasError("role"));
        Assert.Equal("pending", await factory.ReadAccessRequestAsync(id, r => r.Status));
    }

    [Fact]
    public async Task Reject_StoresTheReasonAndNotifiesTheRequester()
    {
        var world = await factory.SeedAdminWorldAsync("req-reject");
        var id = await factory.SeedAccessRequestAsync(world.RequesterId, "Nope", UniqueTaxId(), "IT");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var response = await admin.PostAsJsonAsync($"{Requests}/{id}/reject", new { reason = "Not a customer" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal("Not a customer", data.GetProperty("rejection_reason").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, data.GetProperty("tenant").ValueKind);
        Assert.Empty(await factory.MembershipsOfAsync(world.RequesterId));
        Assert.Single(factory.Mailer.To(world.RequesterEmail, AuthMailKind.AccessRejected));
    }

    [Fact]
    public async Task Decisions_WithInvalidInput_AreRejected()
    {
        var world = await factory.SeedAdminWorldAsync("req-422");
        var id = await factory.SeedAccessRequestAsync(world.RequesterId, "Wanted", UniqueTaxId(), "IT");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var approveTenant = await admin.PostAsJsonAsync($"{Requests}/{id}/approve", new { tenant_id = world.TenantId });
        using var approveRole = await admin.PostAsJsonAsync($"{Requests}/{id}/approve", new { role = "god" });
        using var rejectLong = await admin.PostAsJsonAsync($"{Requests}/{id}/reject", new { reason = new string('x', 501) });
        using var rejectTenant = await admin.PostAsJsonAsync($"{Requests}/{id}/reject", new { tenant_id = world.TenantId });

        Assert.True((await approveTenant.ReadJsonAsync()).HasError("tenant_id"));
        Assert.True((await approveRole.ReadJsonAsync()).HasError("role"));
        Assert.True((await rejectLong.ReadJsonAsync()).HasError("reason"));
        Assert.True((await rejectTenant.ReadJsonAsync()).HasError("tenant_id"));
        Assert.Equal("pending", await factory.ReadAccessRequestAsync(id, r => r.Status));
    }

    [Fact]
    public async Task Decisions_OfUnknownDecidedOrUnverifiedRequests_AreRefused()
    {
        var world = await factory.SeedAdminWorldAsync("req-409");
        var decided = await factory.SeedAccessRequestAsync(world.RequesterId, "Decided", UniqueTaxId(), "IT");
        var unverified = await factory.SeedAccessRequestAsync(world.UnverifiedId, "Unverified", UniqueTaxId(), "IT");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);
        using var first = await admin.PostAsJsonAsync($"{Requests}/{decided}/reject", new { });

        using var again = await admin.PostAsJsonAsync($"{Requests}/{decided}/approve", new { });
        using var notVerified = await admin.PostAsJsonAsync($"{Requests}/{unverified}/approve", new { });
        using var unknown = await admin.PostAsJsonAsync($"{Requests}/{Guid.NewGuid()}/reject", new { });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("access_request_not_decidable", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, notVerified.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("pending", await factory.ReadAccessRequestAsync(unverified, r => r.Status));
    }

    private static string UniqueTaxId() => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"0{Interlocked.Increment(ref _taxCounter)}");
}
