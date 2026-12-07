// <copyright file="ListTaxSettlementsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListTaxSettlementsQueryHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheLatestPeriodFirst()
    {
        Seed();

        var result = await Handler().Handle(new ListTaxSettlementsQuery(GridRequest.Default, null, null), CancellationToken.None);

        Assert.Equal(["2026-03", "2026-02", "2026-01", "2025-12"], result.Page!.Items.Select(s => s.SettlementPeriod));
        Assert.Equal(4, result.Page.Total);
    }

    [Fact]
    public async Task Handle_FiltersByStatusAndYear()
    {
        Seed();

        var byStatus = await Handler().Handle(new ListTaxSettlementsQuery(GridRequest.Default, VatSettlementStatuses.Posted, null), CancellationToken.None);
        var byYear = await Handler().Handle(new ListTaxSettlementsQuery(GridRequest.Default, string.Empty, 2025), CancellationToken.None);

        Assert.Equal("2026-02", Assert.Single(byStatus.Page!.Items).SettlementPeriod);
        Assert.Equal("2025-12", Assert.Single(byYear.Page!.Items).SettlementPeriod);
    }

    [Fact]
    public async Task Handle_PagesAndReturnsTheDistinctValuesOfAColumn()
    {
        Seed();

        var page = await Handler().Handle(new ListTaxSettlementsQuery(new GridRequest(page: 2, perPage: 3), null, null), CancellationToken.None);
        var values = await Handler().Handle(new ListTaxSettlementsQuery(new GridRequest { ValuesColumn = "status" }, null, null), CancellationToken.None);

        Assert.Equal("2025-12", Assert.Single(page.Page!.Items).SettlementPeriod);
        Assert.True(values.IsValues);
        Assert.Equal(3, values.Values!.Values.Count);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListTaxSettlementsQuery(GridRequest.Default, null, null), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private void Seed()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddSettlement(1);
        _ = _harness.AddSettlement(2, VatSettlementStatuses.Posted);
        _ = _harness.AddSettlement(3, VatSettlementStatuses.Paid);
        _ = _harness.AddSettlement(12, year: 2025);
    }

    private ListTaxSettlementsQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements, new GridQuery(new FakeQueryExecutor()));
}
