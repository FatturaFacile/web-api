// <copyright file="GovernanceAuditAndFindingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The audits, findings and remediation actions of governance over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class GovernanceAuditAndFindingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Plans = "/api/v1/governance/audit-plans";
    private const string Audits = "/api/v1/governance/audits";
    private const string Findings = "/api/v1/governance/findings";
    private const string Actions = "/api/v1/governance/actions";

    /// <summary>An audit starts under an approved plan and closes once no serious finding is untreated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Audits_FollowTheirFieldworkRules()
    {
        var world = await factory.SeedCatalogWorldAsync("GovAudits");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "gov-member", TenantRoles.Member);
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "gov-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var anonymous = factory.CreateClient();
        var start = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);
        using var planCreated = await owner.PostJsonAsync(Plans, new { year = start.Year, title = "Plan" });
        var planPath = $"{Plans}/{(await planCreated.DataAsync(HttpStatusCode.Created)).Id()}";
        var planId = planPath[(Plans.Length + 1)..];
        var body = new { audit_plan_id = planId, title = "Cash", audit_type = "process", scope = "Cash desk", lead_auditor_id = world.Owner, planned_start = start, planned_end = start.AddDays(30) };

        using var created = await owner.PostIdempotentAsync(Audits, body, "gov-audit-000001");
        using var repeated = await owner.PostIdempotentAsync(Audits, body, "gov-audit-000001");
        var audit = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Audits}/{audit.Id()}";
        using var invalid = await owner.PostJsonAsync(Audits, new { audit_type = "x", planned_start = start, planned_end = start.AddDays(-1) });
        using var forbidden = await member.PostJsonAsync(Audits, body);
        using var stranger = await owner.PostJsonAsync(Audits, new { title = "T", audit_type = "it", scope = "S", lead_auditor_id = Guid.NewGuid(), planned_start = start, planned_end = start });
        using var wrongYear = await owner.PostJsonAsync(Audits, new { audit_plan_id = planId, title = "T", audit_type = "it", scope = "S", lead_auditor_id = world.Owner, planned_start = start.AddYears(1), planned_end = start.AddYears(1) });
        using var inverted = await owner.PutJsonAsync(path, new { planned_end = start.AddDays(-2) });
        using var early = await owner.PostJsonAsync(path + "/transition", new { status = "in_progress" });
        using var earlyFinding = await owner.PostJsonAsync(Findings, new { source = "audit", audit_id = audit.Id(), title = "Gap", severity = "high" });
        using var late = await member.GetAtAsync(Audits + "?late=1&audit_type=process&status=planned&audit_plan_id=" + planId);
        using var approved = await owner.PostJsonAsync(planPath + "/transition", new { status = "approved" });
        using var started = await owner.PostJsonAsync(path + "/transition", new { status = "in_progress" });
        using var lockedTitle = await owner.PutJsonAsync(path, new { title = "Other" });
        using var team = await owner.PutJsonAsync(path, new { team_member_ids = new[] { world.Owner }, conclusion = "Draft" });
        using var raised = await owner.PostJsonAsync(Findings, new { source = "audit", audit_id = audit.Id(), title = "Gap", severity = "high" });
        var findingPath = $"{Findings}/{(await raised.DataAsync(HttpStatusCode.Created)).Id()}";
        using var reporting = await owner.PostJsonAsync(path + "/transition", new { status = "reporting" });
        using var untreated = await owner.PostJsonAsync(path + "/transition", new { status = "closed" });
        using var action = await owner.PostJsonAsync(findingPath + "/actions", new { title = "Fix", owner_id = world.Owner, due_date = start.AddDays(20) });
        using var closed = await owner.PostJsonAsync(path + "/transition", new { status = "closed" });
        using var lockedAudit = await owner.PutJsonAsync(path, new { conclusion = "Late" });
        using var shown = await member.GetAtAsync(path);
        using var hidden = await foreign.GetAtAsync(path);
        using var hiddenList = await foreign.GetAtAsync(Audits);
        using var unauthenticated = await anonymous.GetAsync(new Uri(Audits, UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, repeated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inverted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyFinding.StatusCode);
        Assert.Equal(1, (await late.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("in_progress", (await started.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedTitle.StatusCode);
        Assert.Equal(0, (await team.DataAsync()).GetProperty("team_member_ids").GetArrayLength());
        Assert.Equal("reporting", (await reporting.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, untreated.StatusCode);
        Assert.Equal(HttpStatusCode.Created, action.StatusCode);
        Assert.Equal("closed", (await closed.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedAudit.StatusCode);
        Assert.Equal(1, (await shown.DataAsync()).GetProperty("findings_count").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(0, (await hiddenList.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    /// <summary>A finding follows its actions, which somebody else verifies.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Findings_FollowTheirActions()
    {
        var world = await factory.SeedCatalogWorldAsync("GovFindings");
        var (memberId, memberEmail) = await factory.AddMemberAsync(world.Tenant, "gov-member", TenantRoles.Member);
        var (_, managerEmail) = await factory.AddMemberAsync(world.Tenant, "gov-manager", TenantRoles.Member, "governance.manage");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "gov-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var manager = await factory.CreateBearerClientAsync(managerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var body = new { source = "external", title = "Weak passwords", severity = "critical", owner_id = world.Owner };

        using var created = await manager.PostIdempotentAsync(Findings, body, "gov-finding-000001");
        var finding = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Findings}/{finding.Id()}";
        using var invalid = await owner.PostJsonAsync(Findings, new { source = "audit", severity = "x" });
        using var unknownControl = await owner.PostJsonAsync(Findings, new { source = "control_test", control_id = Guid.NewGuid(), title = "T", severity = "low" });
        using var forbidden = await member.PostJsonAsync(Findings, body);
        using var noAction = await owner.PostJsonAsync(path + "/transition", new { status = "remediation" });
        using var tooLong = await owner.PostJsonAsync(path + "/actions", new { title = "A", owner_id = memberId, due_date = today.AddDays(31) });
        using var past = await owner.PostJsonAsync(path + "/actions", new { title = "A", owner_id = memberId, due_date = today.AddDays(-1) });
        using var raised = await owner.PostIdempotentAsync(path + "/actions", new { title = "Rotate", owner_id = memberId, due_date = today.AddDays(10) }, "gov-action-000001");
        var actionPath = $"{Actions}/{(await raised.DataAsync(HttpStatusCode.Created)).Id()}";
        using var inRemediation = await member.GetAtAsync(path);
        using var mine = await member.GetAtAsync(Actions + "?mine=1&status=open&finding_id=" + finding.Id());
        using var overdue = await member.GetAtAsync(Actions + "?overdue=1");
        using var memberUpdate = await member.PutJsonAsync(actionPath, new { title = "No" });
        using var updated = await manager.PutJsonAsync(actionPath, new { title = "Rotate all", due_date = today.AddDays(20) });
        using var started = await member.PostJsonAsync(actionPath + "/transition", new { status = "in_progress" });
        using var completed = await member.PostJsonAsync(actionPath + "/transition", new { status = "completed", notes = "Done" });
        using var memberVerify = await member.PostJsonAsync(actionPath + "/transition", new { status = "verified" });
        using var rejectedNoNotes = await owner.PostJsonAsync(actionPath + "/transition", new { status = "in_progress" });
        using var verified = await owner.PostJsonAsync(actionPath + "/transition", new { status = "verified" });
        using var lockedAction = await owner.PutJsonAsync(actionPath, new { title = "Late" });
        using var resolved = await member.GetAtAsync(path);
        using var managerClose = await manager.PostJsonAsync(path + "/transition", new { status = "closed", notes = "ok" });
        using var noNotes = await owner.PostJsonAsync(path + "/transition", new { status = "closed" });
        using var closed = await owner.PostJsonAsync(path + "/transition", new { status = "closed", notes = "Checked" });
        using var lockedFinding = await owner.PutJsonAsync(path, new { title = "Late" });
        using var closedAction = await owner.PostJsonAsync(path + "/actions", new { title = "A", owner_id = memberId, due_date = today });
        using var reopened = await owner.PostJsonAsync(path + "/transition", new { status = "open" });
        using var edited = await owner.PutJsonAsync(path, new { severity = "low", recommendation = "r" });
        using var own = await owner.PostJsonAsync(path + "/actions", new { title = "Self", owner_id = world.Owner, due_date = today });
        var ownPath = $"{Actions}/{(await own.DataAsync(HttpStatusCode.Created)).Id()}";
        using var ownDone = await owner.PostJsonAsync(ownPath + "/transition", new { status = "completed" });
        using var selfVerify = await owner.PostJsonAsync(ownPath + "/transition", new { status = "verified" });
        using var noReason = await owner.PostJsonAsync(path + "/transition", new { status = "risk_accepted" });
        using var managerAccept = await manager.PostJsonAsync(path + "/transition", new { status = "risk_accepted", notes = "n" });
        using var accepted = await owner.PostJsonAsync(path + "/transition", new { status = "risk_accepted", notes = "Tolerated" });
        using var cancelled = await member.GetAtAsync(ownPath);
        using var listed = await member.GetAtAsync(Findings + "?status=risk_accepted&severity=low&source=external&owner_id=" + world.Owner + "&search=password");
        using var open = await member.GetAtAsync(Findings + "?open=1&overdue=1");
        using var hidden = await foreign.GetAtAsync(path);
        using var hiddenAction = await foreign.GetAtAsync(actionPath);
        using var hiddenList = await foreign.GetAtAsync(Actions);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownControl.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAction.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, past.StatusCode);
        var remediation = await inRemediation.DataAsync();
        Assert.Equal("remediation", remediation.GetProperty("status").GetString());
        Assert.Equal(1, remediation.GetProperty("actions").GetArrayLength());
        Assert.Equal(1, (await mine.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await overdue.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, memberUpdate.StatusCode);
        Assert.Equal("Rotate all", (await updated.DataAsync()).GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        Assert.Equal("completed", (await completed.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, memberVerify.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectedNoNotes.StatusCode);
        Assert.Equal("verified", (await verified.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedAction.StatusCode);
        Assert.Equal("resolved", (await resolved.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, managerClose.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noNotes.StatusCode);
        Assert.Equal("closed", (await closed.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedFinding.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closedAction.StatusCode);
        Assert.Equal("open", (await reopened.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("low", (await edited.DataAsync()).GetProperty("severity").GetString());
        Assert.Equal(HttpStatusCode.OK, ownDone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, selfVerify.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, managerAccept.StatusCode);
        Assert.Equal("risk_accepted", (await accepted.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("cancelled", (await cancelled.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await open.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenAction.StatusCode);
        Assert.Equal(0, (await hiddenList.DataAsync()).GetArrayLength());
    }
}
