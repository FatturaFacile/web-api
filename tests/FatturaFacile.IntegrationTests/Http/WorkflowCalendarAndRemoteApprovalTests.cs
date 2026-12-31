// <copyright file="WorkflowCalendarAndRemoteApprovalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Workflows.Remote;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Business calendars, single-use approval links, the SLA report and the approval evidence.</summary>
/// <param name="factory">The API host.</param>
public sealed class WorkflowCalendarAndRemoteApprovalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/workflows";

    [Fact]
    public async Task Calendars_KeepOneDefault_AndTheirHolidays()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfcCalendar");
        var other = await factory.SeedPurchasesWorldAsync("WfcCalendarOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var forbidden = await member.PostJsonAsync($"{Root}/calendars", new { name = "Office" });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var invalid = await owner.PostJsonAsync($"{Root}/calendars", new { timezone = "Nowhere/City", work_hours_start = "18:00", work_hours_end = "08:00" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var first = await owner.PostJsonAsync($"{Root}/calendars", new { name = "Office", is_default = true });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var calendar = await DataAsync(first);
        Assert.Equal("Europe/Rome", calendar.GetProperty("timezone").GetString());
        Assert.Equal("08:30", calendar.GetProperty("work_hours_start").GetString());
        var id = calendar.Id();
        using var second = await owner.PostJsonAsync($"{Root}/calendars", new { name = "Warehouse", is_default = true, work_saturday = true });
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        using var updated = await owner.PutAsJsonAsync($"{Root}/calendars/{id}", new { name = "Head office" });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        using var missing = await owner.PutAsJsonAsync($"{Root}/calendars/{Guid.NewGuid()}", new { name = "Nope" });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var holiday = new { holiday_date = "2027-03-19", name = "St. Joseph" };
        using var added = await owner.PostJsonAsync($"{Root}/calendars/{id}/holidays", holiday);
        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        var holidayId = (await DataAsync(added)).Id();
        using var again = await owner.PostJsonAsync($"{Root}/calendars/{id}/holidays", holiday with { name = "Office closed" });
        Assert.Equal(holidayId, (await DataAsync(again)).Id());
        using var hidden = await stranger.GetAtAsync($"{Root}/calendars/{id}/holidays");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        using var seeded = await owner.PostJsonAsync($"{Root}/calendars/{id}/seed-holidays", new { country = "CH", year = 2027, canton = "TI" });
        Assert.Equal(HttpStatusCode.OK, seeded.StatusCode);
        Assert.True((await DataAsync(seeded)).GetProperty("written").GetInt32() > 8);
        using var badSeed = await owner.PostJsonAsync($"{Root}/calendars/{id}/seed-holidays", new { country = "FR", year = 1900 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSeed.StatusCode);
        using var removed = await owner.DeleteAtAsync($"{Root}/calendars/{id}/holidays/{holidayId}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var gone = await owner.DeleteAtAsync($"{Root}/calendars/{id}/holidays/{holidayId}");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        using var listed = await member.GetAtAsync($"{Root}/calendars/{id}/holidays?year=2027");
        Assert.DoesNotContain((await DataAsync(listed)).EnumerateArray(), h => string.Equals(h.Id(), holidayId, StringComparison.Ordinal));

        using var calendars = await member.GetAtAsync($"{Root}/calendars");
        var rows = (await DataAsync(calendars)).EnumerateArray().ToList();
        Assert.Equal("Warehouse", rows[0].GetProperty("name").GetString());
        Assert.False(rows[1].GetProperty("is_default").GetBoolean());
        Assert.True(rows[1].GetProperty("holidays_count").GetInt32() > 0);
    }

    [Fact]
    public async Task Links_DecideOnce_AndNeverWithoutConfirmation()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfcLink");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, requesterEmail) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await factory.CreateBearerClientAsync(requesterEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        _ = await owner.RegisterDeviceAsync("dev-wfc-link");
        var (instance, step) = await StartedAsync(owner, requester, world, "PO_LINK");

        // The approver has a device, so an approve and a reject link were issued.
        var issued = await factory.InGlobalScopeAsync(db => db.Set<WorkflowApprovalToken>().IgnoreQueryFilters().CountAsync(t => t.WorkflowInstanceStepId == step));
        Assert.Equal(2, issued);

        var secret = await IssueAsync(world, step, reauth: false);
        using var shown = await anonymous.GetAtAsync($"{Root}/remote-approval/{secret}");
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("approve", (await DataAsync(shown)).GetProperty("action").GetString());
        using var wrongAction = await anonymous.GetAtAsync($"{Root}/remote-approval/{secret}?action=reject");
        Assert.Equal(HttpStatusCode.Forbidden, wrongAction.StatusCode);
        using var unknown = await anonymous.GetAtAsync($"{Root}/remote-approval/{WorkflowApprovalSecrets.Generate()}");
        Assert.Equal(HttpStatusCode.Gone, unknown.StatusCode);
        using var unconfirmed = await anonymous.PostJsonAsync($"{Root}/remote-approval/{secret}/confirm", new { action = "approve" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfirmed.StatusCode);

        using var confirmed = await anonymous.PostJsonAsync($"{Root}/remote-approval/{secret}/confirm", new { action = "approve", confirm = true });
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        Assert.Equal("approved", (await DataAsync(confirmed)).GetProperty("status").GetString());
        using var replay = await anonymous.PostJsonAsync($"{Root}/remote-approval", new { token = secret, action = "approve", confirm = true });
        Assert.Equal(HttpStatusCode.Gone, replay.StatusCode);

        using var timeline = await owner.GetAtAsync($"{Root}/instances/{instance}/timeline");
        Assert.Contains((await DataAsync(timeline)).EnumerateArray(), e => string.Equals(e.GetProperty("channel").GetString(), "push", StringComparison.Ordinal));
        using var evidence = await owner.GetAtAsync($"{Root}/instances/{instance}/evidence");
        Assert.Equal(HttpStatusCode.OK, evidence.StatusCode);
        Assert.Equal("application/pdf", evidence.Content.Headers.ContentType?.MediaType);

        using var report = await owner.GetAtAsync($"{Root}/sla-report");
        Assert.Equal(1, (await DataAsync(report)).GetProperty("totals").GetProperty("decided_on_time").GetInt32());
        using var refused = await requester.GetAtAsync($"{Root}/sla-report");
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        using var tooLong = await owner.GetAtAsync($"{Root}/sla-report?from=2020-01-01&to=2026-01-01");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        foreach (var format in new[] { "xlsx", "pdf" })
        {
            using var export = await owner.GetAtAsync($"{Root}/sla-report/export?format={format}");
            Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        }

        using var badFormat = await owner.GetAtAsync($"{Root}/sla-report/export?format=csv");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
    }

    [Fact]
    public async Task Links_AskForThePasswordOnLargeAmounts_AndLockAfterFiveFailures()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfcReauth");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, requesterEmail) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await factory.CreateBearerClientAsync(requesterEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (_, step) = await StartedAsync(owner, requester, world, "PO_REAUTH");
        var body = new { action = "approve", confirm = true, password = "wrong-password" };

        var secret = await IssueAsync(world, step, reauth: true);
        using var signedOut = await anonymous.PostJsonAsync($"{Root}/remote-approval/{secret}/confirm", body);
        Assert.Equal(HttpStatusCode.Forbidden, signedOut.StatusCode);
        using var someoneElse = await requester.GetAtAsync($"{Root}/remote-approval/{secret}");
        Assert.Equal(HttpStatusCode.Forbidden, someoneElse.StatusCode);
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var wrong = await owner.PostJsonAsync($"{Root}/remote-approval/{secret}/confirm", body);
            Assert.Equal(HttpStatusCode.Forbidden, wrong.StatusCode);
        }

        using var locked = await owner.PostJsonAsync($"{Root}/remote-approval/{secret}/confirm", body with { password = TestData.Password });
        Assert.Equal(HttpStatusCode.Gone, locked.StatusCode);

        var fresh = await IssueAsync(world, step, reauth: true);
        using var proven = await owner.PostJsonAsync($"{Root}/remote-approval/{fresh}/confirm", body with { password = TestData.Password });
        Assert.Equal(HttpStatusCode.OK, proven.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<(string Instance, Guid Step)> StartedAsync(HttpClient owner, HttpClient requester, PurchasesWorld world, string code)
    {
        using var defined = await owner.PostJsonAsync($"{Root}/definitions", new
        {
            code,
            name = "Order approval",
            target_entity_type = "purchase_order",
            publish = true,
            nodes = new object[]
            {
                new { node_key = "start", name = "Start", node_type = "start" },
                new { node_key = "manager", name = "Manager", node_type = "approval", assignee_type = "direct_user", assignee_id = world.Owner.ToString() },
                new { node_key = "end", name = "End", node_type = "end" },
            },
            transitions = new[]
            {
                new { from = "start", to = "manager", action_trigger = "start" },
                new { from = "manager", to = "end", action_trigger = "approved" },
            },
        });
        Assert.Equal(HttpStatusCode.Created, defined.StatusCode);
        var order = (await owner.CreatePurchaseOrderAsync(world.Supplier)).Id();
        using var started = await requester.PostJsonAsync($"{Root}/instances", new { workflow_code = code, approvable_type = "purchase_order", approvable_id = order });
        Assert.Equal(HttpStatusCode.Created, started.StatusCode);
        var instance = await DataAsync(started);
        return (instance.Id(), Guid.Parse(instance.GetProperty("steps")[0].Id()));
    }

    private async Task<string> IssueAsync(PurchasesWorld world, Guid step, bool reauth)
    {
        var secret = WorkflowApprovalSecrets.Generate();
        var token = new WorkflowApprovalToken
        {
            WorkflowInstanceStepId = step,
            TokenHash = WorkflowApprovalSecrets.Hash(secret),
            ActionType = WorkflowRemoteActions.Approve,
            AuthorizedUserId = world.Owner,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            RequiresReauth = reauth,
        };
        token.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            _ = db.Add(token);
            return await db.SaveChangesAsync();
        });
        return secret;
    }
}
