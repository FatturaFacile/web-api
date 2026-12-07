// <copyright file="LockVatPeriodSettlementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LockVatPeriodSettlementCommandHandlerTests
{
    private readonly VatPeriodHarness _harness = new();

    [Fact]
    public async Task Handle_LocksThePeriodAndSavesIt()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.Vat.Configure();

        var dto = await Handler().Handle(new LockVatPeriodSettlementCommand { PeriodType = "monthly", Year = 2026, Period = 3 }, CancellationToken.None);

        Assert.Equal(("LOCKED", "IT"), (dto.Status, dto.Jurisdiction));
        Assert.NotNull(dto.Calculation);
        _ = Assert.Single(_harness.Periods.Added);
        _harness.Vat.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_APeriodLockedAlreadyIsRefusedAndNothingIsSaved()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.Accountant);
        var command = new LockVatPeriodSettlementCommand { PeriodType = "monthly", Year = 2026, Period = 3 };
        _ = await Handler().Handle(command, CancellationToken.None);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(command, CancellationToken.None));

        _harness.Vat.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new LockVatPeriodSettlementCommand { PeriodType = "monthly", Year = 2026, Period = 3 }, CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private LockVatPeriodSettlementCommandHandler Handler() => new(_harness.Vat.Ledger.Access, _harness.Service, _harness.Vat.Ledger.UnitOfWork.Object);
}
