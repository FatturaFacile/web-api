// <copyright file="InspectGoodsReceiptCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InspectGoodsReceiptCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAMinimalAndAFullResult()
    {
        var minimal = await Validate(new InspectionInput { Results = [Result(Guid.NewGuid(), 0m)] });
        var full = await Validate(new InspectionInput { Results = [Result(Guid.NewGuid(), 1.2345m) with { Notes = new string('n', PurchaseReceiptLine.InspectionNotesMaxLength) }, Result(Guid.NewGuid(), 3m)] });

        Assert.Empty(minimal);
        Assert.Empty(full);
    }

    [Fact]
    public async Task Validate_RequiresAtLeastOneResult()
    {
        var absent = await Validate(new InspectionInput());
        var empty = await Validate(new InspectionInput { Results = [] });

        Assert.Equal(["results"], absent.Keys);
        Assert.Equal(["results"], empty.Keys);
    }

    [Fact]
    public async Task Validate_RequiresTheLineAndTheQuantityOfEachResult()
    {
        var errors = await Validate(new InspectionInput { Results = [new InspectionResultInput()] });

        Assert.Equal(["results.0.purchase_receipt_line_id", "results.0.quantity_released"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Contains("required", errors["results.0.purchase_receipt_line_id"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Validate_RefusesANegativeQuantityAndMoreThanFourDecimals()
    {
        var errors = await Validate(new InspectionInput { Results = [Result(Guid.NewGuid(), -1m), Result(Guid.NewGuid(), 1.00001m)] });

        Assert.Equal(["results.0.quantity_released", "results.1.quantity_released"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RefusesNotesBeyondTheLimit()
    {
        var errors = await Validate(new InspectionInput { Results = [Result(Guid.NewGuid(), 1m) with { Notes = new string('n', PurchaseReceiptLine.InspectionNotesMaxLength + 1) }] });

        Assert.Equal(["results.0.notes"], errors.Keys);
    }

    [Fact]
    public async Task Validate_RefusesALineNamedTwice()
    {
        var line = Guid.NewGuid();

        var errors = await Validate(new InspectionInput { Results = [Result(line, 1m), Result(Guid.NewGuid(), 1m), Result(line, 2m)] });

        Assert.Equal(["results.0.purchase_receipt_line_id", "results.2.purchase_receipt_line_id"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Contains("duplicate", errors["results.0.purchase_receipt_line_id"][0], StringComparison.Ordinal);
    }

    private static InspectionResultInput Result(Guid line, decimal released) => new() { PurchaseReceiptLineId = line, QuantityReleased = released };

    private Task<IReadOnlyDictionary<string, string[]>> Validate(InspectionInput input) =>
        _harness.ValidateAsync(new InspectGoodsReceiptCommand(Guid.NewGuid(), input));
}
