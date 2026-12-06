// <copyright file="CreateProcurementOrderCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateProcurementOrderCommandValidatorTests : IDisposable
{
    private const string ExchangeRateKey = "exchange_rate";
    private const string ExpectedKey = "expected_delivery_date";
    private const string LinesKey = "lines";

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_RequiresTheSupplierTheDatesAndTheLines()
    {
        var errors = await ValidateAsync(new PurchaseOrderInput());

        Assert.Equal([ExpectedKey, LinesKey, "order_date", "supplier_id"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The supplier id field is required."], errors["supplier_id"]);
        Assert.Equal(["The order date field is required."], errors["order_date"]);
        Assert.Equal(["The expected delivery date field is required."], errors[ExpectedKey]);
        Assert.Equal(["The lines field is required."], errors[LinesKey]);
    }

    [Fact]
    public async Task Create_AcceptsAValidPayload()
    {
        var errors = await ValidateAsync(Valid());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_AcceptsAFullyPopulatedPayload()
    {
        var contract = _harness.AddContract(_harness.AddSupplier().Id);
        var requisition = AddRequisition();
        var input = Valid() with
        {
            OrderType = Opt.S("blanket_release"),
            Currency = Opt.S("CHF"),
            ExchangeRate = ProcurementOpt.M(0.954321m),
            ExchangeRateDate = ProcurementOpt.Day("2026-12-01"),
            ExchangeRateSource = Opt.S("ecb"),
            SupplierContractId = ProcurementOpt.G(contract.Id),
            PurchaseRequisitionId = ProcurementOpt.G(requisition.Id),
            ProjectId = ProcurementOpt.G(Guid.NewGuid()),
            CostCenterId = ProcurementOpt.G(Guid.NewGuid()),
            DepartmentId = ProcurementOpt.G(Guid.NewGuid()),
            BranchId = ProcurementOpt.G(Guid.NewGuid()),
            PaymentTermsCode = Opt.S(new string('p', 50)),
            Incoterms = Opt.S("EXW"),
            ShippingAddress = Opt.S("{}"),
            Notes = Opt.S(new string('n', 2000)),
        };

        var errors = await ValidateAsync(input);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownSupplier()
    {
        var errors = await ValidateAsync(PurchaseOrderInputs.Valid(Guid.NewGuid()));

        Assert.Equal(["The selected supplier id is invalid."], errors["supplier_id"]);
    }

    [Fact]
    public async Task Create_RejectsAnExplicitNullSupplierAsMissing()
    {
        var errors = await ValidateAsync(Valid() with { SupplierId = ProcurementOpt.G(null) });

        Assert.Equal(["The supplier id field is required."], errors["supplier_id"]);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownContract()
    {
        var errors = await ValidateAsync(Valid() with { SupplierContractId = ProcurementOpt.G(Guid.NewGuid()) });

        Assert.Equal(["The selected supplier contract id is invalid."], errors["supplier_contract_id"]);
    }

    [Fact]
    public async Task Create_AcceptsAnExplicitNullContract()
    {
        var errors = await ValidateAsync(Valid() with { SupplierContractId = ProcurementOpt.G(null), PurchaseRequisitionId = ProcurementOpt.G(null) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownRequisition()
    {
        var errors = await ValidateAsync(Valid() with { PurchaseRequisitionId = ProcurementOpt.G(Guid.NewGuid()) });

        Assert.Equal(["The selected purchase requisition id is invalid."], errors["purchase_requisition_id"]);
    }

    [Fact]
    public async Task Create_ProhibitsAPoNumber()
    {
        var errors = await ValidateAsync(Valid() with { PoNumber = Opt.S("PO-9") });

        Assert.Equal(["The po number field is prohibited."], errors["po_number"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Create_AcceptsAnEmptyPoNumber(string? poNumber)
    {
        var errors = await ValidateAsync(Valid() with { PoNumber = Opt.S(poNumber) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownOrderType()
    {
        var errors = await ValidateAsync(Valid() with { OrderType = Opt.S("rush") });

        Assert.Equal(["The selected order type is invalid."], errors["order_type"]);
    }

    [Theory]
    [InlineData("standard")]
    [InlineData("subcontract")]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public async Task Create_AcceptsAKnownOrBlankOrderType(string? type)
    {
        var errors = await ValidateAsync(Valid() with { OrderType = Opt.S(type) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownExchangeRateSource()
    {
        var errors = await ValidateAsync(Valid() with { ExchangeRateSource = Opt.S("reuters") });

        Assert.Equal(["The selected exchange rate source is invalid."], errors["exchange_rate_source"]);
    }

    [Theory]
    [InlineData("manual")]
    [InlineData("snb")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Create_AcceptsAKnownOrBlankExchangeRateSource(string? source)
    {
        var errors = await ValidateAsync(Valid() with { ExchangeRateSource = Opt.S(source) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownIncoterm()
    {
        var errors = await ValidateAsync(Valid() with { Incoterms = Opt.S("ZZZ") });

        Assert.Equal(["The selected incoterms is invalid."], errors["incoterms"]);
    }

    [Theory]
    [InlineData("FOB")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Create_AcceptsAKnownOrBlankIncoterm(string? incoterm)
    {
        var errors = await ValidateAsync(Valid() with { Incoterms = Opt.S(incoterm) });

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public async Task Create_RejectsACurrencyThatIsNotThreeCharacters(string currency)
    {
        var errors = await ValidateAsync(Valid() with { Currency = Opt.S(currency) });

        Assert.Equal(["The currency field must be 3 characters."], errors["currency"]);
    }

    [Theory]
    [InlineData("EUR")]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public async Task Create_AcceptsAThreeCharacterOrBlankCurrency(string? currency)
    {
        var errors = await ValidateAsync(Valid() with { Currency = Opt.S(currency) });

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Create_RejectsAnExchangeRateThatIsNotPositive(int rate)
    {
        var errors = await ValidateAsync(Valid() with { ExchangeRate = ProcurementOpt.M(rate) });

        Assert.Equal(["The exchange rate field must be greater than 0."], errors[ExchangeRateKey]);
    }

    [Fact]
    public async Task Create_RejectsAnExchangeRateWithMoreThanSixDecimals()
    {
        var errors = await ValidateAsync(Valid() with { ExchangeRate = ProcurementOpt.M(1.1234567m) });

        Assert.Equal(["The exchange rate field must have 0-6 decimal places."], errors[ExchangeRateKey]);
    }

    [Fact]
    public async Task Create_AcceptsAnExchangeRateWithSixDecimalsOrNull()
    {
        var six = await ValidateAsync(Valid() with { ExchangeRate = ProcurementOpt.M(1.123456m) });
        var none = await ValidateAsync(Valid() with { ExchangeRate = ProcurementOpt.M(null) });

        Assert.Empty(six);
        Assert.Empty(none);
    }

    [Fact]
    public async Task Create_RejectsAnExpectedDeliveryBeforeTheOrderDate()
    {
        var errors = await ValidateAsync(Valid() with { ExpectedDeliveryDate = ProcurementOpt.Day("2026-11-30") });

        Assert.Equal(["The expected delivery date field must be a date after or equal to order date."], errors[ExpectedKey]);
    }

    [Fact]
    public async Task Create_AcceptsAnExpectedDeliveryOnTheOrderDate()
    {
        var errors = await ValidateAsync(Valid() with { ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-01") });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_SkipsTheDateComparisonWithoutAnOrderDate()
    {
        var errors = await ValidateAsync(Valid() with { OrderDate = default });

        Assert.Equal(["order_date"], errors.Keys);
    }

    [Fact]
    public async Task Create_TreatsAnExplicitNullDateAsMissing()
    {
        var errors = await ValidateAsync(Valid() with { OrderDate = ProcurementOpt.Day(null), ExpectedDeliveryDate = ProcurementOpt.Day(null) });

        Assert.Equal(["The order date field is required."], errors["order_date"]);
        Assert.Equal(["The expected delivery date field is required."], errors[ExpectedKey]);
    }

    [Fact]
    public async Task Create_RejectsAPaymentTermsCodeOfMoreThanFiftyCharacters()
    {
        var errors = await ValidateAsync(Valid() with { PaymentTermsCode = Opt.S(new string('p', 51)) });

        Assert.Equal(["The payment terms code field must not be greater than 50 characters."], errors["payment_terms_code"]);
    }

    [Fact]
    public async Task Create_RejectsNotesOfMoreThanTwoThousandCharacters()
    {
        var errors = await ValidateAsync(Valid() with { Notes = Opt.S(new string('n', 2001)) });

        Assert.Equal(["The notes field must not be greater than 2000 characters."], errors["notes"]);
    }

    [Fact]
    public async Task Create_RejectsAnEmptyLineList()
    {
        var errors = await ValidateAsync(Valid() with { Lines = PurchaseOrderInputs.Lines() });

        Assert.Equal(["The lines field must have at least 1 items."], errors[LinesKey]);
    }

    [Fact]
    public async Task Create_RejectsAnExplicitNullLineList()
    {
        var errors = await ValidateAsync(Valid() with { Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(null) });

        Assert.Equal(["The lines field is required."], errors[LinesKey]);
    }

    [Fact]
    public async Task Create_ValidatesTheLinesOneByOne()
    {
        var input = Valid() with { Lines = PurchaseOrderInputs.Lines(PurchaseOrderInputs.ValidLine(), new PurchaseOrderLineInput { Description = "Nuts" }) };

        var errors = await ValidateAsync(input);

        Assert.Equal(["lines.1.quantity_ordered"], errors.Keys);
    }

    private PurchaseOrderInput Valid() => PurchaseOrderInputs.Valid(_harness.AddSupplier().Id);

    private PurchaseRequisition AddRequisition()
    {
        var requisition = new PurchaseRequisition("REQ-1", Guid.NewGuid());
        requisition.AssignTenant(_harness.Tenant);
        _harness.Repository<PurchaseRequisition>().Items.Add(requisition);
        return requisition;
    }

    private Task<IReadOnlyDictionary<string, string[]>> ValidateAsync(PurchaseOrderInput input) =>
        _harness.ValidateAsync(new CreateProcurementOrderCommand(input));
}
