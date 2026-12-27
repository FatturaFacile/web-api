// <copyright file="GovernancePlanAndObligationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The audit plan and compliance calendar routes of governance.</summary>
/// <param name="factory">The API factory.</param>
public sealed class GovernancePlanAndObligationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Plans = "/api/v1/governance/audit-plans";
    private const string Obligations = "/api/v1/governance/obligations";

    /// <summary>A plan is unique per year, approved with an audit and closed when its audits are finished.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuditPlans_AreApprovedAndClosedUnderTheirRules()
    {
        var world = await factory.SeedCatalogWorldAsync("GovPlans");
        var (_, managerEmail) = await factory.AddMemberAsync(world.Tenant, "gov-manager", TenantRoles.Member, "governance.manage");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "gov-member", TenantRoles.Member);
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "gov-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var manager = await factory.CreateBearerClientAsync(managerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var anonymous = factory.CreateClient();
        var body = new { year = 2027, title = "Plan 2027" };

        using var created = await manager.PostIdempotentAsync(Plans, body, "gov-plan-000001");
        using var repeated = await manager.PostIdempotentAsync(Plans, body, "gov-plan-000001");
        var plan = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Plans}/{plan.Id()}";
        using var duplicate = await owner.PostJsonAsync(Plans, body);
        using var invalid = await owner.PostJsonAsync(Plans, new { year = 1999, title = " " });
        using var forbidden = await member.PostJsonAsync(Plans, body);
        using var updated = await owner.PutJsonAsync(path, new { title = "Revised", description = "d" });
        using var noAudit = await owner.PostJsonAsync(path + "/transition", new { status = "approved" });
        using var unapprover = await manager.PostJsonAsync(path + "/transition", new { status = "approved" });
        using var unknown = await owner.PostJsonAsync(path + "/transition", new { status = "nope" });
        var audit = new GovAudit
        {
            AuditPlanId = Guid.Parse(plan.Id()),
            Code = "AUD-2027-0001",
            Title = "Cash",
            AuditType = "process",
            Scope = "Cash desk",
            LeadAuditorId = world.Owner,
            PlannedStart = new DateOnly(2027, 3, 1),
            PlannedEnd = new DateOnly(2027, 3, 31),
        };
        audit.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            _ = ctx.GovAudits.Add(audit);
            return await ctx.SaveChangesAsync();
        });
        using var yearLocked = await owner.PutJsonAsync(path, new { year = 2028 });
        using var approved = await owner.PostJsonAsync(path + "/transition", new { status = "approved" });
        using var unfinished = await owner.PostJsonAsync(path + "/transition", new { status = "closed" });
        _ = await factory.InGlobalScopeAsync(ctx => ctx.GovAudits.IgnoreQueryFilters().Where(a => a.Id == audit.Id)
            .ExecuteUpdateAsync(set => set.SetProperty(a => a.Status, GovAuditStatuses.Cancelled)));
        using var shown = await member.GetAtAsync(path);
        using var closed = await owner.PostJsonAsync(path + "/transition", new { status = "closed" });
        using var locked = await owner.PutJsonAsync(path, new { title = "Late" });
        using var listed = await member.GetAtAsync(Plans + "?status=closed");
        using var hidden = await foreign.GetAtAsync(path);
        using var hiddenList = await foreign.GetAtAsync(Plans);
        using var unauthenticated = await anonymous.GetAsync(new Uri(Plans, UriKind.Relative));

        Assert.Equal("draft", plan.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Created, repeated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("Revised", (await updated.DataAsync()).GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAudit.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unapprover.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, yearLocked.StatusCode);
        Assert.Equal("approved", (await approved.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unfinished.StatusCode);
        var detail = await shown.DataAsync();
        Assert.Equal(1, detail.GetProperty("audits_count").GetInt32());
        Assert.Equal("AUD-2027-0001", detail.GetProperty("audits").EnumerateArray().Single().GetProperty("code").GetString());
        Assert.Equal("closed", (await closed.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(0, (await hiddenList.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    /// <summary>Obligations are filtered, completed on their recurrence, cancelled and seeded once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Obligations_AreCompletedAndSeeded()
    {
        var world = await factory.SeedCatalogWorldAsync("GovObligations");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "gov-member", TenantRoles.Member);
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "gov-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var body = new { framework = "gdpr", jurisdiction = "EU", title = "Register review", recurrence = "annual", due_date = today.AddDays(-1) };

        using var created = await owner.PostIdempotentAsync(Obligations, body, "gov-obligation-000001");
        var obligation = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Obligations}/{obligation.Id()}";
        using var single = await owner.PostJsonAsync(Obligations, new { framework = "other", jurisdiction = "CH", title = "Once", recurrence = "once", due_date = today.AddDays(5), owner_id = world.Owner });
        var oncePath = $"{Obligations}/{(await single.DataAsync(HttpStatusCode.Created)).Id()}";
        using var invalid = await owner.PostJsonAsync(Obligations, new { framework = "x", jurisdiction = "x", recurrence = "x", reminder_days = 400 });
        using var stranger = await owner.PostJsonAsync(Obligations, new { framework = "gdpr", jurisdiction = "EU", title = "T", recurrence = "once", due_date = today, owner_id = Guid.NewGuid() });
        using var noDocument = await owner.PutJsonAsync(path, new { evidence_document_id = Guid.NewGuid() });
        using var forbidden = await member.PostJsonAsync(Obligations, body);
        using var overdue = await member.GetAtAsync(Obligations + "?overdue=1&framework=gdpr&jurisdiction=EU&status=pending&search=register");
        using var dueSoon = await member.GetAtAsync(Obligations + "?due_within_days=10&owner_id=" + world.Owner);
        using var started = await owner.PostJsonAsync(path + "/transition", new { status = "in_progress" });
        using var future = await owner.PostJsonAsync(path + "/complete", new { completed_on = today.AddDays(1) });
        using var completed = await owner.PostIdempotentAsync(path + "/complete", new { notes = "Done" }, "gov-complete-000001");
        using var updated = await owner.PutJsonAsync(path, new { title = "Register", reminder_days = 10 });
        using var onceDone = await owner.PostAsync(new Uri(oncePath + "/complete", UriKind.Relative), content: null);
        using var again = await owner.PostJsonAsync(oncePath + "/complete", new { });
        using var doneLocked = await owner.PutJsonAsync(oncePath, new { title = "Late" });
        using var cancelDone = await owner.PostJsonAsync(oncePath + "/transition", new { status = "cancelled" });
        using var badSeed = await owner.PostJsonAsync(Obligations + "/seed-templates", new { frameworks = new[] { "other" } });
        using var seeded = await owner.PostJsonAsync(Obligations + "/seed-templates", new { frameworks = new[] { "gdpr" }, first_due_date = today.AddDays(10) });
        using var reseeded = await owner.PostJsonAsync(Obligations + "/seed-templates", new { frameworks = new[] { "gdpr" } });
        using var templates = await member.GetAtAsync(Obligations + "/templates");
        using var shown = await member.GetAtAsync(path);
        using var hidden = await foreign.GetAtAsync(path);
        using var hiddenList = await foreign.GetAtAsync(Obligations);

        Assert.True(obligation.GetProperty("is_overdue").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDocument.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(1, (await overdue.DataAsync()).GetArrayLength());
        Assert.True((await dueSoon.DataAsync()).EnumerateArray().Single().GetProperty("is_due_soon").GetBoolean());
        Assert.Equal("in_progress", (await started.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        var rolled = await completed.DataAsync();
        Assert.Equal("pending", rolled.GetProperty("status").GetString());
        Assert.Equal(today.AddDays(-1).AddMonths(12).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), rolled.GetProperty("due_date").GetString());
        Assert.Equal(10, (await updated.DataAsync()).GetProperty("reminder_days").GetInt32());
        Assert.Equal("completed", (await onceDone.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, doneLocked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelDone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSeed.StatusCode);
        Assert.Equal(6, (await seeded.DataAsync()).GetProperty("created").GetInt32());
        Assert.Equal(6, (await reseeded.DataAsync()).GetProperty("skipped").GetInt32());
        Assert.Equal(6, (await templates.DataAsync()).EnumerateArray().Count(t => t.GetProperty("already_seeded").GetBoolean()));
        Assert.Equal("Register", (await shown.DataAsync()).GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(0, (await hiddenList.DataAsync()).GetArrayLength());
    }
}
