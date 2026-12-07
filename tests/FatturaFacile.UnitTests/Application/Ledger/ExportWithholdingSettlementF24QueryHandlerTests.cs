// <copyright file="ExportWithholdingSettlementF24QueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportWithholdingSettlementF24QueryHandlerTests
{
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheF24DataOfTheSettlement()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement();

        var dto = await Handler().Handle(new ExportWithholdingSettlementF24Query(settlement.Id), CancellationToken.None);

        Assert.Equal((settlement.Id, "2026-03", "2026-04-16", "200.00"), (dto.SettlementId, dto.ReferencePeriod, dto.DueDate, dto.TotalAmount));
        Assert.Equal(("1040", "200.00"), (Assert.Single(dto.Rows).TaxCode, Assert.Single(dto.Rows).Amount));
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExportWithholdingSettlementF24Query(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportWithholdingSettlementF24Query(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportWithholdingSettlementF24QueryHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements, _harness.Lines);
}
