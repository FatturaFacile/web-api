// <copyright file="PayWithholdingSettlementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PayWithholdingSettlementCommandHandlerTests
{
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public async Task Handle_PaysTheSettlementSavesItAndReturnsTheLines()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement();

        var dto = await Handler().Handle(new PayWithholdingSettlementCommand(settlement.Id) { PaymentDate = new DateOnly(2026, 4, 16), BankAccountId = _harness.Bank.Id }, CancellationToken.None);

        Assert.Equal(("paid", "2026-04-16"), (dto.Status, dto.PaymentDate));
        Assert.NotNull(dto.PaymentJournalId);
        _ = Assert.Single(dto.Lines!);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Handle_APaidSettlementIsAConflict()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement();
        settlement.MarkPaid(new DateOnly(2026, 4, 16), null, null);

        _ = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new PayWithholdingSettlementCommand(settlement.Id) { PaymentDate = new DateOnly(2026, 4, 17) }, CancellationToken.None));

        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new PayWithholdingSettlementCommand(Guid.NewGuid()) { PaymentDate = new DateOnly(2026, 4, 16) }, CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new PayWithholdingSettlementCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private PayWithholdingSettlementCommandHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements, _harness.Lines, _harness.Payment, _harness.Ledger.UnitOfWork.Object);
}
