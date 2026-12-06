// <copyright file="RecordLegacyQuoteCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RecordLegacyQuoteCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsACompleteQuote()
    {
        var errors = await _harness.ValidateAsync(Valid());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RequiresTheSupplierTheDateAndTheLines()
    {
        var errors = await _harness.ValidateAsync(new RecordLegacyQuoteCommand(Guid.NewGuid()));

        Assert.Equal(["lines", "quote_date", "supplier_id"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsASupplierThatIsNotAUuid()
    {
        var errors = await _harness.ValidateAsync(Valid() with { SupplierId = Guid.Empty });

        Assert.Equal(["The supplier id field must be a valid UUID."], errors["supplier_id"]);
    }

    [Fact]
    public async Task Validate_RejectsValidityBeforeTheQuoteDateAndOutOfRangeValues()
    {
        var errors = await _harness.ValidateAsync(Valid() with
        {
            ValidUntil = new DateOnly(2026, 11, 1),
            LeadTimeDays = 4000,
            QuoteReference = new string('q', 101),
            Notes = new string('n', 2001),
        });

        Assert.Equal(["lead_time_days", "notes", "quote_reference", "valid_until"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_ChecksTheLines()
    {
        var line = Guid.NewGuid();
        var errors = await _harness.ValidateAsync(Valid() with
        {
            Lines =
            [
                new RfqLegacyQuoteLineInput { RfqLineId = line, UnitPrice = 1.23456m, Quantity = 0m, TaxRate = 101m, LeadTimeDays = -1 },
                new RfqLegacyQuoteLineInput { RfqLineId = line, UnitPrice = null },
                new RfqLegacyQuoteLineInput { RfqLineId = Guid.Empty, UnitPrice = -1m, TaxRate = 5.123m },
            ],
        });

        Assert.Equal(
            [
                "lines.0.lead_time_days",
                "lines.0.quantity",
                "lines.0.tax_rate",
                "lines.0.unit_price",
                "lines.1.rfq_line_id",
                "lines.1.unit_price",
                "lines.2.rfq_line_id",
                "lines.2.tax_rate",
                "lines.2.unit_price",
            ],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    private static RecordLegacyQuoteCommand Valid() => new(Guid.NewGuid())
    {
        SupplierId = Guid.NewGuid(),
        QuoteDate = new DateOnly(2026, 12, 1),
        Lines = [new RfqLegacyQuoteLineInput { RfqLineId = Guid.NewGuid(), UnitPrice = 10m, Quantity = 2m, TaxRate = 22m, LeadTimeDays = 5 }],
    };
}
