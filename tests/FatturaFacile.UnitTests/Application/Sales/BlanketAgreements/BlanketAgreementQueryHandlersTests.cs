// <copyright file="BlanketAgreementQueryHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class BlanketAgreementQueryHandlersTests
{
    private readonly BlanketAgreementHarness _harness = new();
    private readonly Guid _acme;
    private readonly Guid _beta;
    private readonly BlanketAgreement _a;
    private readonly BlanketAgreement _d;

    public BlanketAgreementQueryHandlersTests()
    {
        _acme = _harness.Sales.AddContact("Acme").Id;
        _beta = _harness.Sales.AddContact("Beta").Id;
        _a = _harness.AddAgreement(status: "active", contact: _acme, validFrom: new DateOnly(2026, 1, 1), validTo: new DateOnly(2026, 7, 1), number: "BA-A");
        _ = _harness.AddAgreement(status: "draft", contact: _acme, validFrom: new DateOnly(2026, 3, 1), validTo: new DateOnly(2026, 12, 31), number: "BA-B");
        _ = _harness.AddAgreement(status: "active", contact: _beta, validFrom: new DateOnly(2026, 2, 1), validTo: new DateOnly(2026, 8, 31), number: "BA-C");
        _d = _harness.AddAgreement(status: "closed", contact: _beta, validFrom: new DateOnly(2025, 1, 1), validTo: new DateOnly(2025, 12, 31), number: "BA-D");
    }

    [Fact]
    public Task List_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.ListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Get_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.GetHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task List_WithoutFilters_ShowsEveryAgreementNewestValidityFirst()
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default));

        var page = result.Page!;
        Assert.Equal(["BA-B", "BA-C", "BA-A", "BA-D"], page.Items.Select(a => a.AgreementNumber));
        Assert.Equal(["Acme", "Beta", "Acme", "Beta"], page.Items.Select(a => a.CustomerName));
        Assert.Equal((4, 1, 25), (page.Total, page.LastPage, page.PerPage));
        Assert.All(page.Items, a => Assert.Null(a.Lines));
    }

    [Fact]
    public async Task List_ComputesTheDaysToExpiryFromTheTenantToday()
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default));

        var days = result.Page!.Items.ToDictionary(a => a.AgreementNumber, a => a.DaysToExpiry, StringComparer.Ordinal);
        Assert.Equal(new DateOnly(2026, 7, 1).DayNumber - SalesFixtures.Today.DayNumber, days["BA-A"]);
        Assert.Equal(new DateOnly(2026, 12, 31).DayNumber - SalesFixtures.Today.DayNumber, days["BA-B"]);
        Assert.True(days["BA-D"] < 0);
        Assert.Equal(new DateOnly(2025, 12, 31).DayNumber - SalesFixtures.Today.DayNumber, days["BA-D"]);
    }

    [Fact]
    public async Task List_FiltersByContact()
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default, ContactId: _acme));

        Assert.Equal(["BA-B", "BA-A"], result.Page!.Items.Select(a => a.AgreementNumber));
    }

    [Fact]
    public async Task List_ByAnUnknownContact_IsEmpty()
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default, ContactId: Guid.Empty));

        Assert.Empty(result.Page!.Items);
        Assert.Equal(0, result.Page.Total);
    }

    [Theory]
    [InlineData("active", new[] { "BA-C", "BA-A" })]
    [InlineData("  active ", new[] { "BA-C", "BA-A" })]
    [InlineData("draft", new[] { "BA-B" })]
    [InlineData("closed", new[] { "BA-D" })]
    [InlineData("suspended", new string[0])]
    public async Task List_FiltersByTheTrimmedStatus(string status, string[] expected)
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default, Status: status));

        Assert.Equal(expected, result.Page!.Items.Select(a => a.AgreementNumber));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task List_ABlankStatus_DoesNotFilter(string? status)
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default, Status: status));

        Assert.Equal(4, result.Page!.Total);
    }

    [Theory]
    [InlineData("30", new[] { "BA-A" })]
    [InlineData("90", new[] { "BA-C", "BA-A" })]
    [InlineData("16", new[] { "BA-A" })]
    [InlineData("15", new string[0])]
    [InlineData("-5", new string[0])]
    public async Task List_ExpiringWithinDays_KeepsTheActiveAgreementsEndingBeforeTheLimit(string days, string[] expected)
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default, ExpiringWithinDays: days));

        Assert.Equal(expected, result.Page!.Items.Select(a => a.AgreementNumber));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("abc")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task List_AnEmptyZeroOrInvalidExpiryWindow_DoesNotFilter(string? days)
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default, ExpiringWithinDays: days));

        Assert.Equal(4, result.Page!.Total);
    }

    [Fact]
    public async Task List_CombinesTheFilters()
    {
        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default, _beta, "active", "90"));

        Assert.Equal(["BA-C"], result.Page!.Items.Select(a => a.AgreementNumber));
    }

    [Fact]
    public async Task List_AnAgreementOfAnUnknownContact_HasNoCustomerName()
    {
        _ = _harness.AddAgreement(status: "active", validFrom: new DateOnly(2027, 1, 1), validTo: new DateOnly(2027, 12, 31), number: "BA-E");

        var result = await List(new ListBlanketAgreementsQuery(GridRequest.Default));

        var first = result.Page!.Items[0];
        Assert.Equal(("BA-E", null), (first.AgreementNumber, first.CustomerName));
    }

    [Fact]
    public async Task List_PagesTheResult()
    {
        var result = await List(new ListBlanketAgreementsQuery(new GridRequest(page: 2, perPage: 3)));

        var page = result.Page!;
        Assert.Equal(["BA-D"], page.Items.Select(a => a.AgreementNumber));
        Assert.Equal((2, 3, 4, 2), (page.CurrentPage, page.PerPage, page.Total, page.LastPage));
        Assert.Equal("Beta", page.Items[0].CustomerName);
    }

    [Fact]
    public async Task List_SortsByAColumnOfTheGrid()
    {
        var request = new GridRequest { SortBy = "agreement_number", SortDirection = GridSortDirection.Descending };

        var result = await List(new ListBlanketAgreementsQuery(request));

        Assert.Equal(["BA-D", "BA-C", "BA-B", "BA-A"], result.Page!.Items.Select(a => a.AgreementNumber));
    }

    [Fact]
    public async Task List_FiltersByAGridColumn()
    {
        var request = new GridRequest { Filters = new Dictionary<string, IReadOnlyList<string>> { ["status"] = ["closed"] } };

        var result = await List(new ListBlanketAgreementsQuery(request));

        Assert.Equal(["BA-D"], result.Page!.Items.Select(a => a.AgreementNumber));
    }

    [Fact]
    public async Task List_AValuesRequest_ReturnsTheDistinctValuesWithTheirCounts()
    {
        var result = await List(new ListBlanketAgreementsQuery(new GridRequest { ValuesColumn = "status" }));

        Assert.True(result.IsValues);
        Assert.Null(result.Page);
        var values = result.Values!;
        Assert.Equal("status", values.Column);
        Assert.Equal(
            new Dictionary<string, int>(StringComparer.Ordinal) { ["active"] = 2, ["closed"] = 1, ["draft"] = 1 },
            values.Values.ToDictionary(v => v.Value!, v => v.Count, StringComparer.Ordinal));
    }

    [Fact]
    public void Columns_MapTheFilterableColumns()
    {
        Assert.Equal(12, BlanketAgreementListing.Columns.Columns.Count);
        Assert.True(BlanketAgreementListing.Columns.TryGet("agreement_number", out _));
        Assert.True(BlanketAgreementListing.Columns.TryGet("total_called_off_amount", out _));
        Assert.False(BlanketAgreementListing.Columns.TryGet("customer_name", out _));
    }

    [Fact]
    public async Task Get_ReturnsTheAgreementWithItsLinesInOrder()
    {
        _ = _harness.AddLine(_a, "Second", 2);
        _ = _harness.AddLine(_a, "First", 1, 5m, 20m, 10m);

        var dto = await _harness.GetHandler().Handle(new GetBlanketAgreementQuery(_a.Id), CancellationToken.None);

        Assert.Equal((_a.Id, "BA-A", "Acme", "active"), (dto.Id, dto.AgreementNumber, dto.CustomerName, dto.Status));
        Assert.Equal(new DateOnly(2026, 7, 1).DayNumber - SalesFixtures.Today.DayNumber, dto.DaysToExpiry);
        Assert.Equal(["First", "Second"], dto.Lines!.Select(l => l.Description));
        Assert.Equal((10m, 90m), (dto.Lines![0].DiscountPercent, dto.Lines[0].TargetAmount));
    }

    [Fact]
    public Task Get_AMissingAgreement_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.GetHandler().Handle(new GetBlanketAgreementQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Get_AClosedAgreementOfThePast_HasNegativeDaysToExpiry()
    {
        var dto = await _harness.GetHandler().Handle(new GetBlanketAgreementQuery(_d.Id), CancellationToken.None);

        Assert.True(dto.DaysToExpiry < 0);
    }

    private Task<GridResult<BlanketAgreementDto>> List(ListBlanketAgreementsQuery query) =>
        _harness.ListHandler().Handle(query, CancellationToken.None);
}
