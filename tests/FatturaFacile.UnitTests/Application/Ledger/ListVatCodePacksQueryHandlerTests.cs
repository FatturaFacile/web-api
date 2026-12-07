// <copyright file="ListVatCodePacksQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListVatCodePacksQueryHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_ListsEveryPackWithNothingImported()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        var packs = await Handler().Handle(new ListVatCodePacksQuery(), CancellationToken.None);

        Assert.Equal(["IT", "DE", "FR", "ES", "CH"], packs.Select(p => p.Country));
        Assert.All(packs, p => Assert.Equal((0, false), (p.ImportedCount, p.Imported)));
        Assert.Equal((7, "Italy"), (packs[0].CodeCount, packs[0].Name));
    }

    [Fact]
    public async Task Handle_CountsTheCodesTheTenantHasAlready()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.VatCodes.Items.Add(new LedgerVatCode("IT-22", null, "IT", 22m));
        _harness.VatCodes.Items.Add(new LedgerVatCode("IT-10", null, "IT", 10m));
        foreach (var code in VatCodePackCatalog.Find("DE")!.Codes)
        {
            _harness.VatCodes.Items.Add(new LedgerVatCode(code.Code, code.Description, "DE", code.Rate));
        }

        var packs = await Handler().Handle(new ListVatCodePacksQuery(), CancellationToken.None);

        Assert.Equal((2, false), (packs[0].ImportedCount, packs[0].Imported));
        Assert.Equal((4, true), (packs[1].ImportedCount, packs[1].Imported));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListVatCodePacksQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListVatCodePacksQueryHandler Handler() => new(_harness.Ledger.Access, _harness.VatCodes);
}
