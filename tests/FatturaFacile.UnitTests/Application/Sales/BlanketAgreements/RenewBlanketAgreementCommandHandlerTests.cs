// <copyright file="RenewBlanketAgreementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class RenewBlanketAgreementCommandHandlerTests
{
    private readonly BlanketAgreementHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.RenewHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Renew_AMissingAgreement_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.RenewHandler().Handle(new RenewBlanketAgreementCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Renew_WithoutDates_StartsTheDayAfterAndKeepsTheSameLength()
    {
        var source = _harness.AddAgreement(status: "active");

        var dto = await _harness.RenewHandler().Handle(new RenewBlanketAgreementCommand(source.Id), CancellationToken.None);

        Assert.Equal((new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31)), (dto.ValidFrom, dto.ValidTo));
        Assert.Equal(("BA-2027-0001", "draft", source.Id), (dto.AgreementNumber, dto.Status, dto.RenewedFromId));
        Assert.Equal(source.Id, Assert.Single(_harness.Agreements.Added).RenewedFromId);
        Assert.Equal("active", source.Status);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Renew_CopiesTheTermsAndTheLinesWithoutTheConsumption()
    {
        var contact = _harness.Sales.AddContact("Acme");
        var source = _harness.AddAgreement(status: "active", contact: contact.Id, tolerance: 5m);
        source.SetTerms("CHF", 1.5m, BlanketPricingLockModes.SpotPriceWithDiscount, 5m, "60 days", "DAP", "Frame contract");
        var product = Guid.NewGuid();
        var first = _harness.AddLine(source, "Widget", 1, 100m, 10m, 10m, calledOff: 40m);
        first.SetProduct(product);
        first.SetUom("KG");
        first.SetDeliverySchedule(/*lang=json,strict*/ "[{\"date\":\"2026-09-01\"}]");
        _ = _harness.AddLine(source, "Gadget", 2, 50m, 20m);
        source.SetCommitted(1300m);
        source.AddCalledOff(360m);

        var dto = await _harness.RenewHandler().Handle(new RenewBlanketAgreementCommand(source.Id), CancellationToken.None);

        Assert.Equal((contact.Id, "quantity_based", "CHF", 1.5m, "spot_price_with_discount", 5m), (dto.ContactId, dto.AgreementType, dto.CurrencyCode, dto.ExchangeRate, dto.PricingLockMode, dto.OverReleaseTolerancePercent));
        Assert.Equal(("60 days", "DAP", "Frame contract", "Acme"), (dto.PaymentTerms, dto.Incoterms, dto.Notes, dto.CustomerName));
        Assert.Equal((1900m, 0m), (dto.TotalCommittedAmount, dto.TotalCalledOffAmount));
        var lines = dto.Lines!;
        Assert.Equal(["Widget", "Gadget"], lines.Select(l => l.Description));
        Assert.Equal([0m, 0m], lines.Select(l => l.CalledOffQuantity));
        Assert.Equal((product, "KG", 10m, 100m), (lines[0].ProductId, lines[0].UnitOfMeasure, lines[0].DiscountPercent, lines[0].TargetQuantity));
        Assert.Equal(JsonValueKind.Array, lines[0].DeliverySchedule!.Value.ValueKind);
        Assert.Equal(2, _harness.Lines.Items.Count(l => l.BlanketAgreementId == dto.Id));
        Assert.Equal(2, _harness.Lines.Items.Count(l => l.BlanketAgreementId == source.Id));
    }

    [Fact]
    public async Task Renew_AValueBasedAgreement_KeepsTheCommittedAmount()
    {
        var source = _harness.AddAgreement(BlanketAgreementTypes.ValueBased, "active", committed: 5000m);
        _ = _harness.AddLine(source, "Retainer", 1, 1m, 10m, targetAmount: 1000m);

        var dto = await _harness.RenewHandler().Handle(new RenewBlanketAgreementCommand(source.Id), CancellationToken.None);

        Assert.Equal(5000m, dto.TotalCommittedAmount);
        Assert.Equal(1000m, Assert.Single(dto.Lines!).TargetAmount);
    }

    [Fact]
    public async Task Renew_WithExplicitDates_UsesThem()
    {
        var source = _harness.AddAgreement(status: "active");
        var command = new RenewBlanketAgreementCommand(source.Id)
        {
            ValidFrom = Set<DateOnly?>(new DateOnly(2027, 2, 1)),
            ValidTo = Set<DateOnly?>(new DateOnly(2027, 3, 31)),
        };

        var dto = await _harness.RenewHandler().Handle(command, CancellationToken.None);

        Assert.Equal((new DateOnly(2027, 2, 1), new DateOnly(2027, 3, 31)), (dto.ValidFrom, dto.ValidTo));
    }

    [Fact]
    public async Task Renew_WithOnlyTheStart_KeepsTheLengthOfTheSource()
    {
        var source = _harness.AddAgreement(status: "active", validFrom: new DateOnly(2026, 1, 1), validTo: new DateOnly(2026, 1, 31));

        var dto = await _harness.RenewHandler().Handle(new RenewBlanketAgreementCommand(source.Id) { ValidFrom = Set<DateOnly?>(new DateOnly(2026, 6, 1)) }, CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 6, 1), new DateOnly(2026, 7, 1)), (dto.ValidFrom, dto.ValidTo));
    }

    [Fact]
    public async Task Renew_WithOnlyTheEnd_StartsTheDayAfterTheSource()
    {
        var source = _harness.AddAgreement(status: "active");

        var dto = await _harness.RenewHandler().Handle(new RenewBlanketAgreementCommand(source.Id) { ValidTo = Set<DateOnly?>(new DateOnly(2027, 6, 30)) }, CancellationToken.None);

        Assert.Equal((new DateOnly(2027, 1, 1), new DateOnly(2027, 6, 30)), (dto.ValidFrom, dto.ValidTo));
    }

    [Fact]
    public async Task Renew_WithAnEndBeforeTheStart_IsRefusedOnTheEnd()
    {
        var source = _harness.AddAgreement(status: "active");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.RenewHandler().Handle(new RenewBlanketAgreementCommand(source.Id) { ValidTo = Set<DateOnly?>(new DateOnly(2026, 12, 1)) }, CancellationToken.None));

        Assert.Contains("valid_to", error.Errors.Keys);
        Assert.Empty(_harness.Agreements.Added);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Optional<T> Set<T>(T value) => new(value);
}
