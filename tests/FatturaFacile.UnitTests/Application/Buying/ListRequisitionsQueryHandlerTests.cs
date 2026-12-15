// <copyright file="ListRequisitionsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class ListRequisitionsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task List_ReturnsTheNewestFirstWithTheirLines()
    {
        var older = Requisition("Older", created: "2026-11-01");
        var newer = Requisition("Newer", created: "2026-11-20");
        _ = _harness.AddRequisitionLine(newer, "Chairs");

        var page = await ListAsync(new ListRequisitionsQuery(GridRequest.Default));

        Assert.Equal([newer.Id, older.Id], page.Items.Select(r => r.Id));
        Assert.Equal(("Chairs", 0), (page.Items[0].Lines![0].Description, page.Items[1].Lines!.Count));
        Assert.Equal(2, page.Total);
    }

    [Fact]
    public async Task List_PagesTheResult()
    {
        _ = Requisition("A", created: "2026-11-01");
        var second = Requisition("B", created: "2026-11-02");
        _ = Requisition("C", created: "2026-11-03");

        var page = await ListAsync(new ListRequisitionsQuery(new GridRequest(page: 2, perPage: 1)));

        Assert.Equal(second.Id, Assert.Single(page.Items).Id);
        Assert.Equal(3, page.Total);
    }

    [Fact]
    public async Task List_ColumnValuesAreReturnedWithoutLines()
    {
        _ = Requisition("A");
        _ = Requisition("B", status: RequisitionStatuses.Approved);

        var result = await _harness.Send(new ListRequisitionsQuery(new GridRequest { ValuesColumn = "status" }));

        Assert.True(result.IsValues);
        Assert.Null(result.Page);
    }

    [Fact]
    public async Task List_FiltersByStatusUrgencyAndRequester()
    {
        var requester = Guid.NewGuid();
        var match = Requisition("Match", status: RequisitionStatuses.Approved, requester: requester, urgency: "high");
        _ = Requisition("Wrong status", requester: requester, urgency: "high");
        _ = Requisition("Wrong urgency", status: RequisitionStatuses.Approved, requester: requester);
        _ = Requisition("Wrong requester", status: RequisitionStatuses.Approved, urgency: "high");

        var page = await ListAsync(new ListRequisitionsQuery(GridRequest.Default, Status: RequisitionStatuses.Approved, Urgency: "high", RequesterId: requester));

        Assert.Equal(match.Id, Assert.Single(page.Items).Id);
    }

    [Fact]
    public async Task List_FiltersByCostCenterOfTheHeaderOrOfALine()
    {
        var center = Guid.NewGuid();
        var byHeader = Requisition("Header", costCenter: center);
        var byLine = Requisition("Line");
        _ = _harness.AddRequisitionLine(byLine, "Chairs", 1m, 1m, l => l.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.FreeText, null, null, null, "PCS", 1m, 1m, center, null)));
        _ = Requisition("Other", costCenter: Guid.NewGuid());

        var page = await ListAsync(new ListRequisitionsQuery(GridRequest.Default, CostCenterId: center));

        Assert.Equal(new[] { byHeader.Id, byLine.Id }.Order(), page.Items.Select(r => r.Id).Order());
    }

    [Fact]
    public async Task List_FiltersByProjectOfTheHeaderOrOfALine()
    {
        var project = Guid.NewGuid();
        var byHeader = Requisition("Header");
        byHeader.Revise(new RequisitionHeader("Header", null, null, project, "normal", null, null, "EUR", null));
        var byLine = Requisition("Line");
        _ = _harness.AddRequisitionLine(byLine, "Chairs", 1m, 1m, l => l.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.FreeText, null, null, null, "PCS", 1m, 1m, null, project)));
        _ = Requisition("Other");

        var page = await ListAsync(new ListRequisitionsQuery(GridRequest.Default, ProjectId: project));

        Assert.Equal(new[] { byHeader.Id, byLine.Id }.Order(), page.Items.Select(r => r.Id).Order());
    }

    [Fact]
    public async Task List_FiltersByTheCreationDays()
    {
        _ = Requisition("Early", created: "2026-10-31");
        var inside = Requisition("Inside", created: "2026-11-15");
        var lastDay = Requisition("Last day", created: "2026-11-30");
        _ = Requisition("Late", created: "2026-12-01");

        var page = await ListAsync(new ListRequisitionsQuery(GridRequest.Default, DateFrom: new DateOnly(2026, 11, 1), DateTo: new DateOnly(2026, 11, 30)));

        Assert.Equal([lastDay.Id, inside.Id], page.Items.Select(r => r.Id));
    }

    [Fact]
    public async Task List_SearchesTheNumberTheTitleTheJustificationAndTheLines()
    {
        var byNumber = Requisition("One");
        var byTitle = Requisition("Standing DESK");
        var byJustification = Requisition("Three");
        byJustification.Revise(new RequisitionHeader("Three", null, null, null, "normal", null, "Replace the desk", "EUR", null));
        var byLine = Requisition("Four");
        _ = _harness.AddRequisitionLine(byLine, "Ergonomic Desk chair");
        _ = Requisition("Nothing");

        var byText = await ListAsync(new ListRequisitionsQuery(GridRequest.Default, Search: " desk "));
        var number = await ListAsync(new ListRequisitionsQuery(GridRequest.Default, Search: byNumber.RequisitionNumber));

        Assert.Equal(new[] { byTitle.Id, byJustification.Id, byLine.Id }.Order(), byText.Items.Select(r => r.Id).Order());
        Assert.Equal(byNumber.Id, Assert.Single(number.Items).Id);
    }

    [Fact]
    public async Task List_PendingForTheCallerKeepsWhatTheCallerCanDecideNow()
    {
        var admin = _harness.ActAs(TenantRoles.Admin);
        _ = Pending(admin, 10m);
        var decidable = Pending(Guid.NewGuid(), 10m);
        _ = Pending(Guid.NewGuid(), 20000m, level: 3);
        var decided = Pending(Guid.NewGuid(), 2000m, level: 2);
        decided.StampCreated(_harness.Now, by: null);
        var log = new RequisitionApprovalLog(decided.Id, 1, RequisitionApprovalLog.Approved, "web", _harness.Now);
        log.SetDetails(admin, null, null, null, null);
        _harness.Repository<RequisitionApprovalLog>().Items.Add(log);
        _ = Requisition("Draft");

        var page = await ListAsync(new ListRequisitionsQuery(GridRequest.Default, PendingForCaller: true));

        Assert.Equal(decidable.Id, Assert.Single(page.Items).Id);
    }

    [Fact]
    public async Task List_PendingForTheCallerWithoutAMembershipIsEmpty()
    {
        _ = Pending(Guid.NewGuid(), 10m);

        var page = await ListAsync(new ListRequisitionsQuery(GridRequest.Default, PendingForCaller: true));

        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListRequisitionsQuery, GridResult<RequisitionDto>>().Handle(null!, CancellationToken.None));

    private PurchaseRequisition Requisition(string title, string created = "2026-11-10", string status = RequisitionStatuses.Draft, Guid? requester = null, string urgency = "normal", Guid? costCenter = null)
    {
        var requisition = _harness.AddRequisition(requester, status, costCenter: costCenter);
        requisition.Revise(new RequisitionHeader(title, null, costCenter, null, urgency, new DateOnly(2026, 12, 20), null, "EUR", null));
        requisition.StampCreated(DateTime.SpecifyKind(DateTime.Parse(created, System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc), by: null);
        return requisition;
    }

    private PurchaseRequisition Pending(Guid requester, decimal total, int level = 1)
    {
        var requisition = _harness.AddRequisition(requester);
        _ = _harness.AddRequisitionLine(requisition, "Chairs", 1m, total);
        _harness.StartApproval(requisition);
        requisition.AdvanceTo(level);
        return requisition;
    }

    private async Task<GridPagedResult<RequisitionDto>> ListAsync(ListRequisitionsQuery query) =>
        (await _harness.Send(query)).Page!;
}
