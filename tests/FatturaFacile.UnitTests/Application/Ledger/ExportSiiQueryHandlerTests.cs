// <copyright file="ExportSiiQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportSiiQueryHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    private readonly CountryReturnHarness _harness = new();

    [Theory]
    [InlineData("ESB12345678", null, "B12345678")]
    [InlineData("esB1", null, "B1")]
    [InlineData("B12345678", null, "B12345678")]
    [InlineData("ES", "12345678Z", "12345678Z")]
    [InlineData(null, "  12345678Z ", "12345678Z")]
    [InlineData(null, null, "")]
    public void TaxId_IsTheVatNumberWithoutThePrefixOrTheFiscalCode(string? vatNumber, string? fiscalCode, string expected) =>
        Assert.Equal(expected, ExportSiiQueryHandler.TaxId(vatNumber, fiscalCode));

    [Fact]
    public async Task Handle_ExportsTheIssuedBookFromTheSalesRegister()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.Ledger.Tenant.SetFiscalIdentifiers(fiscalCode: null, "ESB12345678", uidNumber: null);
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m, 21m);
        _ = await _harness.Vat.PostPurchaseAsync(new DateOnly(2026, 3, 11), 500m, 21m);

        var file = await Handler().Handle(new ExportSiiQuery(SiiTypes.Issued, March, EndOfMarch), CancellationToken.None);
        var xml = Encoding.UTF8.GetString(file.Content.Span);

        Assert.Equal("sii-issued-2026-03-01-2026-03-31.xml", file.FileName);
        Assert.Contains("<NIF>B12345678</NIF>", xml, StringComparison.Ordinal);
        Assert.Contains("<NombreRazon>Acme S.r.l.</NombreRazon>", xml, StringComparison.Ordinal);
        Assert.Contains("<CuotaRepercutida>210.00</CuotaRepercutida>", xml, StringComparison.Ordinal);
        Assert.DoesNotContain("CuotaSoportada", xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_ExportsTheReceivedBookFromThePurchasesRegister()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);
        _ = _harness.Vat.Configure();
        _ = await _harness.Vat.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m, 21m);
        _ = await _harness.Vat.PostPurchaseAsync(new DateOnly(2026, 3, 11), 500m, 21m);

        var file = await Handler().Handle(new ExportSiiQuery(SiiTypes.Received, March, EndOfMarch), CancellationToken.None);
        var xml = Encoding.UTF8.GetString(file.Content.Span);

        Assert.Contains("<CuotaSoportada>105.00</CuotaSoportada>", xml, StringComparison.Ordinal);
        Assert.DoesNotContain("CuotaRepercutida", xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_WithoutAnActiveTenantLeavesTheHolderEmpty()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);
        var provider = new Mock<ITenantProvider>();
        provider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var handler = new ExportSiiQueryHandler(_harness.Ledger.Access, _harness.Vat.Book, _harness.Ledger.Tenants, provider.Object);

        var file = await handler.Handle(new ExportSiiQuery(SiiTypes.Issued, March, EndOfMarch), CancellationToken.None);

        Assert.Contains("<NIF></NIF>", Encoding.UTF8.GetString(file.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_AnUnknownBookIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExportSiiQuery("cash", March, EndOfMarch), CancellationToken.None));

        Assert.Equal(CountryReturnErrors.SiiTypeNotFound, error.Code);
    }

    [Fact]
    public Task Handle_RefusesAUserWithoutAccountingAccess()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportSiiQuery(SiiTypes.Issued, March, EndOfMarch), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportSiiQueryHandler Handler() =>
        new(_harness.Ledger.Access, _harness.Vat.Book, _harness.Ledger.Tenants, _harness.Ledger.TenantProvider.Object);
}
