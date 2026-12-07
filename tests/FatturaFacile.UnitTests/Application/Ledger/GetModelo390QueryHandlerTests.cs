// <copyright file="GetModelo390QueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetModelo390QueryHandlerTests
{
    private readonly CountryReturnHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheAnnualSummary()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 8, 10), 1000m, 21m);

        var summary = await Handler().Handle(new GetModelo390Query(2026), CancellationToken.None);

        Assert.Equal(("modelo-390", "2026-01-01"), (summary.Form, summary.From));
        Assert.Equal(210m, summary.Boxes.Single(b => string.Equals(b.Code, "T3", StringComparison.Ordinal)).Amount);
    }

    [Fact]
    public Task Handle_RefusesAUserWithoutAccountingAccess()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetModelo390Query(2026), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetModelo390QueryHandler Handler() => new(_harness.Ledger.Access, _harness.Returns);
}
