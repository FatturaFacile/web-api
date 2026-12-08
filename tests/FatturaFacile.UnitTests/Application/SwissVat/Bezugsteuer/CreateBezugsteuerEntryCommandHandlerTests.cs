// <copyright file="CreateBezugsteuerEntryCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Bezugsteuer;

public sealed class CreateBezugsteuerEntryCommandHandlerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task Handle_RecordsAConfirmedManualEntryInChf()
    {
        _world.Configure(SwissVatConfigValues.Defaults with { DefaultCurrency = "EUR" });

        var dto = await Handler().Handle(Command(), CancellationToken.None);

        Assert.Equal(("CHF", "DE", "1000.00", "81.00", "81.00", "manual", "confirmed", "other_cross_border_service"), (dto.Currency, dto.SupplierCountry, dto.NetAmountChf, dto.TaxAmountChf, dto.DeductibleInputTaxChf, dto.DetectionSource, dto.Status, dto.ServiceCategory));
        Assert.Single(_world.Entries.Added);
        _world.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ConvertsAForeignCurrency()
    {
        var dto = await Handler().Handle(Command() with { Currency = "eur", ExchangeRate = 0.95m, ServiceCategory = "consulting" }, CancellationToken.None);

        Assert.Equal(("EUR", "950.00", "76.95", "consulting"), (dto.Currency, dto.NetAmountChf, dto.TaxAmountChf, dto.ServiceCategory));
    }

    [Fact]
    public async Task Handle_RequiresTheRateOfAForeignCurrency()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Command() with { Currency = "EUR" }, CancellationToken.None));

        Assert.Equal(["exchange_rate"], error.Errors.Keys);
        Assert.Empty(_world.Entries.Items);
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static CreateBezugsteuerEntryCommand Command() => new()
    {
        SupplierName = "ACME GmbH",
        SupplierCountry = "de",
        InvoiceDate = new DateOnly(2026, 2, 1),
        Description = "Hosting",
        OriginalNetAmount = 1000m,
    };

    private CreateBezugsteuerEntryCommandHandler Handler() =>
        new(_world.Entries, _world.ConfigProvider, _world.User.Object, _world.Clock.Object, _world.UnitOfWork.Object);
}
