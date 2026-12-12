// <copyright file="AdvanceReplacementValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Returns.AdvanceReplacements;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class AdvanceReplacementValidatorsTests
{
    private static CreateAdvanceReplacementCommand Valid => new()
    {
        ContactId = Some<Guid?>(Guid.NewGuid()),
        FaultyProductId = Some<Guid?>(Guid.NewGuid()),
    };

    [Fact]
    public void NewAdvanceReplacement_NeedsACustomerAndAFaultyProduct()
    {
        var validator = new CreateAdvanceReplacementCommandValidator();

        Assert.True(validator.Validate(Valid).IsValid);
        Assert.Equal(["contact_id", "faulty_product_id"], Keys(validator.Validate(new CreateAdvanceReplacementCommand())));
        Assert.Equal(["contact_id", "faulty_product_id"], Keys(validator.Validate(new CreateAdvanceReplacementCommand { ContactId = Some<Guid?>(null), FaultyProductId = Some<Guid?>(null) })));
    }

    [Fact]
    public void AdvanceReplacementFields_AreChecked()
    {
        var validator = new CreateAdvanceReplacementCommandValidator();
        var filled = Valid with
        {
            CustomerReturnId = Some<Guid?>(Guid.NewGuid()),
            RmaId = Some<Guid?>(Guid.NewGuid()),
            OriginalInvoiceId = Some<Guid?>(Guid.NewGuid()),
            FaultySerialNumber = Some<string?>("F-1"),
            ReplacementProductId = Some<Guid?>(Guid.NewGuid()),
            ReplacementSerialNumber = Some<string?>("R-1"),
            ReplacementUnitType = Some<string?>("refurbished"),
            RefurbishedItemId = Some<Guid?>(Guid.NewGuid()),
            Quantity = Some<decimal?>(2m),
            WarehouseId = Some<Guid?>(Guid.NewGuid()),
            ShippedOn = Some<DateOnly?>(new DateOnly(2026, 3, 1)),
            SlaDays = Some<int?>(AdvanceReplacement.MaxSlaDays),
            PenaltyAmount = Some<decimal?>(10m),
            Currency = Some<string?>("CHF"),
            Notes = Some<string?>("Notes"),
        };

        Assert.True(validator.Validate(filled).IsValid);
        Assert.Equal(["currency", "faulty_serial_number", "notes", "penalty_amount", "quantity", "replacement_serial_number", "replacement_unit_type"], Keys(validator.Validate(Valid with
        {
            FaultySerialNumber = Some<string?>(new string('s', AdvanceReplacement.SerialMaxLength + 1)),
            ReplacementSerialNumber = Some<string?>(new string('s', AdvanceReplacement.SerialMaxLength + 1)),
            ReplacementUnitType = Some<string?>("used"),
            Quantity = Some<decimal?>(0m),
            PenaltyAmount = Some<decimal?>(-1m),
            Currency = Some<string?>("EURO"),
            Notes = Some<string?>(new string('n', AdvanceReplacement.NotesMaxLength + 1)),
        })));
        Assert.Equal(["quantity"], Keys(validator.Validate(Valid with { Quantity = Some<decimal?>(CreateAdvanceReplacementCommandValidator.MaxQuantity + 1m) })));
        Assert.Equal(["sla_days"], Keys(validator.Validate(Valid with { SlaDays = Some<int?>(0) })));
        Assert.Equal(["sla_days"], Keys(validator.Validate(Valid with { SlaDays = Some<int?>(AdvanceReplacement.MaxSlaDays + 1) })));
        Assert.True(validator.Validate(Valid with { SlaDays = Some<int?>(null), Quantity = Some<decimal?>(null), Currency = Some<string?>(null) }).IsValid);
    }

    [Fact]
    public void ReceiveDefectiveNotes_AreChecked()
    {
        var validator = new ReceiveDefectiveCommandValidator();

        Assert.True(validator.Validate(new ReceiveDefectiveCommand { Id = Guid.NewGuid() }).IsValid);
        Assert.True(validator.Validate(new ReceiveDefectiveCommand { Id = Guid.NewGuid(), Notes = Some<string?>("Back") }).IsValid);
        Assert.Equal(["notes"], Keys(validator.Validate(new ReceiveDefectiveCommand { Id = Guid.NewGuid(), Notes = Some<string?>(new string('n', AdvanceReplacement.NotesMaxLength + 1)) })));
    }

    [Fact]
    public void BillOverdue_NeedsAnAdvanceReplacement()
    {
        var validator = new BillOverdueCommandValidator();

        Assert.True(validator.Validate(new BillOverdueCommand { Id = Guid.NewGuid(), Force = Some<bool?>(true) }).IsValid);
        Assert.Equal(["Id"], Keys(validator.Validate(new BillOverdueCommand())));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static string[] Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
