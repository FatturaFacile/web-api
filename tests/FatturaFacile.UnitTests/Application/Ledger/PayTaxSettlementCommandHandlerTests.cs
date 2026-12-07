// <copyright file="PayTaxSettlementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PayTaxSettlementCommandHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_MarksAPostedSettlementPaidAndSavesIt()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement(status: VatSettlementStatuses.Posted);

        var dto = await Handler().Handle(new PayTaxSettlementCommand(settlement.Id) { PaymentDate = new DateOnly(2026, 4, 16) }, CancellationToken.None);

        Assert.Equal(("paid", "2026-04-16", null), (dto.Status, dto.PaymentDate, dto.PaymentJournalId));
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ASettlementThatIsNotPostedIsAConflict()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement();

        _ = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new PayTaxSettlementCommand(settlement.Id) { PaymentDate = new DateOnly(2026, 4, 16) }, CancellationToken.None));

        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new PayTaxSettlementCommand(Guid.NewGuid()) { PaymentDate = new DateOnly(2026, 4, 16) }, CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new PayTaxSettlementCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private PayTaxSettlementCommandHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements, _harness.Posting, _harness.Ledger.UnitOfWork.Object);
}
