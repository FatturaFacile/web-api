// <copyright file="ExportTaxSettlementLipeQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportTaxSettlementLipeQueryHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_ExportsTheCommunicationWithTheIdentifiersOfTheTenant()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.Ledger.Tenant.SetFiscalIdentifiers("RSSMRA80A01H501U", "IT12345678901", null);
        _ = _harness.Configure();
        var settlement = _harness.AddSettlement();

        var file = await Handler().Handle(new ExportTaxSettlementLipeQuery(settlement.Id), CancellationToken.None);

        Assert.Equal(("application/xml", "ITRSSMRA80A01H501U_LI_26M03.xml"), (file.ContentType, file.FileName));
    }

    [Fact]
    public async Task Handle_WorksWithoutSavedSettings()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.Ledger.Tenant.SetFiscalIdentifiers(null, "12345678901", null);
        var settlement = _harness.AddSettlement();

        var file = await Handler().Handle(new ExportTaxSettlementLipeQuery(settlement.Id), CancellationToken.None);

        Assert.Equal("IT12345678901_LI_26M03.xml", file.FileName);
    }

    [Fact]
    public async Task Handle_RefusesWhenThereIsNoActiveTenant()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement();
        _harness.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportTaxSettlementLipeQuery(settlement.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RefusesATenantThatIsNotInTheRepository()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement();
        _harness.Ledger.Tenants.Items.Clear();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new ExportTaxSettlementLipeQuery(settlement.Id), CancellationToken.None));

        Assert.Contains("vat_number", error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExportTaxSettlementLipeQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportTaxSettlementLipeQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportTaxSettlementLipeQueryHandler Handler() =>
        new(_harness.Ledger.Access, _harness.Settlements, _harness.Ledger.VatSettings, _harness.Ledger.Tenants, _harness.Ledger.TenantProvider.Object);
}
