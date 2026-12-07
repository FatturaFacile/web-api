// <copyright file="GetVatAnnualReconciliationQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetVatAnnualReconciliationQueryHandlerTests
{
    private readonly VatSettlementHarness _harness = new();
    private readonly Mock<ITenantCalendar> _calendar = new();

    [Fact]
    public async Task Handle_ReconcilesTheYearThatWasAsked()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddSettlement(3);

        var result = await Handler().Handle(new GetVatAnnualReconciliationQuery(2026), CancellationToken.None);

        Assert.Equal((2026, 1), (result.Year, result.Periods.Count));
        _calendar.Verify(c => c.TodayAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithoutAYearReconcilesTheCurrentOne()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new DateOnly(2027, 2, 1));

        var result = await Handler().Handle(new GetVatAnnualReconciliationQuery(null), CancellationToken.None);

        Assert.Equal(2027, result.Year);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetVatAnnualReconciliationQuery(2026), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetVatAnnualReconciliationQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Annual, _calendar.Object);
}
