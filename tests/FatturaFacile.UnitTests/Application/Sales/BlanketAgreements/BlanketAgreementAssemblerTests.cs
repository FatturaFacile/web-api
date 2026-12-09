// <copyright file="BlanketAgreementAssemblerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class BlanketAgreementAssemblerTests
{
    private readonly BlanketAgreementHarness _harness = new();

    [Theory]
    [InlineData(0, 10, 10)]
    [InlineData(5, 5, 0)]
    [InlineData(1, 0, -1)]
    [InlineData(25, -5, -30)]
    public void DaysToExpiry_IsTheDistanceBetweenTodayAndTheEnd(int todayOffset, int endOffset, int expected)
    {
        var today = new DateOnly(2026, 6, 15).AddDays(todayOffset);
        var end = new DateOnly(2026, 6, 15).AddDays(endOffset);

        Assert.Equal(expected, BlanketAgreementAssembler.DaysToExpiry(today, end));
    }

    [Fact]
    public Task AssembleAsync_NullAgreement_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Assembler.AssembleAsync(null!, CancellationToken.None));

    [Fact]
    public void Assemble_NullAgreement_Throws() =>
        Assert.Throws<ArgumentNullException>(() => _harness.Assembler.Assemble(null!, [], "Acme", SalesFixtures.Today));

    [Fact]
    public async Task AssembleAsync_LoadsTheLinesTheCustomerAndTheDaysToExpiry()
    {
        var contact = _harness.Sales.AddContact("Acme");
        var agreement = _harness.AddAgreement(contact: contact.Id);
        _ = _harness.AddLine(agreement, "Second", 2);
        _ = _harness.AddLine(agreement, "First", 1);
        var other = _harness.AddAgreement(number: "BA-2026-0002");
        _ = _harness.AddLine(other, "Foreign");

        var dto = await _harness.Assembler.AssembleAsync(agreement, CancellationToken.None);

        Assert.Equal(["First", "Second"], dto.Lines!.Select(l => l.Description));
        Assert.Equal(("Acme", agreement.ValidTo.DayNumber - SalesFixtures.Today.DayNumber), (dto.CustomerName, dto.DaysToExpiry));
    }

    [Fact]
    public async Task AssembleAsync_AMissingContact_LeavesTheCustomerNameEmpty()
    {
        var agreement = _harness.AddAgreement();

        var dto = await _harness.Assembler.AssembleAsync(agreement, CancellationToken.None);

        Assert.Null(dto.CustomerName);
        Assert.NotNull(dto.Lines);
        Assert.Empty(dto.Lines);
    }

    [Fact]
    public void Assemble_WithoutRows_LeavesTheLinesOut()
    {
        var agreement = _harness.AddAgreement();

        var dto = _harness.Assembler.Assemble(agreement, rows: null, customerName: "Acme", today: SalesFixtures.Today);

        Assert.Null(dto.Lines);
        Assert.Equal("Acme", dto.CustomerName);
    }

    [Fact]
    public void Assemble_CopiesTheAgreementAndMapsTheRows()
    {
        var agreement = _harness.AddAgreement(status: "active", committed: 1000m);
        agreement.SetTerms("CHF", 1.25m, BlanketPricingLockModes.SpotPriceWithDiscount, 5m, "60 days", "DAP", "Frame contract");
        var renewed = Guid.NewGuid();
        agreement.LinkRenewal(renewed);
        var line = _harness.AddLine(agreement, "Widget", 1, 100m, 10m, 10m, 22m, 25m);
        line.SetDeliverySchedule(/*lang=json,strict*/ "[{\"date\":\"2026-09-01\"}]");

        var dto = _harness.Assembler.Assemble(agreement, [line], "Acme", SalesFixtures.Today);

        Assert.Equal((agreement.Id, agreement.AgreementNumber, agreement.ContactId, "CHF", 1.25m, "quantity_based"), (dto.Id, dto.AgreementNumber, dto.ContactId, dto.CurrencyCode, dto.ExchangeRate, dto.AgreementType));
        Assert.Equal(("active", "spot_price_with_discount", 5m, "60 days", "DAP", "Frame contract"), (dto.Status, dto.PricingLockMode, dto.OverReleaseTolerancePercent, dto.PaymentTerms, dto.Incoterms, dto.Notes));
        Assert.Equal((renewed, agreement.ActivatedAt, null), (dto.RenewedFromId, dto.ActivatedAt, dto.ClosedAt));
        var mapped = Assert.Single(dto.Lines!);
        Assert.Equal((line.Id, 1, "Widget", "EA", 100m, 25m, 75m), (mapped.Id, mapped.LineNumber, mapped.Description, mapped.UnitOfMeasure, mapped.TargetQuantity, mapped.CalledOffQuantity, mapped.RemainingQuantity));
        Assert.Equal((10m, 10m, 22m, 0m), (mapped.UnitPrice, mapped.DiscountPercent, mapped.TaxRate, mapped.DeliveredQuantity));
        Assert.Equal(JsonValueKind.Array, mapped.DeliverySchedule!.Value.ValueKind);
    }

    [Fact]
    public void Dto_ComputesTheRemainingAmountAndThePercentage()
    {
        var agreement = _harness.AddAgreement(committed: 1000m);
        agreement.AddCalledOff(250m);

        var dto = _harness.Assembler.Assemble(agreement, null, null, SalesFixtures.Today);

        Assert.Equal((750m, 25m), (dto.RemainingAmount, dto.CalledOffPercentage));
    }

    [Fact]
    public void Dto_WithoutACommitment_HasAZeroPercentage()
    {
        var agreement = _harness.AddAgreement(committed: 0m);
        agreement.AddCalledOff(50m);

        var dto = _harness.Assembler.Assemble(agreement, null, null, SalesFixtures.Today);

        Assert.Equal((-50m, 0m), (dto.RemainingAmount, dto.CalledOffPercentage));
    }

    [Fact]
    public void Dto_AnOverReleasedAgreement_HasANegativeRemainingAmount()
    {
        var agreement = _harness.AddAgreement(tolerance: 10m, committed: 1000m);
        agreement.AddCalledOff(1050m);

        var dto = _harness.Assembler.Assemble(agreement, null, null, SalesFixtures.Today);

        Assert.Equal((-50m, 105m), (dto.RemainingAmount, dto.CalledOffPercentage));
    }

    [Fact]
    public void Dto_AnExpiredAgreement_HasNegativeDaysToExpiry()
    {
        var agreement = _harness.AddAgreement(validFrom: new DateOnly(2025, 1, 1), validTo: new DateOnly(2025, 12, 31));

        var dto = _harness.Assembler.Assemble(agreement, null, null, SalesFixtures.Today);

        Assert.True(dto.DaysToExpiry < 0);
    }

    [Fact]
    public void Mapper_MapsTheAgreementWithoutTheAssembledParts()
    {
        var agreement = _harness.AddAgreement(committed: 10m);

        var dto = TestMapper.Create().Map<BlanketAgreementDto>(agreement);

        Assert.Equal((agreement.Id, 10m), (dto.Id, dto.TotalCommittedAmount));
        Assert.Null(dto.CustomerName);
        Assert.Equal(0, dto.DaysToExpiry);
        Assert.Null(dto.Lines);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "[{\"date\":\"2026-09-01\",\"quantity\":5}]", JsonValueKind.Array)]
    [InlineData(/*lang=json,strict*/ "{\"weekly\":true}", JsonValueKind.Object)]
    [InlineData("\"text\"", JsonValueKind.String)]
    [InlineData("42", JsonValueKind.Number)]
    public void Mapper_ParsesTheStoredDeliverySchedule(string stored, JsonValueKind expected)
    {
        var line = _harness.AddLine(_harness.AddAgreement());
        line.SetDeliverySchedule(stored);

        var dto = TestMapper.Create().Map<BlanketAgreementLineDto>(line);

        Assert.Equal(expected, dto.DeliverySchedule!.Value.ValueKind);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("{broken")]
    public void Mapper_AnAbsentOrInvalidDeliverySchedule_MapsToNull(string? stored)
    {
        var line = _harness.AddLine(_harness.AddAgreement());
        line.SetDeliverySchedule(stored);

        var dto = TestMapper.Create().Map<BlanketAgreementLineDto>(line);

        Assert.Null(dto.DeliverySchedule);
    }

    [Fact]
    public void Mapper_MapsTheQuantitiesAndPricesOfTheLine()
    {
        var line = _harness.AddLine(_harness.AddAgreement(), "Widget", 3, 80m, 12.5m, 20m, 10m, 30m);

        var dto = TestMapper.Create().Map<BlanketAgreementLineDto>(line);

        Assert.Equal((3, "Widget", 80m, 30m, 50m), (dto.LineNumber, dto.Description, dto.TargetQuantity, dto.CalledOffQuantity, dto.RemainingQuantity));
        Assert.Equal((12.5m, 20m, 10m, "EA"), (dto.UnitPrice, dto.DiscountPercent, dto.TaxRate, dto.UnitOfMeasure));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Schedule_ABlankText_IsNull(string? stored) =>
        Assert.Null(BlanketAgreementSchedule.Parse(stored));

    [Fact]
    public void Schedule_ValidJson_IsKeptAfterTheDocumentIsDisposed()
    {
        var parsed = BlanketAgreementSchedule.Parse(/*lang=json,strict*/ "[{\"date\":\"2026-09-01\",\"quantity\":5}]");

        Assert.Equal(JsonValueKind.Array, parsed!.Value.ValueKind);
        Assert.Equal(5, parsed.Value[0].GetProperty("quantity").GetInt32());
        Assert.Equal("2026-09-01", parsed.Value[0].GetProperty("date").GetString());
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{")]
    [InlineData("[1,")]
    public void Schedule_InvalidJson_IsNull(string stored) =>
        Assert.Null(BlanketAgreementSchedule.Parse(stored));
}
