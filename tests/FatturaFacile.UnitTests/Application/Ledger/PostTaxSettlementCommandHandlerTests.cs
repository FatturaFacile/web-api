// <copyright file="PostTaxSettlementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PostTaxSettlementCommandHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_PostsTheSettlementEntryAndSavesIt()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        var settlement = await _harness.Calculation.CalculateAsync(VatSettlementHarness.Month(3), CancellationToken.None);

        var journal = await Handler().Handle(new PostTaxSettlementCommand(settlement.Id), CancellationToken.None);

        Assert.Equal((JournalStatuses.Posted, JournalTypes.VatSettlementSource, 2), (journal.Status, journal.SourceDocumentType, journal.Lines.Count));
        Assert.Equal(VatSettlementStatuses.Posted, settlement.Status);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_APostedSettlementIsAConflict()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement(status: VatSettlementStatuses.Posted);

        _ = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new PostTaxSettlementCommand(settlement.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new PostTaxSettlementCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new PostTaxSettlementCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private PostTaxSettlementCommandHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements, _harness.Posting, _harness.Ledger.UnitOfWork.Object);
}
