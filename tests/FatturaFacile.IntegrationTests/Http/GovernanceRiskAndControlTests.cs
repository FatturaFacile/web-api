// <copyright file="GovernanceRiskAndControlTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The risk register, controls library and member routes of governance.</summary>
/// <param name="factory">The API factory.</param>
public sealed class GovernanceRiskAndControlTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/governance";

    /// <summary>Risks are numbered, scored and moved through their states under the governance policy.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Risks_AreScoredTransitionedAndDeleted()
    {
        var world = await factory.SeedCatalogWorldAsync("GovRisks");
        var (ownerId, managerEmail) = await factory.AddMemberAsync(world.Tenant, "gov-manager", TenantRoles.Member, "governance.manage");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "gov-member", TenantRoles.Member);
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "gov-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var manager = await factory.CreateBearerClientAsync(managerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var anonymous = factory.CreateClient();
        var body = new { title = "Data loss", category = "it_security", likelihood = 5, impact = 4 };

        using var created = await owner.PostIdempotentAsync(Root + "/risks", body, "gov-risk-000001");
        using var repeated = await owner.PostIdempotentAsync(Root + "/risks", body, "gov-risk-000001");
        var risk = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Root}/risks/{risk.Id()}";
        using var second = await manager.PostJsonAsync(Root + "/risks", new { title = "Fraud", category = "financial", likelihood = 1, impact = 2 });
        using var forbidden = await member.PostJsonAsync(Root + "/risks", body);
        using var invalid = await owner.PostJsonAsync(Root + "/risks", new { title = " ", category = "other", likelihood = 6, impact = 0, residual_impact = 1 });
        using var strangerOwner = await owner.PostJsonAsync(Root + "/risks", new { title = "X", category = "legal", likelihood = 1, impact = 1, owner_id = Guid.NewGuid() });
        using var residual = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { residual_likelihood = 5, residual_impact = 5 });
        using var noOwner = await owner.PostJsonAsync(path + "/transition", new { status = "assessed" });
        using var owned = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { owner_id = ownerId });
        using var unknownStatus = await owner.PostJsonAsync(path + "/transition", new { status = "nope" });
        using var notAllowed = await owner.PostJsonAsync(path + "/transition", new { status = "treating" });
        using var assessed = await owner.PostJsonAsync(path + "/transition", new { status = "assessed" });
        using var noControl = await owner.PostJsonAsync(path + "/transition", new { status = "treating" });
        using var unapproved = await manager.PostJsonAsync(path + "/transition", new { status = "accepted", notes = "Within appetite" });
        using var noNotes = await owner.PostJsonAsync(path + "/transition", new { status = "accepted" });
        using var control = await owner.PostJsonAsync(Root + "/controls", new { title = "Backups", control_type = "preventive", frequency = "daily", status = "active" });
        var controlId = (await control.DataAsync(HttpStatusCode.Created)).Id();
        using var badLink = await owner.PutAsJsonAsync(new Uri(path + "/controls", UriKind.Relative), new { control_ids = new[] { Guid.NewGuid() } });
        using var linked = await owner.PutAsJsonAsync(new Uri(path + "/controls", UriKind.Relative), new { control_ids = new[] { controlId } });
        using var treating = await owner.PostJsonAsync(path + "/transition", new { status = "treating" });
        using var accepted = await owner.PostJsonAsync(path + "/transition", new { status = "accepted", notes = "Within appetite" });
        using var shown = await member.GetAtAsync(path);
        using var byRisk = await member.GetAtAsync($"{Root}/controls?risk_id={risk.Id()}");
        using var critical = await member.GetAtAsync(Root + "/risks?rating=critical&search=data&category=it_security&status=accepted");
        using var overdue = await member.GetAtAsync(Root + "/risks?review_overdue=1");
        using var all = await member.GetAtAsync(Root + "/risks");
        using var hidden = await foreign.GetAtAsync(path);
        using var hiddenList = await foreign.GetAtAsync(Root + "/risks");
        using var closed = await owner.PostJsonAsync(path + "/transition", new { status = "closed" });
        using var locked = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { title = "Late" });
        using var memberDelete = await member.DeleteAtAsync(path);
        using var deleted = await owner.DeleteAtAsync(path);
        using var gone = await owner.GetAtAsync(path);
        using var third = await owner.PostJsonAsync(Root + "/risks", body);
        using var unauthenticated = await anonymous.GetAsync(new Uri(Root + "/risks", UriKind.Relative));
        var liveLinks = await factory.InGlobalScopeAsync(ctx => ctx.GovRiskControls.IgnoreQueryFilters().CountAsync(l => l.RiskId == Guid.Parse(risk.Id()) && l.DeletedAt == null));

        Assert.EndsWith("-0001", risk.GetProperty("code").GetString(), StringComparison.Ordinal);
        Assert.Equal(20, risk.GetProperty("inherent_score").GetInt32());
        Assert.Equal("critical", risk.GetProperty("inherent_rating").GetString());
        Assert.Equal(HttpStatusCode.Created, repeated.StatusCode);
        Assert.EndsWith("-0002", (await second.DataAsync(HttpStatusCode.Created)).GetProperty("code").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strangerOwner.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, residual.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noOwner.StatusCode);
        Assert.Equal(HttpStatusCode.OK, owned.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAllowed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, assessed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noControl.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unapproved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noNotes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLink.StatusCode);
        Assert.Equal(1, (await linked.DataAsync()).GetProperty("controls").GetArrayLength());
        Assert.Equal("mitigate", (await treating.DataAsync()).GetProperty("treatment").GetString());
        Assert.Equal(20, (await accepted.DataAsync()).GetProperty("residual_score").GetInt32());
        Assert.Equal("accepted", (await shown.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(controlId, (await byRisk.DataAsync()).EnumerateArray().Single().Id());
        Assert.Equal(1, (await critical.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await overdue.DataAsync()).GetArrayLength());
        Assert.Equal(2, (await all.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(0, (await hiddenList.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.EndsWith("-0003", (await third.DataAsync(HttpStatusCode.Created)).GetProperty("code").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(0, liveLinks);
    }

    /// <summary>Controls follow their states, are tested when active and raise findings that protect the risk.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Controls_AreTestedAndRaiseFindings()
    {
        var world = await factory.SeedCatalogWorldAsync("GovControls");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "gov-member", TenantRoles.Member);
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "gov-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        using var created = await owner.PostJsonAsync(Root + "/controls", new { title = "Reconciliation", control_type = "detective", frequency = "monthly", owner_id = world.Owner });
        var control = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Root}/controls/{control.Id()}";
        using var draftTest = await owner.PostJsonAsync(path + "/tests", new { tested_on = today, result = "pass" });
        using var invalid = await owner.PostJsonAsync(Root + "/controls", new { title = string.Empty, control_type = "x", frequency = "y", status = "z" });
        using var forbidden = await member.PostJsonAsync(Root + "/controls", new { title = "T", control_type = "detective", frequency = "monthly" });
        using var activated = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { status = "active", frequency = "annual", description = "d" });
        using var backToDraft = await owner.PutAsJsonAsync(new Uri(path, UriKind.Relative), new { status = "draft" });
        using var future = await owner.PostJsonAsync(path + "/tests", new { tested_on = today.AddDays(1), result = "pass" });
        using var tooMany = await owner.PostJsonAsync(path + "/tests", new { tested_on = today, result = "pass", sample_size = 1, exceptions_found = 2 });
        using var noDocument = await owner.PostJsonAsync(path + "/tests", new { tested_on = today, result = "pass", evidence_document_ids = new[] { Guid.NewGuid() } });
        using var memberTest = await member.PostJsonAsync(path + "/tests", new { tested_on = today, result = "pass" });
        using var failed = await owner.PostIdempotentAsync(path + "/tests", new { tested_on = today, result = "fail", sample_size = 10, exceptions_found = 2, raise_finding = true }, "gov-test-000001");
        var run = await failed.DataAsync(HttpStatusCode.Created);
        using var older = await owner.PostJsonAsync(path + "/tests", new { tested_on = today.AddDays(-10), result = "pass", raise_finding = true });
        using var tests = await member.GetAtAsync(path + "/tests");
        using var shown = await member.GetAtAsync(path);
        using var listed = await member.GetAtAsync(Root + "/controls?status=active&control_type=detective&frequency=annual&search=recon&owner_id=" + world.Owner);
        using var overdue = await member.GetAtAsync(Root + "/controls?test_overdue=true");
        using var hidden = await foreign.GetAtAsync(path);
        using var hiddenTests = await foreign.GetAtAsync(path + "/tests");
        using var members = await member.GetAtAsync(Root + "/members");
        var finding = await factory.InGlobalScopeAsync(ctx => ctx.GovFindings.IgnoreQueryFilters().SingleAsync(f => f.TenantId == world.Tenant));
        using var risk = await owner.PostJsonAsync(Root + "/risks", new { title = "Error", category = "financial", likelihood = 2, impact = 2 });
        var riskId = (await risk.DataAsync(HttpStatusCode.Created)).Id();
        _ = await factory.InGlobalScopeAsync(ctx => ctx.GovFindings.IgnoreQueryFilters().Where(f => f.Id == finding.Id)
            .ExecuteUpdateAsync(set => set.SetProperty(f => f.RiskId, Guid.Parse(riskId))));
        using var blocked = await owner.DeleteAtAsync($"{Root}/risks/{riskId}");

        Assert.Equal("draft", control.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, draftTest.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(today.AddMonths(12).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), (await activated.DataAsync()).GetProperty("next_test_due_date").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backToDraft.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDocument.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberTest.StatusCode);
        Assert.Equal(finding.Id.ToString(), run.GetProperty("finding_id").GetString());
        Assert.Equal("high", finding.Severity);
        Assert.Equal(HttpStatusCode.Created, older.StatusCode);
        Assert.Equal(2, (await tests.DataAsync()).GetArrayLength());
        var latest = await shown.DataAsync();
        Assert.Equal("fail", latest.GetProperty("last_test_result").GetString());
        Assert.Equal(today.AddDays(30).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), latest.GetProperty("next_test_due_date").GetString());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await overdue.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenTests.StatusCode);
        Assert.Contains((await members.DataAsync()).EnumerateArray(), m => string.Equals(m.Id(), world.Owner.ToString(), StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
    }
}
