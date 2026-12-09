// <copyright file="ExportTaxSettlementSwissXmlQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportTaxSettlementSwissXmlQueryHandlerTests
{
    private const string Boxes = /*lang=json,strict*/ "[{\"code\":\"399\",\"amount\":\"81.00\"}]";

    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_PutsTheUidOfTheTenantInTheFile()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.Ledger.Tenant.SetFiscalIdentifiers(null, "IT12345678901", "CHE-111.222.333");
        var settlement = _harness.AddSettlement(figures: new VatSettlementFigures { EstvBoxesJson = Boxes });

        var file = await Handler().Handle(new ExportTaxSettlementSwissXmlQuery(settlement.Id), CancellationToken.None);

        Assert.Contains("CHE-111.222.333", Encoding.UTF8.GetString(file.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_FallsBackToTheVatNumberAndThenToNothing()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement(figures: new VatSettlementFigures { EstvBoxesJson = Boxes });
        _harness.Ledger.Tenant.SetFiscalIdentifiers(null, "IT12345678901", null);

        var withVat = await Handler().Handle(new ExportTaxSettlementSwissXmlQuery(settlement.Id), CancellationToken.None);
        _harness.Ledger.Tenants.Items.Clear();
        var withoutTenant = await Handler().Handle(new ExportTaxSettlementSwissXmlQuery(settlement.Id), CancellationToken.None);

        Assert.Contains("IT12345678901", Encoding.UTF8.GetString(withVat.Content.Span), StringComparison.Ordinal);
        Assert.Equal(string.Empty, XDocument.Parse(Encoding.UTF8.GetString(withoutTenant.Content.Span)).Root!.Element("Uid")!.Value);
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExportTaxSettlementSwissXmlQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportTaxSettlementSwissXmlQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportTaxSettlementSwissXmlQueryHandler Handler() =>
        new(_harness.Ledger.Access, _harness.Settlements, _harness.Ledger.Tenants, _harness.Ledger.TenantProvider.Object);
}
