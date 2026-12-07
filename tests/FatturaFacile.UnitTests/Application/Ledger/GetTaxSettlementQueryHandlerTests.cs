// <copyright file="GetTaxSettlementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetTaxSettlementQueryHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheSettlement()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);
        var settlement = _harness.AddSettlement();

        var dto = await Handler().Handle(new GetTaxSettlementQuery(settlement.Id), CancellationToken.None);

        Assert.Equal((settlement.Id, 100m), (dto.Id, dto.OutputVatAmount));
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetTaxSettlementQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(TaxSettlementErrors.SettlementNotFound, error.Code);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);
        var settlement = _harness.AddSettlement();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetTaxSettlementQuery(settlement.Id), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetTaxSettlementQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements);
}
