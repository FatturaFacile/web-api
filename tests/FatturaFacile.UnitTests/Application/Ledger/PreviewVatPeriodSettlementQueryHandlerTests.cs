// <copyright file="PreviewVatPeriodSettlementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PreviewVatPeriodSettlementQueryHandlerTests
{
    private readonly VatPeriodHarness _harness = new();

    [Fact]
    public async Task Handle_CalculatesThePeriodWithoutSavingIt()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var dto = await Handler().Handle(new PreviewVatPeriodSettlementQuery { PeriodType = "monthly", Year = 2026, Period = 3 }, CancellationToken.None);

        Assert.Equal((220m, "2026-03"), (dto.OutputVatAmount, dto.SettlementPeriod));
        Assert.Empty(_harness.Vat.Settlements.Added);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new PreviewVatPeriodSettlementQuery { PeriodType = "monthly", Year = 2026, Period = 3 }, CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private PreviewVatPeriodSettlementQueryHandler Handler() => new(_harness.Vat.Ledger.Access, _harness.Service);
}
