// <copyright file="ExportCountryVatReturnQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportCountryVatReturnQueryHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    private readonly CountryReturnHarness _harness = new();

    [Fact]
    public async Task Handle_WritesTheCsvOfTheReturn()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m, 19m);

        var file = await Handler().Handle(new ExportCountryVatReturnQuery(CountryVatForms.Ustva, March, EndOfMarch, null), CancellationToken.None);
        var text = Encoding.UTF8.GetString(file.Content.Span);

        Assert.Equal(("text/csv", "ustva-2026-03-01-2026-03-31.csv"), (file.ContentType, file.FileName));
        Assert.Contains("\"81\",\"Taxable supplies at 19 percent: base and tax\",19.00,1000.00,190.00", text, StringComparison.Ordinal);
        Assert.Contains("payable,,,,190.00", text, StringComparison.Ordinal);
    }

    [Fact]
    public Task Handle_RefusesAUserWithoutAccountingAccess()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportCountryVatReturnQuery("ustva", March, EndOfMarch, null), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportCountryVatReturnQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Returns);
}
