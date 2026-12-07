// <copyright file="GetCountryVatReturnQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetCountryVatReturnQueryHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    private readonly CountryReturnHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheReturnOfTheForm()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m, 21m);

        var vatReturn = await Handler().Handle(new GetCountryVatReturnQuery(CountryVatForms.Modelo303, March, EndOfMarch, 10m), CancellationToken.None);

        Assert.Equal(("ES", "modelo-303"), (vatReturn.Country, vatReturn.Form));
        Assert.Equal((210m, 10m, 200m), (vatReturn.OutputVat, vatReturn.CreditBroughtForward, vatReturn.Payable));
    }

    [Fact]
    public async Task Handle_WithoutACreditSetsNothingAgainstTheVat()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);
        _ = _harness.Vat.Configure();

        var vatReturn = await Handler().Handle(new GetCountryVatReturnQuery(CountryVatForms.Ca3, March, EndOfMarch, null), CancellationToken.None);

        Assert.Equal((0m, 0m), (vatReturn.CreditBroughtForward, vatReturn.Payable));
    }

    [Fact]
    public async Task Handle_RefusesAUserWithoutAccountingAccess()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetCountryVatReturnQuery("ustva", March, EndOfMarch, null), CancellationToken.None));

        Assert.Equal(LedgerSettingsErrors.AccountingRoleRequired, error.Code);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetCountryVatReturnQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Returns);
}
