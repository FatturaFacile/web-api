// <copyright file="SaveBlanketAgreementCommandHandlerTests.cs" company="Fattura Facile">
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

public sealed class SaveBlanketAgreementCommandHandlerTests
{
    private readonly BlanketAgreementHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.SaveHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Create_NumbersTheAgreementAppliesTheDefaultTermsAndStoresTheLines()
    {
        var contact = _harness.Sales.AddContact("Acme");
        var command = Create(contact.Id, lines: [Line(quantity: 10m, price: 100m, discount: 10m), Line("Gadget", 5m, 20m)]);

        var dto = await _harness.SaveHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_harness.Agreements.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal(("BA-2026-0001", "draft", contact.Id, "quantity_based"), (dto.AgreementNumber, dto.Status, dto.ContactId, dto.AgreementType));
        Assert.Equal(("EUR", 1m, "fixed_contract_price", 0m), (dto.CurrencyCode, dto.ExchangeRate, dto.PricingLockMode, dto.OverReleaseTolerancePercent));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (dto.ValidFrom, dto.ValidTo));
        Assert.Equal((1000m, 0m, 1000m, 0m), (dto.TotalCommittedAmount, dto.TotalCalledOffAmount, dto.RemainingAmount, dto.CalledOffPercentage));
        Assert.Equal(("Acme", new DateOnly(2026, 12, 31).DayNumber - SalesFixtures.Today.DayNumber), (dto.CustomerName, dto.DaysToExpiry));
        var lines = dto.Lines!;
        Assert.Equal([1, 2], lines.Select(l => l.LineNumber));
        Assert.Equal(["Widget", "Gadget"], lines.Select(l => l.Description));
        Assert.Equal([900m, 100m], lines.Select(l => l.TargetAmount));
        Assert.Equal([10m, 5m], lines.Select(l => l.TargetQuantity));
        Assert.All(_harness.Lines.Items, l => Assert.Equal(_harness.Sales.TenantId, l.TenantId));
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_KeepsTheTermsOfTheCommand()
    {
        var command = Create(Guid.NewGuid(), lines: [Line()]) with
        {
            CurrencyCode = Set<string?>("chf"),
            ExchangeRate = Set<decimal?>(1.5m),
            PricingLockMode = Set<string?>(BlanketPricingLockModes.SpotPriceWithDiscount),
            OverReleaseTolerancePercent = Set<decimal?>(7.5m),
            PaymentTerms = Set<string?>("60 days"),
            Incoterms = Set<string?>("DAP"),
            Notes = Set<string?>("Frame contract"),
        };

        var dto = await _harness.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("CHF", 1.5m, "spot_price_with_discount", 7.5m), (dto.CurrencyCode, dto.ExchangeRate, dto.PricingLockMode, dto.OverReleaseTolerancePercent));
        Assert.Equal(("60 days", "DAP", "Frame contract"), (dto.PaymentTerms, dto.Incoterms, dto.Notes));
        Assert.Null(dto.CustomerName);
    }

    [Fact]
    public async Task Create_ValueBased_UsesTheCommittedAmountOfTheCommand()
    {
        var command = Create(Guid.NewGuid(), BlanketAgreementTypes.ValueBased, [Line(quantity: 1m, price: 10m, amount: 1000m), Line("Gadget", 1m, 10m, amount: 500m)]) with
        {
            TotalCommittedAmount = Set<decimal?>(5000m),
        };

        var dto = await _harness.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(5000m, dto.TotalCommittedAmount);
        Assert.Equal([1000m, 500m], dto.Lines!.Select(l => l.TargetAmount));
    }

    [Fact]
    public async Task Create_ValueBased_WithoutACommittedAmount_SumsTheStatedLineAmounts()
    {
        var command = Create(Guid.NewGuid(), BlanketAgreementTypes.ValueBased, [Line(quantity: 1m, price: 10m, amount: 1000m), Line("Gadget", 2m, 10m)]);

        var dto = await _harness.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(1020m, dto.TotalCommittedAmount);
        Assert.Equal([1000m, 20m], dto.Lines!.Select(l => l.TargetAmount));
    }

    [Fact]
    public async Task Create_QuantityBased_IgnoresTheCommittedAmountAndTheStatedLineAmount()
    {
        var command = Create(Guid.NewGuid(), lines: [Line(quantity: 4m, price: 25m, amount: 9999m)]) with
        {
            TotalCommittedAmount = Set<decimal?>(5000m),
        };

        var dto = await _harness.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(100m, dto.TotalCommittedAmount);
        Assert.Equal(100m, Assert.Single(dto.Lines!).TargetAmount);
    }

    [Fact]
    public async Task Create_FillsTheDefaultsOfTheLines()
    {
        var product = Guid.NewGuid();
        const string schedule = /*lang=json,strict*/ "[{\"date\":\"2026-07-01\",\"quantity\":5}]";
        var command = Create(
            Guid.NewGuid(),
            lines:
            [
                new BlanketAgreementLineInput(product, " ", "KG", 3m, 10m, null, null, null, schedule),
                new BlanketAgreementLineInput(null, null, null, null, null, null, null, null, null),
            ]);

        var dto = await _harness.SaveHandler().Handle(command, CancellationToken.None);

        var first = dto.Lines![0];
        Assert.Equal((product, BlanketAgreementLineStore.DefaultDescription, "KG", 0m), (first.ProductId, first.Description, first.UnitOfMeasure, first.TaxRate));
        Assert.Equal(JsonValueKind.Array, first.DeliverySchedule!.Value.ValueKind);
        var second = dto.Lines[1];
        Assert.Equal((BlanketAgreementLineStore.DefaultDescription, "EA", 0m, 0m, 0m), (second.Description, second.UnitOfMeasure, second.TargetQuantity, second.UnitPrice, second.TargetAmount));
        Assert.Null(second.DeliverySchedule);
        Assert.Equal(30m, dto.TotalCommittedAmount);
    }

    [Fact]
    public async Task Update_RewritesTheDraftAndReplacesItsLines()
    {
        var contact = _harness.Sales.AddContact("Acme");
        var agreement = _harness.AddAgreement(contact: contact.Id);
        var stale = _harness.AddLine(agreement, "Old line");
        var command = new SaveBlanketAgreementCommand(agreement.Id)
        {
            CurrencyCode = Set<string?>("USD"),
            ExchangeRate = Set<decimal?>(0.9m),
            PricingLockMode = Set<string?>(BlanketPricingLockModes.SpotPriceWithDiscount),
            OverReleaseTolerancePercent = Set<decimal?>(5m),
            PaymentTerms = Set<string?>("90 days"),
            Incoterms = Set<string?>("EXW"),
            Notes = Set<string?>("Updated"),
            ValidFrom = Set<DateOnly?>(new DateOnly(2026, 2, 1)),
            ValidTo = Set<DateOnly?>(new DateOnly(2026, 11, 30)),
            Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>([Line("New line", 2m, 50m)]),
        };

        var dto = await _harness.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Empty(_harness.Agreements.Added);
        Assert.DoesNotContain(stale, _harness.Lines.Items);
        Assert.Equal(["New line"], dto.Lines!.Select(l => l.Description));
        Assert.Equal(100m, dto.TotalCommittedAmount);
        Assert.Equal((agreement.Id, contact.Id, "BA-2026-0001", "Acme"), (dto.Id, dto.ContactId, dto.AgreementNumber, dto.CustomerName));
        Assert.Equal(("USD", 0.9m, "spot_price_with_discount", 5m), (dto.CurrencyCode, dto.ExchangeRate, dto.PricingLockMode, dto.OverReleaseTolerancePercent));
        Assert.Equal(("90 days", "EXW", "Updated"), (dto.PaymentTerms, dto.Incoterms, dto.Notes));
        Assert.Equal((new DateOnly(2026, 2, 1), new DateOnly(2026, 11, 30)), (dto.ValidFrom, dto.ValidTo));
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WithoutLines_KeepsTheLinesTheTermsAndTheCommittedAmount()
    {
        var agreement = _harness.AddAgreement(committed: 1000m);
        var line = _harness.AddLine(agreement);

        var dto = await _harness.SaveHandler().Handle(new SaveBlanketAgreementCommand(agreement.Id) { Notes = Set<string?>("Only a note") }, CancellationToken.None);

        Assert.Contains(line, _harness.Lines.Items);
        Assert.Equal(1000m, dto.TotalCommittedAmount);
        Assert.Equal(("EUR", "30 days", "Only a note"), (dto.CurrencyCode, dto.PaymentTerms, dto.Notes));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (dto.ValidFrom, dto.ValidTo));
        Assert.Equal(line.Id, Assert.Single(dto.Lines!).Id);
    }

    [Fact]
    public async Task Update_ClearsATextWhenTheCommandSendsNull()
    {
        var agreement = _harness.AddAgreement();

        var dto = await _harness.SaveHandler().Handle(new SaveBlanketAgreementCommand(agreement.Id) { PaymentTerms = Set<string?>(null) }, CancellationToken.None);

        Assert.Null(dto.PaymentTerms);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheEndOfTheValidity()
    {
        var agreement = _harness.AddAgreement();

        var dto = await _harness.SaveHandler().Handle(new SaveBlanketAgreementCommand(agreement.Id) { ValidTo = Set<DateOnly?>(new DateOnly(2027, 6, 30)) }, CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2027, 6, 30)), (dto.ValidFrom, dto.ValidTo));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheStartOfTheValidity()
    {
        var agreement = _harness.AddAgreement();

        var dto = await _harness.SaveHandler().Handle(new SaveBlanketAgreementCommand(agreement.Id) { ValidFrom = Set<DateOnly?>(new DateOnly(2026, 3, 1)) }, CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 12, 31)), (dto.ValidFrom, dto.ValidTo));
    }

    [Fact]
    public async Task Update_WithAPeriodThatEndsBeforeItStarts_IsRefusedOnTheEnd()
    {
        var agreement = _harness.AddAgreement();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.SaveHandler().Handle(new SaveBlanketAgreementCommand(agreement.Id) { ValidTo = Set<DateOnly?>(new DateOnly(2025, 12, 31)) }, CancellationToken.None));

        Assert.Contains("valid_to", error.Errors.Keys);
        Assert.Equal(new DateOnly(2026, 12, 31), agreement.ValidTo);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("active")]
    [InlineData("suspended")]
    [InlineData("exhausted")]
    [InlineData("expired")]
    [InlineData("closed")]
    public async Task Update_ANonDraftAgreement_IsRefusedOnTheStatus(string status)
    {
        var agreement = _harness.AddAgreement(status: status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.SaveHandler().Handle(new SaveBlanketAgreementCommand(agreement.Id) { Notes = Set<string?>("x") }, CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
        Assert.Null(agreement.Notes);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task Update_UnknownAgreement_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.SaveHandler().Handle(new SaveBlanketAgreementCommand(Guid.NewGuid()), CancellationToken.None));

    private static Optional<T> Set<T>(T value) => new(value);

    private static BlanketAgreementLineInput Line(string description = "Widget", decimal? quantity = 10m, decimal? price = 100m, decimal? discount = null, decimal? amount = null) =>
        new(null, description, null, quantity, price, discount, 22m, amount, null);

    private static SaveBlanketAgreementCommand Create(Guid contact, string type = BlanketAgreementTypes.QuantityBased, BlanketAgreementLineInput[]? lines = null) => new()
    {
        ContactId = Set<Guid?>(contact),
        AgreementType = Set<string?>(type),
        ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
        ValidTo = Set<DateOnly?>(new DateOnly(2026, 12, 31)),
        Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>(lines ?? []),
    };
}
