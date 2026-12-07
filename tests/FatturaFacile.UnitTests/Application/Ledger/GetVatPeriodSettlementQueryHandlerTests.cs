// <copyright file="GetVatPeriodSettlementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetVatPeriodSettlementQueryHandlerTests
{
    private readonly VatPeriodHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsThePeriodWithItsCalculation()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.Accountant);
        var period = _harness.AddPeriod();

        var dto = await Handler().Handle(new GetVatPeriodSettlementQuery(period.Id), CancellationToken.None);

        Assert.Equal(period.Id, dto.Id);
        Assert.NotNull(dto.Calculation);
    }

    [Fact]
    public async Task Handle_AMissingPeriodIsNotFound()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetVatPeriodSettlementQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetVatPeriodSettlementQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetVatPeriodSettlementQueryHandler Handler() => new(_harness.Vat.Ledger.Access, _harness.Periods);
}
