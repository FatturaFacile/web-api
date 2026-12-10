// <copyright file="QuoteCpqApprovalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuoteCpqApprovalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Quotes = CpqTestSupport.Quotes;

    [Fact]
    public async Task Approvals_ShowTheLevelsTheQuoteNeedsAndHideTheFiguresFromRolesWithoutCosts()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqApprovalsShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var full = await owner.GetAtAsync($"{Quotes}/{quote}/approvals");
        using var limited = await reader.GetAtAsync($"{Quotes}/{quote}/approvals");
        var data = (await full.ReadJsonAsync()).GetProperty("data");
        var evaluation = data.GetProperty("evaluation");
        var breach = Assert.Single(evaluation.GetProperty("breaches").EnumerateArray());
        var hidden = (await limited.ReadJsonAsync()).GetProperty("data").GetProperty("evaluation");

        Assert.Equal(HttpStatusCode.OK, full.StatusCode);
        Assert.Equal(1, evaluation.GetProperty("required_level").GetInt32());
        Assert.Equal("sales_manager", breach.GetProperty("role").GetString());
        Assert.Equal(["max_line_discount_percent", "max_global_discount_percent"], breach.GetProperty("triggers").EnumerateArray().Select(t => t.GetProperty("type").GetString()));
        Assert.Equal(30m, breach.GetProperty("triggers")[0].GetProperty("actual").AsDecimal());
        Assert.Equal(70m, evaluation.GetProperty("figures").GetProperty("net_total").AsDecimal());
        Assert.False(data.GetProperty("cleared").GetBoolean());
        Assert.Equal(0, data.GetProperty("requests").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, limited.StatusCode);
        Assert.Equal(1, hidden.GetProperty("required_level").GetInt32());
        Assert.True(!hidden.TryGetProperty("figures", out var figures) || figures.ValueKind == JsonValueKind.Null);
    }

    [Fact]
    public async Task Submit_OpensTheRequestsAndMovesTheQuoteToPendingApproval()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqSubmit", levels: 2);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var submit = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });
        using var again = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });
        using var list = await owner.GetAtAsync($"{Quotes}/{quote}/approvals");
        var opened = (await submit.ReadJsonAsync()).GetProperty("data");
        var requests = (await list.ReadJsonAsync()).GetProperty("data").GetProperty("requests");

        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal([1, 2], opened.EnumerateArray().Select(r => r.GetProperty("level").GetInt32()));
        Assert.Equal(["sales_manager", "admin"], opened.EnumerateArray().Select(r => r.GetProperty("required_role").GetString()));
        Assert.All(opened.EnumerateArray(), r => Assert.Equal("pending", r.GetProperty("status").GetString()));
        Assert.Equal(quote, opened[0].GetProperty("quote_id").GetString());
        Assert.Equal("max_line_discount_percent", opened[0].GetProperty("triggers")[0].GetProperty("type").GetString());
        Assert.Equal("pending_approval", await StatusOfAsync(owner, quote));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(2, requests.GetArrayLength());
    }

    [Fact]
    public async Task Submit_LeavesAQuoteWithinStandardTermsAsItIs()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqSubmitClean");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.CreateAsync(CpqTestSupport.Tiers, CpqTestSupport.TierBody(1, maxLine: 10m));
        var quote = (await owner.CreateQuoteAsync(contact)).Id();

        using var submit = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });

        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(0, (await submit.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("draft", await StatusOfAsync(owner, quote));
    }

    [Fact]
    public async Task Submit_IsRefusedForLockedAndNotSubmittableQuotes()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqSubmitRefused");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var approved = await owner.CreateDiscountedQuoteAsync(await factory.AddContactAsync(world.Tenant, "Other"));
        var accepted = await owner.CreateDiscountedQuoteAsync(await factory.AddContactAsync(world.Tenant, "Third"));
        _ = await factory.ChangeQuoteAsync(approved, q => q.Approve(approvedBy: null, DateTime.UtcNow));
        _ = await factory.ChangeQuoteAsync(accepted, q => q.Accept(DateTime.UtcNow));

        using var notSubmittable = await owner.PostAsJsonAsync($"{Quotes}/{approved}/approvals/submit", new { });
        using var locked = await owner.PostAsJsonAsync($"{Quotes}/{accepted}/approvals/submit", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notSubmittable.StatusCode);
        Assert.True((await notSubmittable.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.Forbidden, locked.StatusCode);
        Assert.Equal("draft", await StatusOfAsync(owner, quote));
    }

    [Fact]
    public async Task Approve_DecidesTheLevelsInOrderAndTheLastOneApprovesTheQuote()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqApprove", levels: 2);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, managerEmail) = await factory.AddMemberAsync(world.Tenant, "mgr", "sales_manager", "invoicing.read", "invoicing.write");
        using var manager = await factory.CreateBearerClientAsync(managerEmail);
        using var submit = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });

        using var byManager = await manager.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { });
        using var managerAgain = await manager.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { });
        var statusBetween = await StatusOfAsync(owner, quote);
        using var byOwner = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { });
        using var list = await owner.GetAtAsync($"{Quotes}/{quote}/approvals");
        var first = (await byManager.ReadJsonAsync()).GetProperty("data");
        var data = (await list.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.Equal((1, "approved"), (first.GetProperty("level").GetInt32(), first.GetProperty("status").GetString()));
        Assert.Equal(JsonValueKind.String, first.GetProperty("approved_by").ValueKind);
        Assert.Equal(JsonValueKind.String, first.GetProperty("decided_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, managerAgain.StatusCode);
        Assert.True((await managerAgain.ReadJsonAsync()).HasError("quote"));
        Assert.Equal("pending_approval", statusBetween);
        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Equal("approved", await StatusOfAsync(owner, quote));
        Assert.True(data.GetProperty("cleared").GetBoolean());
        Assert.All(data.GetProperty("requests").EnumerateArray(), r => Assert.Equal("approved", r.GetProperty("status").GetString()));
    }

    [Fact]
    public async Task Approve_IsRefusedWhenNothingIsPendingOrTheReasonIsTooLong()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqApproveNothing");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var nothing = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { });
        using var tooLong = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { rejection_reason = new string('x', 2001) });
        using var typed = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { rejection_reason = 5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.True((await nothing.ReadJsonAsync()).HasError("quote"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("rejection_reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    [Fact]
    public async Task Approve_ARoleDecidesOnlyTheLevelOfItsRole()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqApproveRole");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var (_, managerEmail) = await factory.AddMemberAsync(world.Tenant, "mgr", "sales_manager", "invoicing.read", "invoicing.write");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var manager = await factory.CreateBearerClientAsync(managerEmail);
        _ = await owner.CreateAsync(CpqTestSupport.Tiers, CpqTestSupport.TierBody(1, "Director", "admin", maxLine: 10m));
        var quote = await owner.CreateDiscountedQuoteAsync(contact);
        using var submit = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });

        using var refused = await manager.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { });
        using var rejected = await manager.PostAsJsonAsync($"{Quotes}/{quote}/approvals/reject", new { rejection_reason = "No" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.True((await refused.ReadJsonAsync()).HasError("quote"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.Equal("pending_approval", await StatusOfAsync(owner, quote));
    }

    [Fact]
    public async Task Reject_RejectsTheQuoteAndClosesTheOtherPendingLevels()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqReject", levels: 2);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var submit = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });

        using var reject = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/reject", new { rejection_reason = "Too cheap" });
        using var list = await owner.GetAtAsync($"{Quotes}/{quote}/approvals");
        var decided = (await reject.ReadJsonAsync()).GetProperty("data");
        var data = (await list.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
        Assert.Equal(("rejected", "Too cheap", 1), (decided.GetProperty("status").GetString(), decided.GetProperty("rejection_reason").GetString(), decided.GetProperty("level").GetInt32()));
        Assert.Equal(JsonValueKind.String, decided.GetProperty("rejected_by").ValueKind);
        Assert.All(data.GetProperty("requests").EnumerateArray(), r => Assert.Equal("rejected", r.GetProperty("status").GetString()));
        Assert.False(data.GetProperty("cleared").GetBoolean());
        Assert.Equal("rejected", await StatusOfAsync(owner, quote));
    }

    [Fact]
    public async Task Reject_RequiresAReasonOfAtMost2000Characters()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqRejectInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var submit = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });
        var path = $"{Quotes}/{quote}/approvals/reject";

        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var blank = await owner.PostAsJsonAsync(path, new { rejection_reason = " " });
        using var tooLong = await owner.PostAsJsonAsync(path, new { rejection_reason = new string('x', 2001) });
        using var typed = await owner.PostAsJsonAsync(path, new { rejection_reason = 7 });

        foreach (var response in new[] { empty, blank, tooLong, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("rejection_reason"));
        }

        Assert.Equal("pending_approval", await StatusOfAsync(owner, quote));
    }

    [Fact]
    public async Task Decisions_AreRefusedToRolesThatCannotApproveAndToTheReadOnly()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqDecideRole");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "rep", TenantRoles.Member, "invoicing.read", "invoicing.write");
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var submit = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });

        using var memberApprove = await member.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { });
        using var memberReject = await member.PostAsJsonAsync($"{Quotes}/{quote}/approvals/reject", new { rejection_reason = "No" });
        using var readerApprove = await reader.PostAsJsonAsync($"{Quotes}/{quote}/approvals/approve", new { });
        using var readerSubmit = await reader.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });
        using var memberSubmit = await member.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });

        Assert.Equal(HttpStatusCode.Forbidden, memberApprove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReject.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerApprove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSubmit.StatusCode);
        Assert.Equal(HttpStatusCode.OK, memberSubmit.StatusCode);
        Assert.Equal("pending_approval", await StatusOfAsync(owner, quote));
    }

    [Fact]
    public async Task Routes_AreGuardedByAuthenticationModuleAndTenant()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqApprovalsGuard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var other = await factory.SeedCatalogWorldAsync("CpqApprovalsOther");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var unknown = Guid.CreateVersion7();

        foreach (var action in new[] { "submit", "approve", "reject" })
        {
            var path = $"{Quotes}/{quote}/approvals/{action}";
            using var unauthenticated = await anonymous.PostAsJsonAsync(path, new { rejection_reason = "x" });
            using var blocked = await denied.PostAsJsonAsync(path, new { rejection_reason = "x" });
            using var foreign = await intruder.PostAsJsonAsync(path, new { rejection_reason = "x" });
            using var missing = await owner.PostAsJsonAsync($"{Quotes}/{unknown}/approvals/{action}", new { rejection_reason = "x" });

            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        using var unauthenticatedList = await anonymous.GetAtAsync($"{Quotes}/{quote}/approvals");
        using var blockedList = await denied.GetAtAsync($"{Quotes}/{quote}/approvals");
        using var foreignList = await intruder.GetAtAsync($"{Quotes}/{quote}/approvals");
        using var missingList = await owner.GetAtAsync($"{Quotes}/{unknown}/approvals");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticatedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, blockedList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingList.StatusCode);
    }

    [Fact]
    public async Task Approve_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var (world, quote) = await DiscountedQuoteAsync("CpqApproveIdem");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var submit = await owner.PostAsJsonAsync($"{Quotes}/{quote}/approvals/submit", new { });
        var key = "approve-" + Guid.NewGuid().ToString("N");

        using var first = await owner.PostIdempotentAsync($"{Quotes}/{quote}/approvals/approve", new { }, key);
        using var replay = await owner.PostIdempotentAsync($"{Quotes}/{quote}/approvals/approve", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal("approved", await StatusOfAsync(owner, quote));
    }

    private static async Task<string> StatusOfAsync(HttpClient client, string quote)
    {
        using var response = await client.GetAtAsync($"{Quotes}/{quote}");
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString()!;
    }

    private async Task<(CatalogWorld World, string Quote)> DiscountedQuoteAsync(string label, int levels = 1)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        for (var level = 1; level <= levels; level++)
        {
            _ = await owner.CreateAsync(CpqTestSupport.Tiers, CpqTestSupport.TierBody(level, "Level " + level.ToString(System.Globalization.CultureInfo.InvariantCulture), level == 1 ? "sales_manager" : "admin", maxLine: 10m));
        }

        return (world, await owner.CreateDiscountedQuoteAsync(contact));
    }
}
