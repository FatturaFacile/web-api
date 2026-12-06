// <copyright file="UpdateProcurementOrderCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class UpdateProcurementOrderCommandValidatorTests : IDisposable
{
    private const string ExchangeRateKey = "exchange_rate";
    private const string LinesKey = "lines";

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Update_AcceptsAnEmptyPayload()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Update_AcceptsAValidPartialPayload()
    {
        var input = new PurchaseOrderInput
        {
            OrderDate = ProcurementOpt.Day("2026-12-01"),
            ExpectedDeliveryDate = ProcurementOpt.Day("2026-11-01"),
            Currency = Opt.S("CHF"),
            ExchangeRate = ProcurementOpt.M(1.5m),
            ExchangeRateSource = Opt.S("bank"),
            PurchaseRequisitionId = ProcurementOpt.G(Guid.NewGuid()),
            PaymentTermsCode = Opt.S("NET30"),
            Incoterms = Opt.S("DAP"),
            Notes = Opt.S("Call before delivery"),
            Lines = PurchaseOrderInputs.Lines(PurchaseOrderInputs.ValidLine()),
        };

        var errors = await ValidateAsync(input);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Update_ProhibitsTheSupplier()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { SupplierId = ProcurementOpt.G(Guid.NewGuid()) });

        Assert.Equal(["The supplier id field is prohibited."], errors["supplier_id"]);
    }

    [Fact]
    public async Task Update_ProhibitsTheSupplierContract()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { SupplierContractId = ProcurementOpt.G(Guid.NewGuid()) });

        Assert.Equal(["The supplier contract id field is prohibited."], errors["supplier_contract_id"]);
    }

    [Fact]
    public async Task Update_AcceptsAnExplicitNullSupplierAndContract()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { SupplierId = ProcurementOpt.G(null), SupplierContractId = ProcurementOpt.G(null) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Update_ProhibitsAPoNumber()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { PoNumber = Opt.S("PO-9") });

        Assert.Equal(["The po number field is prohibited."], errors["po_number"]);
    }

    [Fact]
    public async Task Update_RefusesAnExplicitNullOnTheDates()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { OrderDate = ProcurementOpt.Day(null), ExpectedDeliveryDate = ProcurementOpt.Day(null) });

        Assert.Equal(["expected_delivery_date", "order_date"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The order date field must match the format Y-m-d."], errors["order_date"]);
        Assert.Equal(["The expected delivery date field must match the format Y-m-d."], errors["expected_delivery_date"]);
    }

    [Fact]
    public async Task Update_RefusesAnExplicitNullCurrency()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { Currency = Opt.S(null) });

        Assert.Equal(["The currency field must be 3 characters."], errors["currency"]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("EU")]
    public async Task Update_RejectsACurrencyThatIsNotThreeCharacters(string currency)
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { Currency = Opt.S(currency) });

        Assert.Equal(["The currency field must be 3 characters."], errors["currency"]);
    }

    [Fact]
    public async Task Update_RefusesAnExplicitNullExchangeRate()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { ExchangeRate = ProcurementOpt.M(null) });

        Assert.Equal(["The exchange rate field must be greater than 0."], errors[ExchangeRateKey]);
    }

    [Fact]
    public async Task Update_RejectsAnExchangeRateThatIsNotPositive()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { ExchangeRate = ProcurementOpt.M(0m) });

        Assert.Equal(["The exchange rate field must be greater than 0."], errors[ExchangeRateKey]);
    }

    [Fact]
    public async Task Update_RejectsAnExchangeRateWithMoreThanSixDecimals()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { ExchangeRate = ProcurementOpt.M(1.1234567m) });

        Assert.Equal(["The exchange rate field must have 0-6 decimal places."], errors[ExchangeRateKey]);
    }

    [Fact]
    public async Task Update_ChecksTheVocabularies()
    {
        var input = new PurchaseOrderInput { ExchangeRateSource = Opt.S("reuters"), Incoterms = Opt.S("ZZZ") };

        var errors = await ValidateAsync(input);

        Assert.Equal(["exchange_rate_source", "incoterms"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Update_ChecksTheTextLengths()
    {
        var input = new PurchaseOrderInput { PaymentTermsCode = Opt.S(new string('p', 51)), Notes = Opt.S(new string('n', 2001)) };

        var errors = await ValidateAsync(input);

        Assert.Equal(["notes", "payment_terms_code"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Update_RefusesAnExplicitNullLineList()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(null) });

        Assert.Equal(["The lines field must be an array."], errors[LinesKey]);
    }

    [Fact]
    public async Task Update_RejectsAnEmptyLineList()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { Lines = PurchaseOrderInputs.Lines() });

        Assert.Equal(["The lines field must have at least 1 items."], errors[LinesKey]);
    }

    [Fact]
    public async Task Update_ValidatesTheLinesItSends()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput { Lines = PurchaseOrderInputs.Lines(new PurchaseOrderLineInput { QuantityOrdered = 0m }) });

        Assert.Equal(["The lines.0.quantity ordered field must be greater than 0."], errors["lines.0.quantity_ordered"]);
    }

    private Task<IReadOnlyDictionary<string, string[]>> ValidateAsync(PurchaseOrderInput input) =>
        _harness.ValidateAsync(new UpdateProcurementOrderCommand(Guid.NewGuid(), input));
}
