// <copyright file="RmaValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Returns.Rmas;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class RmaValidatorsTests
{
    private static RmaLineInput ValidLine => new() { InvoiceItemId = Some<Guid?>(Guid.NewGuid()), Quantity = Some<decimal?>(1m) };

    [Fact]
    public void NewRma_NeedsACustomerASourceAReasonAndLines()
    {
        var validator = new CreateRmaCommandValidator();
        var valid = new CreateRmaCommand
        {
            ContactId = Some<Guid?>(Guid.NewGuid()),
            InvoiceId = Some<Guid?>(Guid.NewGuid()),
            ReasonCode = Some<string?>("defective"),
            Lines = Some<IReadOnlyList<RmaLineInput>?>([ValidLine]),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { InvoiceId = default, SalesOrderId = Some<Guid?>(Guid.NewGuid()) }).IsValid);
        Assert.Equal(["contact_id", "invoice_id", "lines", "reason_code", "sales_order_id"], Keys(validator.Validate(new CreateRmaCommand())));
        Assert.Equal(["invoice_id", "sales_order_id"], Keys(validator.Validate(valid with { InvoiceId = default })));
        Assert.Equal(["notes", "reason_code"], Keys(validator.Validate(valid with { Notes = Some<string?>(new string('n', 2001)), ReasonCode = Some<string?>(new string('r', 41)) })));
    }

    [Fact]
    public void RmaLines_AreCheckedOneByOne()
    {
        var validator = new CreateRmaCommandValidator();
        var valid = new CreateRmaCommand
        {
            ContactId = Some<Guid?>(Guid.NewGuid()),
            InvoiceId = Some<Guid?>(Guid.NewGuid()),
            ReasonCode = Some<string?>("other"),
        };

        Assert.Equal(["lines"], Keys(validator.Validate(valid with { Lines = Some<IReadOnlyList<RmaLineInput>?>(null) })));
        Assert.Equal(["lines"], Keys(validator.Validate(valid with { Lines = Some<IReadOnlyList<RmaLineInput>?>([]) })));
        Assert.Equal(["lines"], Keys(validator.Validate(valid with { Lines = Some<IReadOnlyList<RmaLineInput>?>([.. Enumerable.Range(0, RmaLineRules.MaxLines + 1).Select(_ => ValidLine)]) })));
        Assert.Equal(["lines.0.invoice_item_id", "lines.0.lot_number", "lines.0.quantity", "lines.0.reason_code", "lines.0.sales_order_item_id", "lines.0.serial_number"], Keys(validator.Validate(valid with
        {
            Lines = Some<IReadOnlyList<RmaLineInput>?>(
            [
                new RmaLineInput { Quantity = Some<decimal?>(0m), SerialNumber = Some<string?>(new string('s', 101)), LotNumber = Some<string?>(new string('l', 101)), ReasonCode = Some<string?>(new string('r', 41)) },
            ]),
        })));
        Assert.Equal(["lines.1.quantity"], Keys(validator.Validate(valid with
        {
            Lines = Some<IReadOnlyList<RmaLineInput>?>([ValidLine, new RmaLineInput { SalesOrderItemId = Some<Guid?>(Guid.NewGuid()), Quantity = Some<decimal?>(RmaLineRules.MaxQuantity + 1m) }]),
        })));
    }

    [Fact]
    public void ChangedRma_AcceptsAnythingButNeedsWhatIsSentFilled()
    {
        var validator = new UpdateRmaCommandValidator();

        Assert.True(validator.Validate(new UpdateRmaCommand()).IsValid);
        Assert.True(validator.Validate(new UpdateRmaCommand { ReasonCode = Some<string?>("other"), RequestedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)), OverrideWindow = Some<bool?>(true), Lines = Some<IReadOnlyList<RmaLineInput>?>([ValidLine]) }).IsValid);
        Assert.Equal(["lines", "reason_code", "requested_on"], Keys(validator.Validate(new UpdateRmaCommand { ReasonCode = Some<string?>(null), RequestedOn = Some<DateOnly?>(null), Lines = Some<IReadOnlyList<RmaLineInput>?>(null) })));
        Assert.Equal(["lines.0.quantity"], Keys(validator.Validate(new UpdateRmaCommand { Lines = Some<IReadOnlyList<RmaLineInput>?>([new RmaLineInput { InvoiceItemId = Some<Guid?>(Guid.NewGuid()), Quantity = Some<decimal?>(null) }]) })));
    }

    [Fact]
    public void Approval_ChecksTheWarehouseOnlyWhenSent()
    {
        var validator = new ApproveRmaCommandValidator();

        Assert.True(validator.Validate(new ApproveRmaCommand()).IsValid);
        Assert.True(validator.Validate(new ApproveRmaCommand { WarehouseId = Some<Guid?>(Guid.NewGuid()) }).IsValid);
        Assert.True(validator.Validate(new ApproveRmaCommand { WarehouseId = Some<Guid?>(null) }).IsValid);
    }

    [Fact]
    public void Rejection_NeedsAReason()
    {
        var validator = new RejectRmaCommandValidator();

        Assert.True(validator.Validate(new RejectRmaCommand { Reason = Some<string?>("Not ours") }).IsValid);
        Assert.Equal(["reason"], Keys(validator.Validate(new RejectRmaCommand())));
        Assert.Equal(["reason"], Keys(validator.Validate(new RejectRmaCommand { Reason = Some<string?>(new string('x', RejectRmaCommand.ReasonMaxLength + 1)) })));
    }

    [Fact]
    public void Receipt_ChecksItsLines()
    {
        var validator = new ReceiveRmaCommandValidator();

        Assert.True(validator.Validate(new ReceiveRmaCommand()).IsValid);
        Assert.True(validator.Validate(new ReceiveRmaCommand { WarehouseId = Some<Guid?>(Guid.NewGuid()), Lines = Some<IReadOnlyList<ReceiveRmaLineInput>?>([new ReceiveRmaLineInput { Id = Some<Guid?>(Guid.NewGuid()), QuantityReceived = Some<decimal?>(0m) }]) }).IsValid);
        Assert.Equal(["lines.0.id", "lines.0.quantity_received"], Keys(validator.Validate(new ReceiveRmaCommand { Lines = Some<IReadOnlyList<ReceiveRmaLineInput>?>([new ReceiveRmaLineInput { QuantityReceived = Some<decimal?>(-1m) }]) })));
    }

    [Fact]
    public void Inspection_NeedsADispositionForEveryLine()
    {
        var validator = new InspectRmaCommandValidator();
        var valid = new InspectRmaLineInput { Id = Some<Guid?>(Guid.NewGuid()), Disposition = Some<string?>("restock") };

        Assert.True(validator.Validate(new InspectRmaCommand { Lines = Some<IReadOnlyList<InspectRmaLineInput>?>([valid]) }).IsValid);
        Assert.Equal(["lines"], Keys(validator.Validate(new InspectRmaCommand())));
        Assert.Equal(["lines"], Keys(validator.Validate(new InspectRmaCommand { Lines = Some<IReadOnlyList<InspectRmaLineInput>?>([]) })));
        Assert.Equal(["lines.0.disposition", "lines.0.id", "lines.0.notes", "lines.0.quantity_inspected"], Keys(validator.Validate(new InspectRmaCommand
        {
            Lines = Some<IReadOnlyList<InspectRmaLineInput>?>(
            [
                new InspectRmaLineInput { Disposition = Some<string?>("bin"), QuantityInspected = Some<decimal?>(0m), Notes = Some<string?>(new string('n', 2001)) },
            ]),
        })));
    }

    [Fact]
    public void Resolution_NeedsAKnownTypeAndSaneAmounts()
    {
        var validator = new ResolveRmaCommandValidator();

        Assert.True(validator.Validate(new ResolveRmaCommand { ResolutionType = Some<string?>("repair") }).IsValid);
        Assert.True(validator.Validate(new ResolveRmaCommand { ResolutionType = Some<string?>("credit_note"), RefundAmount = Some<decimal?>(10m), CreditNoteReference = Some<string?>("NC-1"), WarehouseId = Some<Guid?>(Guid.NewGuid()), Notes = Some<string?>("ok") }).IsValid);
        Assert.Equal(["resolution_type"], Keys(validator.Validate(new ResolveRmaCommand())));
        Assert.Equal(["credit_note_reference", "notes", "refund_amount", "resolution_type"], Keys(validator.Validate(new ResolveRmaCommand
        {
            ResolutionType = Some<string?>("gift"),
            RefundAmount = Some<decimal?>(-1m),
            CreditNoteReference = Some<string?>(new string('c', 101)),
            Notes = Some<string?>(new string('n', 2001)),
        })));
    }

    [Fact]
    public void RmaList_ChecksItsFilters()
    {
        var validator = new ListRmasQueryValidator();
        var grid = new GridRequest();

        Assert.True(validator.Validate(new ListRmasQuery(grid, null, null, null, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListRmasQuery(grid, "approved", Guid.NewGuid().ToString(), "other", "0001", "2026-01-01", "2026-12-31")).IsValid);
        Assert.Equal(["ContactId", "From", "ReasonCode", "Search", "Status", "To"], Keys(validator.Validate(new ListRmasQuery(grid, "gone", "x", new string('r', 41), new string('s', 101), "01/01/2026", "tomorrow"))));
    }

    [Fact]
    public void RmaSources_NeedACustomer()
    {
        var validator = new ListRmaSourcesQueryValidator();

        Assert.True(validator.Validate(new ListRmaSourcesQuery(Guid.NewGuid().ToString())).IsValid);
        Assert.Equal(["ContactId"], Keys(validator.Validate(new ListRmaSourcesQuery(null))));
        Assert.Equal(["ContactId"], Keys(validator.Validate(new ListRmaSourcesQuery("x"))));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static string[] Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
