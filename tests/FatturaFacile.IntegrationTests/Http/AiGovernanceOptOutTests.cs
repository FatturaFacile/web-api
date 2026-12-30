// <copyright file="AiGovernanceOptOutTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiGovernanceOptOutTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiGovernanceTestSupport.Root;

    public static TheoryData<string, string> AllEndpoints { get; } = new()
    {
        { "GET", "/opt-outs" },
        { "POST", "/opt-outs" },
        { "GET", "/opt-outs/status" },
        { "DELETE", "/opt-outs/00000000-0000-0000-0000-000000000001" },
        { "GET", "/me/opt-out" },
        { "PUT", "/me/opt-out" },
    };

    public static TheoryData<string, string> ManagementEndpoints { get; } = new()
    {
        { "GET", "/opt-outs" },
        { "POST", "/opt-outs" },
        { "DELETE", "/opt-outs/00000000-0000-0000-0000-000000000001" },
    };

    [Theory]
    [MemberData(nameof(AllEndpoints))]
    public async Task EveryEndpoint_RequiresAuthentication(string method, string path)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root + path));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManagementEndpoints))]
    public async Task Management_IsClosedToMembersReadersAndDeniedAdministrators(string method, string path)
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutModules");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govodenied", TenantRoles.Admin, "deny:ai_governance");

        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail, deniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root + path) { Content = JsonContent.Create(new { }) });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            // A read-only role is refused by the tenant context before the module check on every write.
            Assert.Equal(string.Equals(email, world.ReaderEmail, StringComparison.Ordinal) && !string.Equals(method, "GET", StringComparison.OrdinalIgnoreCase) ? "read_only_access" : "module_access_denied", await response.ProblemCodeAsync());
        }
    }

    [Fact]
    public async Task SelfService_IsOpenToMembersAndReadersButNotToAUserWhoseAccessWasDenied()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutSelf");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govoselfdenied", TenantRoles.Admin, "deny:ai_governance_self");

        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var status = await client.GetAtAsync(Root + "/opt-outs/status");
            using var mine = await client.GetAtAsync(Root + "/me/opt-out");
            Assert.Equal(HttpStatusCode.OK, status.StatusCode);
            Assert.Equal(HttpStatusCode.OK, mine.StatusCode);
        }

        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var refused = await denied.GetAtAsync(Root + "/me/opt-out");
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal("module_access_denied", await refused.ProblemCodeAsync());
    }

    [Fact]
    public async Task AReadOnlyGrantListsTheObjectionsButCannotRegisterOrWithdrawThem()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutViewer");
        var (_, viewerEmail) = await factory.AddMemberAsync(world.Tenant, "viewer", TenantRoles.Member, "ai_governance.view");
        var (memberId, _) = await factory.AddMemberAsync(world.Tenant, "subject", TenantRoles.Member);
        var existing = await factory.AddOptOutAsync(world.Tenant, OptOutSubjectTypes.User, memberId);
        using var viewer = await factory.CreateBearerClientAsync(viewerEmail);

        using var list = await viewer.GetAtAsync(Root + "/opt-outs");
        using var create = await viewer.PostAsJsonAsync(Root + "/opt-outs", new { subject_type = "user", subject_id = memberId });
        using var revoke = await viewer.DeleteAtAsync(Root + "/opt-outs/" + existing);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, revoke.StatusCode);
    }

    [Fact]
    public async Task Index_ListsOnlyTheObjectionsOfTheCompanyAndFiltersThem()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutIndex");
        var (userId, _) = await factory.AddMemberAsync(world.Tenant, "listed", TenantRoles.Member);
        var customer = await factory.AddContactAsync(world.Tenant, "Listed customer");
        var foreignCustomer = await factory.AddContactAsync(world.Foreign, "Foreign customer");
        _ = await factory.AddOptOutAsync(world.Tenant, OptOutSubjectTypes.User, userId);
        _ = await factory.AddOptOutAsync(world.Tenant, OptOutSubjectTypes.Customer, customer, o => _ = o.Revoke(DateTime.UtcNow, null));
        _ = await factory.AddOptOutAsync(world.Foreign, OptOutSubjectTypes.Customer, foreignCustomer);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await owner.GetAtAsync(Root + "/opt-outs");
        using var users = await owner.GetAtAsync(Root + "/opt-outs?subject_type=user");
        using var bySubject = await owner.GetAtAsync(Root + "/opt-outs?subject_id=" + customer);
        using var active = await owner.GetAtAsync(Root + "/opt-outs?active=true");
        using var revoked = await owner.GetAtAsync(Root + "/opt-outs?active=false");

        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var userRows = (await users.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, userRows.GetArrayLength());
        Assert.Equal(userId, userRows[0].GetProperty("subject_id").GetGuid());
        Assert.Equal("customer", (await bySubject.ReadJsonAsync()).GetProperty("data")[0].GetProperty("subject_type").GetString());
        Assert.Equal(1, (await active.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var revokedRows = (await revoked.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, revokedRows.GetArrayLength());
        Assert.False(revokedRows[0].GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Index_SupportsPaginationAndSorting()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutGrid");
        for (var i = 0; i < 3; i++)
        {
            _ = await factory.AddOptOutAsync(world.Tenant, OptOutSubjectTypes.User, Guid.NewGuid(), o => o.OptedOutAt = DateTime.UtcNow.AddMinutes(-i));
        }

        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var page = await owner.GetAtAsync(Root + "/opt-outs?per_page=2&page=1");
        using var next = await owner.GetAtAsync(Root + "/opt-outs?per_page=2&page=2");

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(2, (await page.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await next.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Index_RejectsFiltersThatCannotBeRead()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutFilters");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/opt-outs?subject_type=robot&subject_id=nope&active=maybe");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["active", "subject_id", "subject_type"], await response.ErrorFieldsAsync());
    }

    [Fact]
    public async Task Store_RegistersAnObjectionForEveryKindOfSubject()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutStore");
        var (userId, _) = await factory.AddMemberAsync(world.Tenant, "subjectuser", TenantRoles.Member);
        var (employeeId, _) = await factory.AddMemberAsync(world.Tenant, "subjectemployee", TenantRoles.Member);
        var customer = await factory.AddContactAsync(world.Tenant, "Objecting customer");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "GOV-SUP-1", "Objecting supplier");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var (type, id) in new[] { ("user", userId), ("employee", employeeId), ("customer", customer), ("supplier", supplier) })
        {
            using var response = await owner.PostAsJsonAsync(Root + "/opt-outs", new { subject_type = type, subject_id = id, reason = "Asked by e-mail" });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var data = (await response.ReadJsonAsync()).GetProperty("data");
            Assert.Equal(type, data.GetProperty("subject_type").GetString());
            Assert.Equal(id, data.GetProperty("subject_id").GetGuid());
            Assert.Equal("Asked by e-mail", data.GetProperty("reason").GetString());
            Assert.True(data.GetProperty("is_active").GetBoolean());
        }

        Assert.Equal(4, await factory.CountActiveOptOutsAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_ReturnsTheActiveObjectionWhenTheSubjectAlreadyObjected()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutTwice");
        var customer = await factory.AddContactAsync(world.Tenant, "Twice customer");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { subject_type = "customer", subject_id = customer };

        using var first = await owner.PostAsJsonAsync(Root + "/opt-outs", body);
        using var second = await owner.PostAsJsonAsync(Root + "/opt-outs", body);

        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid(),
            (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
        Assert.Equal(1, await factory.CountActiveOptOutsAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_RejectsASubjectThatDoesNotBelongToTheCompany()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutForeign");
        var foreignCustomer = await factory.AddContactAsync(world.Foreign, "Foreign customer");
        var (foreignUser, _) = await factory.AddMemberAsync(world.Foreign, "foreignsubject", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var customer = await owner.PostAsJsonAsync(Root + "/opt-outs", new { subject_type = "customer", subject_id = foreignCustomer });
        using var user = await owner.PostAsJsonAsync(Root + "/opt-outs", new { subject_type = "user", subject_id = foreignUser });
        using var unknown = await owner.PostAsJsonAsync(Root + "/opt-outs", new { subject_type = "supplier", subject_id = Guid.NewGuid() });

        foreach (var response in new[] { customer, user, unknown })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal("subject_not_found", await response.ProblemCodeAsync());
        }

        Assert.Equal(0, await factory.CountActiveOptOutsAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_RejectsInvalidInput()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root + "/opt-outs", new { });
        using var wrong = await owner.PostAsJsonAsync(Root + "/opt-outs", new { subject_type = "robot", subject_id = Guid.NewGuid(), reason = new string('x', 501) });
        using var types = await owner.PostAsJsonAsync(Root + "/opt-outs", new { subject_type = 5, subject_id = "not-a-uuid", reason = true });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["subject_id", "subject_type"], await empty.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(["reason", "subject_type"], await wrong.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(["reason", "subject_id", "subject_type"], await types.ErrorFieldsAsync());
    }

    [Fact]
    public async Task Store_HonoursAnIdempotencyKey()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutIdempotency");
        var customer = await factory.AddContactAsync(world.Tenant, "Keyed customer");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { subject_type = "customer", subject_id = customer };

        using var first = await owner.SendWithKeyAsync(HttpMethod.Post, Root + "/opt-outs", body, "gov-optout-1");
        using var second = await owner.SendWithKeyAsync(HttpMethod.Post, Root + "/opt-outs", body, "gov-optout-1");

        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (first.StatusCode, second.StatusCode));
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid(),
            (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
        Assert.Equal(1, await factory.CountActiveOptOutsAsync(world.Tenant));
    }

    [Fact]
    public async Task Destroy_WithdrawsTheObjectionAndKeepsTheFirstWithdrawal()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutDestroy");
        var customer = await factory.AddContactAsync(world.Tenant, "Withdrawing customer");
        var id = await factory.AddOptOutAsync(world.Tenant, OptOutSubjectTypes.Customer, customer);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.DeleteAtAsync(Root + "/opt-outs/" + id);
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        using var second = await owner.DeleteAtAsync(Root + "/opt-outs/" + id);
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.False(firstData.GetProperty("is_active").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, firstData.GetProperty("revoked_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(firstData.GetProperty("revoked_at").GetString(), secondData.GetProperty("revoked_at").GetString());
        Assert.Equal(0, await factory.CountActiveOptOutsAsync(world.Tenant));
    }

    [Fact]
    public async Task Destroy_ReturnsNotFoundForUnknownAndForeignObjections()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutDestroyMissing");
        var foreignCustomer = await factory.AddContactAsync(world.Foreign, "Foreign customer");
        var foreign = await factory.AddOptOutAsync(world.Foreign, OptOutSubjectTypes.Customer, foreignCustomer);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await owner.DeleteAtAsync(Root + "/opt-outs/" + Guid.NewGuid());
        using var stranger = await owner.DeleteAtAsync(Root + "/opt-outs/" + foreign);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(1, await factory.CountActiveOptOutsAsync(world.Foreign));
    }

    [Fact]
    public async Task Status_TellsWhetherTheCallerHasObjected()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutStatus");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await factory.InGlobalScopeAsync(async context => (await context.Users.SingleAsync(u => u.Email == world.MemberEmail)).Id);
        var path = $"{Root}/opt-outs/status?subject_type=user&subject_id={memberId}";

        using var before = await member.GetAtAsync(path);
        using var saved = await member.PutAsJsonAsync(Root + "/me/opt-out", new { opted_out = true });
        using var after = await member.GetAtAsync(path);

        var beforeData = (await before.ReadJsonAsync()).GetProperty("data");
        Assert.False(beforeData.GetProperty("opted_out").GetBoolean());
        Assert.Equal(JsonValueKind.Null, beforeData.GetProperty("opt_out").ValueKind);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var afterData = (await after.ReadJsonAsync()).GetProperty("data");
        Assert.True(afterData.GetProperty("opted_out").GetBoolean());
        Assert.Equal("user", afterData.GetProperty("opt_out").GetProperty("subject_type").GetString());
    }

    [Fact]
    public async Task OwnObjection_CanBeRegisteredShownAndWithdrawnByAMember()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutOwn");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var none = await member.GetAtAsync(Root + "/me/opt-out");
        using var optIn = await member.PutAsJsonAsync(Root + "/me/opt-out", new { opted_out = true, reason = "Privacy" });
        using var again = await member.PutAsJsonAsync(Root + "/me/opt-out", new { opted_out = true });
        using var shown = await member.GetAtAsync(Root + "/me/opt-out");
        using var withdrawn = await member.PutAsJsonAsync(Root + "/me/opt-out", new { opted_out = false });
        using var gone = await member.GetAtAsync(Root + "/me/opt-out");
        using var noop = await member.PutAsJsonAsync(Root + "/me/opt-out", new { opted_out = false });

        Assert.False((await none.ReadJsonAsync()).GetProperty("data").GetProperty("opted_out").GetBoolean());
        var registered = (await optIn.ReadJsonAsync()).GetProperty("data");
        Assert.True(registered.GetProperty("opted_out").GetBoolean());
        Assert.Equal("Privacy", registered.GetProperty("opt_out").GetProperty("reason").GetString());
        Assert.Equal(
            registered.GetProperty("opt_out").GetProperty("id").GetGuid(),
            (await again.ReadJsonAsync()).GetProperty("data").GetProperty("opt_out").GetProperty("id").GetGuid());
        Assert.True((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("opted_out").GetBoolean());
        Assert.False((await withdrawn.ReadJsonAsync()).GetProperty("data").GetProperty("opted_out").GetBoolean());
        Assert.False((await gone.ReadJsonAsync()).GetProperty("data").GetProperty("opted_out").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, noop.StatusCode);
        Assert.Equal(0, await factory.CountActiveOptOutsAsync(world.Tenant));
    }

    [Fact]
    public async Task OwnObjection_RejectsInvalidInput()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutOwnInvalid");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await member.PutAsJsonAsync(Root + "/me/opt-out", new { });
        using var types = await member.PutAsJsonAsync(Root + "/me/opt-out", new { opted_out = "yes", reason = 5 });
        using var tooLong = await member.PutAsJsonAsync(Root + "/me/opt-out", new { opted_out = true, reason = new string('x', 501) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["opted_out"], await empty.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(["opted_out", "reason"], await types.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(["reason"], await tooLong.ErrorFieldsAsync());
    }

    [Fact]
    public async Task OwnObjection_IsIsolatedBetweenUsersAndCompanies()
    {
        var world = await factory.SeedAiWorldAsync("GovOptOutIsolation");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreignOwner = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);

        using var saved = await member.PutAsJsonAsync(Root + "/me/opt-out", new { opted_out = true });
        using var readerView = await reader.GetAtAsync(Root + "/me/opt-out");
        using var foreignList = await foreignOwner.GetAtAsync(Root + "/opt-outs");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.False((await readerView.ReadJsonAsync()).GetProperty("data").GetProperty("opted_out").GetBoolean());
        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }
}
