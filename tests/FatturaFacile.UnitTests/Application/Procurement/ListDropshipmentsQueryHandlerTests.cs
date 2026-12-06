// <copyright file="ListDropshipmentsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListDropshipmentsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsEveryDropshipmentOfTheTenant()
    {
        var (first, _, _) = _harness.AddDropshipment();
        var (second, _, _) = _harness.AddDropshipment();

        var items = await List();

        Assert.Equal(new[] { first.Id, second.Id }.Order(), items.Select(d => d.Id).Order());
        Assert.All(items, d => Assert.Null(d.VirtualStockMovements));
    }

    [Fact]
    public async Task Handle_FiltersByStatus()
    {
        _ = _harness.AddDropshipment();
        var (issued, _, _) = _harness.AddDropshipment();
        issued.IssueDdt("DRO-1", _harness.Now, "{}");

        var byStatus = await List(" ddt_issued ");
        var blank = await List(" ");

        Assert.Equal([issued.Id], byStatus.Select(d => d.Id));
        Assert.Equal(2, blank.Count);
    }

    [Fact]
    public async Task Handle_FiltersBySalesOrder()
    {
        var (one, _, _) = _harness.AddDropshipment();
        _ = _harness.AddDropshipment();

        var bySales = await List(salesOrder: " " + one.SalesOrderId + " ");
        var invalid = await List(salesOrder: "nope");
        var blank = await List(salesOrder: " ");

        Assert.Equal([one.Id], bySales.Select(d => d.Id));
        Assert.Empty(invalid);
        Assert.Equal(2, blank.Count);
    }

    [Fact]
    public async Task Handle_PagesTheResult()
    {
        _ = _harness.AddDropshipment();
        _ = _harness.AddDropshipment();
        _ = _harness.AddDropshipment();

        var result = await _harness.Send(new ListDropshipmentsQuery(new GridRequest(page: 2, perPage: 2)));

        Assert.Equal((3, 2, 1), (result.Page!.Total, result.Page.LastPage, result.Page.Items.Count));
    }

    [Fact]
    public async Task Handle_FiltersByAColumnOfTheGrid()
    {
        _ = _harness.AddDropshipment(recipientCountry: "IT");
        _ = _harness.AddDropshipment(recipientCountry: "DE");

        var result = await _harness.Send(new ListDropshipmentsQuery(GridRequest.Default with { Filters = new Dictionary<string, IReadOnlyList<string>> { ["recipient_country_code"] = ["DE"] } }));

        Assert.Equal(["DE"], result.Page!.Items.Select(d => d.RecipientCountryCode));
    }

    [Fact]
    public async Task Handle_ReturnsTheDistinctValuesOfAColumn()
    {
        _ = _harness.AddDropshipment(recipientCountry: "IT");
        _ = _harness.AddDropshipment(recipientCountry: "IT");
        _ = _harness.AddDropshipment(recipientCountry: "DE");

        var result = await _harness.Send(new ListDropshipmentsQuery(new GridRequest { ValuesColumn = "recipient_country_code" }));

        Assert.True(result.IsValues);
        Assert.Equal("recipient_country_code", result.Values!.Column);
        Assert.Equal(2, result.Values.Values.Count);
    }

    [Fact]
    public async Task Handle_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListDropshipmentsQuery, GridResult<DropshipmentDto>>().Handle(null!, CancellationToken.None));

    private async Task<IReadOnlyList<DropshipmentDto>> List(string? status = null, string? salesOrder = null) =>
        (await _harness.Send(new ListDropshipmentsQuery(GridRequest.Default, status, salesOrder))).Page!.Items;
}
