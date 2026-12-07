// <copyright file="ListVatPeriodSettlementsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListVatPeriodSettlementsQueryHandlerTests
{
    private readonly VatPeriodHarness _harness = new();

    [Fact]
    public async Task Handle_ListsThePeriodsLatestFirstWithoutTheCalculation()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddPeriod(3);
        _ = _harness.AddPeriod(5);
        _ = _harness.AddPeriod(4);

        var rows = await Handler().Handle(new ListVatPeriodSettlementsQuery(), CancellationToken.None);

        Assert.Equal(["2026-05-01", "2026-04-01", "2026-03-01"], rows.Select(r => r.PeriodFrom));
        Assert.All(rows, r => Assert.Null(r.Calculation));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListVatPeriodSettlementsQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListVatPeriodSettlementsQueryHandler Handler() => new(_harness.Vat.Ledger.Access, _harness.Periods);
}
