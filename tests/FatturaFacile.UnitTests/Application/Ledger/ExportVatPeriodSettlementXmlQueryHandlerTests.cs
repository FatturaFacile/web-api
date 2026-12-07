// <copyright file="ExportVatPeriodSettlementXmlQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportVatPeriodSettlementXmlQueryHandlerTests
{
    private readonly VatPeriodHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheXmlOfThePeriod()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.Accountant);
        var period = _harness.AddPeriod();

        var file = await Handler().Handle(new ExportVatPeriodSettlementXmlQuery(period.Id), CancellationToken.None);

        Assert.Equal(("application/xml", "vat-settlement-monthly-2026-03-01.xml"), (file.ContentType, file.FileName));
    }

    [Fact]
    public async Task Handle_AMissingPeriodIsNotFound()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExportVatPeriodSettlementXmlQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Vat.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportVatPeriodSettlementXmlQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportVatPeriodSettlementXmlQueryHandler Handler() => new(_harness.Vat.Ledger.Access, _harness.Periods);
}
