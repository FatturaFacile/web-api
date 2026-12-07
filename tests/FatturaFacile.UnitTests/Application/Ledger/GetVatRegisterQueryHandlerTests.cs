// <copyright file="GetVatRegisterQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetVatRegisterQueryHandlerTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheRegisterAsJsonByDefault()
    {
        await SeedAsync();

        var outcome = await Handler().Handle(Query(VatRegisterTypes.Sales, null), CancellationToken.None);

        Assert.Null(outcome.File);
        Assert.Equal((1, 220m), (outcome.Register.Totals.Count, outcome.Register.Totals.VatAmount));
    }

    [Fact]
    public async Task Handle_ReturnsACsvFileWhenAsked()
    {
        await SeedAsync();

        var outcome = await Handler().Handle(Query(VatRegisterTypes.Purchases, GetVatRegisterQuery.CsvFormat), CancellationToken.None);

        Assert.NotNull(outcome.File);
        Assert.Equal(("text/csv", "vat-register-purchases-2026-03-01-2026-03-31.csv"), (outcome.File.ContentType, outcome.File.FileName));
        Assert.Equal(1, outcome.Register.Totals.Count);
    }

    [Fact]
    public async Task Handle_AnUnknownRegisterIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(Query("cash", null), CancellationToken.None));

        Assert.Equal(TaxSettlementErrors.RegisterTypeNotFound, error.Code);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(Query(VatRegisterTypes.Sales, null), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static GetVatRegisterQuery Query(string type, string? format) => new(type, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), format);

    private async Task SeedAsync()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 3, 11), 500m);
    }

    private GetVatRegisterQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Book);
}
