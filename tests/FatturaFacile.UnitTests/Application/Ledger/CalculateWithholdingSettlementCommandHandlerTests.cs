// <copyright file="CalculateWithholdingSettlementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CalculateWithholdingSettlementCommandHandlerTests
{
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public async Task Handle_CalculatesTheMonthSavesAndReturnsTheLines()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var supplier = Guid.NewGuid();
        _ = _harness.AddPayment(_harness.AddInvoice(supplier), 1020m, new DateOnly(2026, 3, 10));

        var dto = await Handler().Handle(new CalculateWithholdingSettlementCommand { Year = 2026, Month = 3 }, CancellationToken.None);

        Assert.Equal((2026, 3, "200.00", "200.00"), (dto.Year, dto.Month, dto.TotalWithheld, dto.TotalF24));
        Assert.Equal(supplier, Assert.Single(dto.Lines!).SupplierId);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new CalculateWithholdingSettlementCommand { Year = 2026, Month = 3 }, CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private CalculateWithholdingSettlementCommandHandler Handler() => new(_harness.Ledger.Access, _harness.Calculation, _harness.Ledger.UnitOfWork.Object);
}
