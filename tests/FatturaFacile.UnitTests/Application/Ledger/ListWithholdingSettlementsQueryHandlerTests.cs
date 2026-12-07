// <copyright file="ListWithholdingSettlementsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListWithholdingSettlementsQueryHandlerTests
{
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheLatestMonthFirstWithoutLines()
    {
        Seed();

        var result = await Handler().Handle(new ListWithholdingSettlementsQuery(GridRequest.Default, null, null), CancellationToken.None);

        Assert.Equal([(2026, 3), (2026, 2), (2026, 1), (2025, 12)], result.Page!.Items.Select(s => (s.Year, s.Month)));
        Assert.All(result.Page.Items, s => Assert.Null(s.Lines));
        Assert.Equal(4, result.Page.Total);
    }

    [Fact]
    public async Task Handle_FiltersByYearAndStatus()
    {
        Seed();

        var byYear = await Handler().Handle(new ListWithholdingSettlementsQuery(GridRequest.Default, 2025, null), CancellationToken.None);
        var byStatus = await Handler().Handle(new ListWithholdingSettlementsQuery(GridRequest.Default, null, WithholdingSettlementStatuses.Paid), CancellationToken.None);
        var emptyStatus = await Handler().Handle(new ListWithholdingSettlementsQuery(GridRequest.Default, null, string.Empty), CancellationToken.None);

        Assert.Equal(12, Assert.Single(byYear.Page!.Items).Month);
        Assert.Equal(2, Assert.Single(byStatus.Page!.Items).Month);
        Assert.Equal(4, emptyStatus.Page!.Total);
    }

    [Fact]
    public async Task Handle_PagesAndReturnsTheDistinctValuesOfAColumn()
    {
        Seed();

        var page = await Handler().Handle(new ListWithholdingSettlementsQuery(new GridRequest(page: 2, perPage: 3), null, null), CancellationToken.None);
        var values = await Handler().Handle(new ListWithholdingSettlementsQuery(new GridRequest { ValuesColumn = "status" }, null, null), CancellationToken.None);

        Assert.Equal(12, Assert.Single(page.Page!.Items).Month);
        Assert.True(values.IsValues);
        Assert.Equal(2, values.Values!.Values.Count);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListWithholdingSettlementsQuery(GridRequest.Default, null, null), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private void Seed()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        foreach (var (year, month) in new[] { (2025, 12), (2026, 1), (2026, 2), (2026, 3) })
        {
            var settlement = new WithholdingSettlement(year, month, "EUR");
            if (month == 2)
            {
                settlement.MarkPaid(new DateOnly(2026, 3, 16), null, null);
            }

            _harness.Settlements.Items.Add(settlement);
        }
    }

    private ListWithholdingSettlementsQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements, new GridQuery(new FakeQueryExecutor()));
}
