// <copyright file="GetWithholdingSettlementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetWithholdingSettlementQueryHandlerTests
{
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheSettlementWithItsLines()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement();

        var dto = await Handler().Handle(new GetWithholdingSettlementQuery(settlement.Id), CancellationToken.None);

        Assert.Equal((settlement.Id, "200.00"), (dto.Id, dto.TotalWithheld));
        Assert.Equal("FT-1", Assert.Single(dto.Lines!).InvoiceNumber);
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetWithholdingSettlementQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetWithholdingSettlementQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetWithholdingSettlementQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements, _harness.Lines);
}
