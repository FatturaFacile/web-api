// <copyright file="ListBillingPlansQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.BillingPlanHarness;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class ListBillingPlansQueryHandlerTests
{
    private readonly BillingPlanHarness _harness = new();
    private readonly SalesOrder _firstOrder;
    private readonly SalesOrder _secondOrder;
    private readonly BillingSchedule _oldest;
    private readonly BillingSchedule _middle;
    private readonly BillingSchedule _newest;

    public ListBillingPlansQueryHandlerTests()
    {
        _firstOrder = _harness.AddBillableOrder();
        _secondOrder = _harness.AddBillableOrder();
        (_oldest, _) = _harness.AddPlan(_firstOrder, (100m, 20), (200m, 5));
        (_middle, _) = _harness.AddPlan(_secondOrder, (300m, 1));
        (_newest, _) = _harness.AddPlan(_secondOrder, (400m, 2), (50m, 9), (60m, 3));
        _middle.Cancel();
        _newest.RecordBilling(0m, Day(2));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.ListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutFilters_ListsEveryPlanNewestFirstWithItsItemsInOrder()
    {
        var result = await List(new ListBillingPlansQuery(GridRequest.Default));

        var page = result.Page!;
        Assert.Equal([_newest.Id, _middle.Id, _oldest.Id], page.Items.Select(p => p.Id));
        Assert.Equal((3, 1, 25), (page.Total, page.LastPage, page.PerPage));
        Assert.Equal([3, 1, 2], page.Items.Select(p => p.Items.Count));
        Assert.Equal([Day(2), Day(3), Day(9)], page.Items[0].Items.Select(i => i.TargetDate));
        Assert.Equal([Day(5), Day(20)], page.Items[2].Items.Select(i => i.TargetDate));
        Assert.Equal(["BP-2026-90", "BP-2026-91", "BP-2026-92"], page.Items.Select(p => p.ScheduleNumber).Order());
    }

    [Fact]
    public async Task Handle_FiltersBySalesOrder()
    {
        var result = await List(new ListBillingPlansQuery(GridRequest.Default, SalesOrderId: _secondOrder.Id));

        Assert.Equal([_newest.Id, _middle.Id], result.Page!.Items.Select(p => p.Id));
    }

    [Fact]
    public async Task Handle_ByAnUnknownOrder_IsEmpty()
    {
        var result = await List(new ListBillingPlansQuery(GridRequest.Default, SalesOrderId: Guid.NewGuid()));

        Assert.Empty(result.Page!.Items);
        Assert.Equal(0, result.Page.Total);
    }

    [Theory]
    [InlineData("active", 2)]
    [InlineData("  cancelled ", 1)]
    [InlineData("completed", 0)]
    public async Task Handle_FiltersByTheTrimmedStatus(string status, int expected)
    {
        var result = await List(new ListBillingPlansQuery(GridRequest.Default, Status: status));

        Assert.Equal(expected, result.Page!.Total);
        Assert.All(result.Page.Items, p => Assert.Equal(status.Trim(), p.Status));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_ABlankStatus_DoesNotFilter(string? status)
    {
        var result = await List(new ListBillingPlansQuery(GridRequest.Default, Status: status));

        Assert.Equal(3, result.Page!.Total);
    }

    [Fact]
    public async Task Handle_CombinesTheFilters()
    {
        var result = await List(new ListBillingPlansQuery(GridRequest.Default, _secondOrder.Id, "active"));

        Assert.Equal([_newest.Id], result.Page!.Items.Select(p => p.Id));
    }

    [Fact]
    public async Task Handle_PagesTheResultAndOnlyLoadsTheItemsOfThePage()
    {
        var result = await List(new ListBillingPlansQuery(new GridRequest(page: 2, perPage: 2)));

        var page = result.Page!;
        Assert.Equal([_oldest.Id], page.Items.Select(p => p.Id));
        Assert.Equal((2, 2, 3, 2), (page.CurrentPage, page.PerPage, page.Total, page.LastPage));
        Assert.Equal(2, page.Items[0].Items.Count);
    }

    [Fact]
    public async Task Handle_SortsByAColumnOfTheGrid()
    {
        var request = new GridRequest { SortBy = "total_amount", SortDirection = GridSortDirection.Descending };

        var result = await List(new ListBillingPlansQuery(request));

        Assert.Equal(_newest.Id, result.Page!.Items[0].Id);
        Assert.Equal([510m, 300m, 300m], result.Page.Items.Select(p => p.TotalAmount));
    }

    [Fact]
    public async Task Handle_FiltersByAGridColumn()
    {
        var request = new GridRequest { Filters = new Dictionary<string, IReadOnlyList<string>> { ["status"] = ["cancelled"] } };

        var result = await List(new ListBillingPlansQuery(request));

        Assert.Equal([_middle.Id], result.Page!.Items.Select(p => p.Id));
    }

    [Fact]
    public async Task Handle_APlanWithoutItems_HasAnEmptyItemList()
    {
        var bare = new BillingSchedule(_firstOrder.ContactId, _firstOrder.Id, "BP-BARE", "EUR");
        bare.AssignTenant(_harness.Sales.TenantId);
        bare.StampCreated(SalesFixtures.Now.AddDays(1), by: null);
        _harness.Plans.Items.Add(bare);

        var result = await List(new ListBillingPlansQuery(GridRequest.Default));

        var first = result.Page!.Items[0];
        Assert.Equal(("BP-BARE", 0), (first.ScheduleNumber, first.Items.Count));
    }

    [Fact]
    public async Task Handle_AValuesRequest_ReturnsTheDistinctValuesWithoutItems()
    {
        var result = await List(new ListBillingPlansQuery(new GridRequest { ValuesColumn = "status" }));

        Assert.True(result.IsValues);
        Assert.Null(result.Page);
        Assert.Equal(
            new Dictionary<string, int>(StringComparer.Ordinal) { ["active"] = 2, ["cancelled"] = 1 },
            result.Values!.Values.ToDictionary(v => v.Value!, v => v.Count, StringComparer.Ordinal));
    }

    [Fact]
    public void Columns_MapTheFilterableColumns()
    {
        Assert.Equal(13, BillingPlanListing.Columns.Columns.Count);
        Assert.True(BillingPlanListing.Columns.TryGet("schedule_number", out _));
        Assert.True(BillingPlanListing.Columns.TryGet("next_billing_date", out _));
        Assert.False(BillingPlanListing.Columns.TryGet("items", out _));
    }

    private Task<GridResult<BillingPlanDto>> List(ListBillingPlansQuery query) =>
        _harness.ListHandler().Handle(query, CancellationToken.None);
}
