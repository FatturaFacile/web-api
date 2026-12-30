// <copyright file="CreateLandedCostCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateLandedCostCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAValidRequest()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt();

        var errors = await ValidateAsync(LandedCostFixtures.ValidLandedCostInput([receipt.Id]));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_AcceptsTheOptionalReferencesOfTheTenant()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt();
        var supplier = _harness.AddSupplier("SUP-LC");
        var invoice = new PassiveInvoice(supplier.Id, "INV-1", new DateOnly(2026, 12, 1));
        _harness.Repository<PassiveInvoice>().Items.Add(invoice);
        var input = new LandedCostInput
        {
            CostType = "duty",
            AllocationMethod = LandedCostTypes.ByValue,
            Amount = 10.5m,
            Currency = "CHF",
            CostDate = new DateOnly(2026, 12, 1),
            Description = "x",
            PassiveInvoiceId = invoice.Id,
            SupplierId = supplier.Id,
            PurchaseReceiptIds = [receipt.Id.ToString()],
        };

        var errors = await ValidateAsync(input);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RequiresTheFields()
    {
        var errors = await ValidateAsync(new LandedCostInput());

        Assert.Equal(["allocation_method", "amount", "cost_date", "cost_type", "purchase_receipt_ids"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The cost type field is required."], errors["cost_type"]);
        Assert.Equal(["The allocation method field is required."], errors["allocation_method"]);
        Assert.Equal(["The amount field is required."], errors["amount"]);
        Assert.Equal(["The cost date field is required."], errors["cost_date"]);
        Assert.Equal(["The purchase receipt ids field is required."], errors["purchase_receipt_ids"]);
    }

    [Fact]
    public async Task Validate_RefusesAnEmptyListOfReceipts()
    {
        var errors = await ValidateAsync(new LandedCostInput { PurchaseReceiptIds = [] });

        Assert.Equal(["The purchase receipt ids field is required."], errors["purchase_receipt_ids"]);
    }

    [Fact]
    public async Task Validate_RefusesUnknownTypesAndMethods()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt();
        var input = new LandedCostInput { CostType = "tax", AllocationMethod = "magic", Amount = 1m, CostDate = new DateOnly(2026, 12, 1), PurchaseReceiptIds = [receipt.Id.ToString()] };

        var errors = await ValidateAsync(input);

        Assert.Equal(["The selected cost type is invalid."], errors["cost_type"]);
        Assert.Equal(["The selected allocation method is invalid."], errors["allocation_method"]);
    }

    [Theory]
    [InlineData(0, "The amount field must be greater than 0.")]
    [InlineData(-5, "The amount field must be greater than 0.")]
    [InlineData(1.005, "The amount field must have 0-2 decimal places.")]
    public async Task Validate_ChecksTheAmount(double amount, string message)
    {
        var (receipt, _, _) = _harness.AddValuedReceipt();
        var input = LandedCostFixtures.ValidLandedCostInput([receipt.Id]);
        input = new LandedCostInput { CostType = input.CostType, AllocationMethod = input.AllocationMethod, Amount = Math.Round((decimal)amount, 8, MidpointRounding.ToEven), CostDate = input.CostDate, PurchaseReceiptIds = input.PurchaseReceiptIds };

        var errors = await ValidateAsync(input);

        Assert.Equal([message], errors["amount"]);
    }

    [Fact]
    public async Task Validate_ChecksTheCurrencyAndTheDescriptionLength()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt();
        var input = new LandedCostInput
        {
            CostType = "freight",
            AllocationMethod = LandedCostTypes.ByQuantity,
            Amount = 1m,
            Currency = "EU",
            CostDate = new DateOnly(2026, 12, 1),
            Description = new string('x', LandedCost.DescriptionMaxLength + 1),
            PurchaseReceiptIds = [receipt.Id.ToString()],
        };

        var errors = await ValidateAsync(input);

        Assert.Equal(["The currency field must be 3 characters."], errors["currency"]);
        Assert.Equal(["The description field must not be greater than 255 characters."], errors["description"]);
    }

    [Fact]
    public async Task Validate_RefusesReferencesOfAnotherTenant()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt();
        var input = new LandedCostInput
        {
            CostType = "freight",
            AllocationMethod = LandedCostTypes.ByQuantity,
            Amount = 1m,
            CostDate = new DateOnly(2026, 12, 1),
            PassiveInvoiceId = Guid.NewGuid(),
            SupplierId = Guid.NewGuid(),
            PurchaseReceiptIds = [receipt.Id.ToString(), Guid.NewGuid().ToString(), "not-a-uuid"],
        };

        var errors = await ValidateAsync(input);

        Assert.Equal(["The selected passive invoice id is invalid."], errors["passive_invoice_id"]);
        Assert.Equal(["The selected supplier id is invalid."], errors["supplier_id"]);
        Assert.Equal(["The selected purchase_receipt_ids.1 is invalid."], errors["purchase_receipt_ids.1"]);
        Assert.Equal(["The purchase_receipt_ids.2 field must be a valid UUID."], errors["purchase_receipt_ids.2"]);
        Assert.DoesNotContain("purchase_receipt_ids.0", errors.Keys);
    }

    private Task<IReadOnlyDictionary<string, string[]>> ValidateAsync(LandedCostInput input) => _harness.ValidateAsync(new CreateLandedCostCommand(input));
}
