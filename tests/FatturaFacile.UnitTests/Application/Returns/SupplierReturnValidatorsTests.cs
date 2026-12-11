// <copyright file="SupplierReturnValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Returns.SupplierReturns;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class SupplierReturnValidatorsTests
{
    private static SupplierReturnLineInput ValidLine => new() { ProductId = Some<Guid?>(Guid.NewGuid()), Quantity = Some<decimal?>(1m) };

    [Fact]
    public void NewSupplierReturn_NeedsASupplierAndLines()
    {
        var validator = new CreateSupplierReturnCommandValidator();
        var valid = new CreateSupplierReturnCommand
        {
            SupplierId = Some<Guid?>(Guid.NewGuid()),
            Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>([ValidLine]),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["lines", "supplier_id"], Keys(validator.Validate(new CreateSupplierReturnCommand())));
        Assert.Equal(["lines"], Keys(validator.Validate(valid with { Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>(null) })));
        Assert.Equal(["lines"], Keys(validator.Validate(valid with { Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>([]) })));
        Assert.Equal(["lines"], Keys(validator.Validate(valid with { Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>([.. Enumerable.Range(0, SupplierReturnRules.MaxLines + 1).Select(_ => ValidLine)]) })));
    }

    [Fact]
    public void SupplierReturnFields_AreChecked()
    {
        var validator = new CreateSupplierReturnCommandValidator();
        var valid = new CreateSupplierReturnCommand
        {
            SupplierId = Some<Guid?>(Guid.NewGuid()),
            WarehouseId = Some<Guid?>(Guid.NewGuid()),
            RmaId = Some<Guid?>(Guid.NewGuid()),
            ReasonCode = Some<string?>("defective"),
            Carrier = Some<string?>("DHL"),
            TrackingNumber = Some<string?>("TRK"),
            Currency = Some<string?>("CHF"),
            CreditExpected = Some<decimal?>(10m),
            Notes = Some<string?>("Notes"),
            Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>([ValidLine]),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["carrier", "credit_expected", "currency", "notes", "reason_code", "tracking_number"], Keys(validator.Validate(valid with
        {
            Carrier = Some<string?>(new string('c', SupplierReturn.TransportMaxLength + 1)),
            TrackingNumber = Some<string?>(new string('t', SupplierReturn.TransportMaxLength + 1)),
            Currency = Some<string?>("EURO"),
            CreditExpected = Some<decimal?>(-1m),
            Notes = Some<string?>(new string('n', SupplierReturn.NotesMaxLength + 1)),
            ReasonCode = Some<string?>(new string('r', 41)),
        })));
        Assert.Equal(["rma_id", "warehouse_id"], Keys(validator.Validate(valid with { WarehouseId = Some<Guid?>(null), RmaId = Some<Guid?>(null) })));
    }

    [Fact]
    public void SupplierReturnLines_AreCheckedOneByOne()
    {
        var validator = new CreateSupplierReturnCommandValidator();
        var valid = new CreateSupplierReturnCommand { SupplierId = Some<Guid?>(Guid.NewGuid()) };

        Assert.Equal(["lines.0.description", "lines.0.goods_receipt_item_id", "lines.0.lot_number", "lines.0.product_id", "lines.0.quantity", "lines.0.rma_line_id", "lines.0.serial_number", "lines.0.unit_cost"], Keys(validator.Validate(valid with
        {
            Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>(
            [
                new SupplierReturnLineInput
                {
                    ProductId = Some<Guid?>(null),
                    Description = Some<string?>(new string('d', SupplierReturnLine.DescriptionMaxLength + 1)),
                    Quantity = Some<decimal?>(0m),
                    UnitCost = Some<decimal?>(-1m),
                    GoodsReceiptItemId = Some<Guid?>(null),
                    RmaLineId = Some<Guid?>(null),
                    SerialNumber = Some<string?>(new string('s', SupplierReturnLine.IdentifierMaxLength + 1)),
                    LotNumber = Some<string?>(new string('l', SupplierReturnLine.IdentifierMaxLength + 1)),
                },
            ]),
        })));
        Assert.Equal(["lines.1.quantity"], Keys(validator.Validate(valid with
        {
            Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>([ValidLine, new SupplierReturnLineInput { ProductId = Some<Guid?>(Guid.NewGuid()), Quantity = Some<decimal?>(SupplierReturnLine.MaxQuantity + 1m) }]),
        })));
        Assert.Equal(["lines.0.quantity"], Keys(validator.Validate(valid with
        {
            Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>([new SupplierReturnLineInput { ProductId = Some<Guid?>(Guid.NewGuid()) }]),
        })));
    }

    [Fact]
    public void ChangedSupplierReturn_ChecksOnlyWhatIsSent()
    {
        var validator = new UpdateSupplierReturnCommandValidator();

        Assert.True(validator.Validate(new UpdateSupplierReturnCommand()).IsValid);
        Assert.True(validator.Validate(new UpdateSupplierReturnCommand { Notes = Some<string?>(null), Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>([ValidLine]) }).IsValid);
        Assert.Equal(["lines", "supplier_id"], Keys(validator.Validate(new UpdateSupplierReturnCommand { SupplierId = Some<Guid?>(null), Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>(null) })));
        Assert.Equal(["lines"], Keys(validator.Validate(new UpdateSupplierReturnCommand { Lines = Some<IReadOnlyList<SupplierReturnLineInput>?>([]) })));
    }

    [Fact]
    public void ShipAndCredit_CheckTheirFields()
    {
        var ship = new ShipSupplierReturnCommandValidator();
        var credit = new CreditSupplierReturnCommandValidator();

        Assert.True(ship.Validate(new ShipSupplierReturnCommand()).IsValid);
        Assert.True(ship.Validate(new ShipSupplierReturnCommand { WarehouseId = Some<Guid?>(Guid.NewGuid()), Carrier = Some<string?>("UPS"), TrackingNumber = Some<string?>("T") }).IsValid);
        Assert.Equal(["carrier", "tracking_number", "warehouse_id"], Keys(ship.Validate(new ShipSupplierReturnCommand { WarehouseId = Some<Guid?>(null), Carrier = Some<string?>(new string('c', SupplierReturn.TransportMaxLength + 1)), TrackingNumber = Some<string?>(new string('t', SupplierReturn.TransportMaxLength + 1)) })));
        Assert.Equal(["credit_received"], Keys(credit.Validate(new CreditSupplierReturnCommand())));
        Assert.Equal(["credit_received"], Keys(credit.Validate(new CreditSupplierReturnCommand { CreditReceived = Some<decimal?>(-1m) })));
        Assert.Equal(["credit_received"], Keys(credit.Validate(new CreditSupplierReturnCommand { CreditReceived = Some<decimal?>(SupplierReturn.MaxCredit + 1m) })));
        Assert.True(credit.Validate(new CreditSupplierReturnCommand { CreditReceived = Some<decimal?>(0m) }).IsValid);
    }

    [Fact]
    public void SupplierReturnList_ChecksItsFilters()
    {
        var validator = new ListSupplierReturnsQueryValidator();
        var grid = new GridRequest();

        Assert.True(validator.Validate(new ListSupplierReturnsQuery(grid, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListSupplierReturnsQuery(grid, "shipped", Guid.NewGuid().ToString(), "RTV")).IsValid);
        Assert.Equal(["Status", "SupplierId"], Keys(validator.Validate(new ListSupplierReturnsQuery(grid, "gone", "x", null))));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static string[] Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
