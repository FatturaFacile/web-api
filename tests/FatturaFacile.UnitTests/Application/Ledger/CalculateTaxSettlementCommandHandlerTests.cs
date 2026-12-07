// <copyright file="CalculateTaxSettlementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CalculateTaxSettlementCommandHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_CalculatesTheSettlementAndSavesIt()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var dto = await Handler().Handle(VatSettlementHarness.Month(3), CancellationToken.None);

        Assert.Equal(("2026-03", 220m, "calculated"), (dto.SettlementPeriod, dto.OutputVatAmount, dto.Status));
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesAMemberWithoutAnAccountingRoleAndSavesNothing()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(VatSettlementHarness.Month(3), CancellationToken.None));

        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private CalculateTaxSettlementCommandHandler Handler() => new(_harness.Ledger.Access, _harness.Calculation, _harness.Ledger.UnitOfWork.Object);
}
