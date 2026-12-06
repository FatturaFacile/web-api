// <copyright file="SubmitRfqBidCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SubmitRfqBidCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsACompleteBid()
    {
        var errors = await _harness.ValidateAsync(Valid());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RequiresTheLines()
    {
        var errors = await _harness.ValidateAsync(Valid() with { Lines = [] });

        Assert.Equal(["The lines field is required."], errors["lines"]);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownAction()
    {
        var errors = await _harness.ValidateAsync(Valid() with { Action = "send" });

        Assert.Equal(["The selected action is invalid."], errors["action"]);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("submit")]
    public async Task Validate_AcceptsTheKnownActions(string action)
    {
        var errors = await _harness.ValidateAsync(Valid() with { Action = action });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsInvalidHeaderValues()
    {
        var errors = await _harness.ValidateAsync(Valid() with
        {
            QuoteReference = new string('q', 101),
            Currency = "EU",
            Incoterms = new string('i', 17),
            GeneralNotes = new string('n', 4001),
            PaymentTermsDays = 366,
            ExchangeRateToRfq = 0m,
            ShippingCost = -1m,
            InsuranceCost = -1m,
            OtherLandedCharges = -1m,
            CustomsDutyPercent = 101m,
        });

        Assert.Equal(
            [
                "currency_code",
                "customs_duty_percent",
                "exchange_rate_to_rfq",
                "general_notes",
                "incoterms",
                "insurance_cost",
                "other_landed_charges",
                "payment_terms_days",
                "shipping_cost",
                "supplier_quote_reference",
            ],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsAnInvalidAttachment()
    {
        var errors = await _harness.ValidateAsync(Valid() with { QuoteAttachment = new RfqFile("quote.zip", "application/zip", new byte[10]) });

        Assert.Single(errors["quote_attachment"]);
    }

    [Fact]
    public async Task Validate_ChecksTheLines()
    {
        var errors = await _harness.ValidateAsync(Valid() with
        {
            Lines =
            [
                new RfqBidLineInput
                {
                    RfqLineId = Guid.Empty,
                    QuotedQuantity = 0m,
                    UnitPrice = -1m,
                    DiscountPercent = 101m,
                    LeadTimeDays = 4000,
                    TaxRate = 101m,
                    SupplierNotes = new string('n', 1001),
                },
            ],
        });

        Assert.Equal(
            [
                "lines.0.discount_percent",
                "lines.0.lead_time_days",
                "lines.0.quoted_quantity",
                "lines.0.rfq_line_id",
                "lines.0.supplier_notes",
                "lines.0.tax_rate",
                "lines.0.unit_price",
            ],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    private static SubmitRfqBidCommand Valid() => new("token")
    {
        Currency = "EUR",
        Lines = [new RfqBidLineInput { RfqLineId = Guid.NewGuid(), QuotedQuantity = 2m, UnitPrice = 10m, DiscountPercent = 5m, LeadTimeDays = 7, TaxRate = 22m }],
    };
}
