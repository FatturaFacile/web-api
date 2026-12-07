// <copyright file="ImportVatCodePackCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ImportVatCodePackCommandHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_ImportsEveryCodeOfTheCountryAndSavesThem()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        var result = await Handler().Handle(new ImportVatCodePackCommand("it"), CancellationToken.None);

        Assert.Equal(("IT", 7, 0, 7), (result.Country, result.Created, result.Skipped, result.Total));
        Assert.Equal(7, _harness.VatCodes.Items.Count);
        var reverse = _harness.VatCodes.Items.Single(c => string.Equals(c.Code, "IT-RC", StringComparison.Ordinal));
        Assert.Equal((22m, true, "N6.9", "IT"), (reverse.Rate, reverse.IsReverseCharge, reverse.Nature, reverse.CountryIso));
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ImportingAgainCreatesNothing()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = await Handler().Handle(new ImportVatCodePackCommand("IT"), CancellationToken.None);

        var again = await Handler().Handle(new ImportVatCodePackCommand("IT"), CancellationToken.None);

        Assert.Equal((0, 7), (again.Created, again.Skipped));
        Assert.Equal(7, _harness.VatCodes.Items.Count);
    }

    [Fact]
    public async Task Handle_ImportsOnlyTheMissingCodes()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.VatCodes.Items.Add(new LedgerVatCode("CH-0", null, "CH", 0m));

        var result = await Handler().Handle(new ImportVatCodePackCommand(" CH "), CancellationToken.None);

        Assert.Equal(("CH", 3, 1, 4), (result.Country, result.Created, result.Skipped, result.Total));
        Assert.Equal("302", _harness.VatCodes.Items.Single(c => string.Equals(c.Code, "CH-8_1", StringComparison.Ordinal)).EstvBox);
    }

    [Fact]
    public async Task Handle_ACountryWithoutAPackIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ImportVatCodePackCommand("XX"), CancellationToken.None));

        Assert.Equal(TaxSettlementErrors.CodePackNotFound, error.Code);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ImportVatCodePackCommand("IT"), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ImportVatCodePackCommandHandler Handler() => new(_harness.Ledger.Access, _harness.VatCodes, _harness.Ledger.UnitOfWork.Object);
}
