// <copyright file="SalesReturnValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Returns;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Returns;

public sealed class SalesReturnValidatorsTests
{
    private readonly ReturnsHarness _returns = new();

    [Fact]
    public async Task Create_WithANoteAndALine_IsValid()
    {
        var note = _returns.IssuedNote();

        Assert.True((await ValidateCreate(ValidCreate(note.Id))).IsValid);
    }

    [Fact]
    public async Task Create_WithAnInvoiceAndNoNote_IsValid()
    {
        var invoice = _returns.PostedInvoice();

        Assert.True((await ValidateCreate(ValidCreate(null) with { InvoiceId = Set<Guid?>(invoice.Id) })).IsValid);
    }

    [Fact]
    public async Task Create_WithoutAnything_ReportsTheRequiredFields()
    {
        var result = await ValidateCreate(new CreateSalesReturnCommand());

        Assert.Equal(["delivery_note_id", "invoice_id", "items", "reason"], Fields(result));
    }

    [Fact]
    public async Task Create_RefusesUnknownDocumentsAndAWarehouseOfAnotherTenant()
    {
        var command = ValidCreate(Guid.NewGuid()) with
        {
            InvoiceId = Set<Guid?>(Guid.NewGuid()),
            WarehouseId = Set<Guid?>(Guid.NewGuid()),
        };
        _ = _returns.Documents.Sales.AddWarehouse();

        Assert.Equal(["delivery_note_id", "invoice_id", "warehouse_id"], Fields(await ValidateCreate(command)));
    }

    [Fact]
    public async Task Create_RefusesTooLongTexts()
    {
        var note = _returns.IssuedNote();
        var command = ValidCreate(note.Id) with
        {
            Reason = Set<string?>(new string('r', SalesReturn.ReasonMaxLength + 1)),
            Notes = Set<string?>(new string('n', SalesReturn.NotesMaxLength + 1)),
        };

        Assert.Equal(["notes", "reason"], Fields(await ValidateCreate(command)));
    }

    [Fact]
    public async Task Create_RefusesAnEmptyOrAnOversizedLineList()
    {
        var note = _returns.IssuedNote();
        var oversized = Enumerable.Repeat(Line(), CreateSalesReturnCommandValidator.MaxItems + 1).ToList();

        Assert.Equal(["items"], Fields(await ValidateCreate(ValidCreate(note.Id) with { Items = Set<IReadOnlyList<SalesReturnLineInput>?>([]) })));
        Assert.Equal(["items"], Fields(await ValidateCreate(ValidCreate(note.Id) with { Items = Set<IReadOnlyList<SalesReturnLineInput>?>(oversized) })));
    }

    [Fact]
    public async Task Create_ChecksEveryLine()
    {
        var note = _returns.IssuedNote();
        var lines = new List<SalesReturnLineInput>
        {
            new(null, null, null, null, null),
            new(Guid.NewGuid(), null, 0m, null, null),
            new(Guid.NewGuid(), null, 1.00001m, "lost", null),
            new(Guid.NewGuid(), null, 1m, SalesReturnConditions.Damaged, false),
        };

        var result = await ValidateCreate(ValidCreate(note.Id) with { Items = Set<IReadOnlyList<SalesReturnLineInput>?>(lines) });

        Assert.Equal(
            ["items.0.delivery_note_item_id", "items.0.invoice_item_id", "items.0.quantity", "items.1.quantity", "items.2.condition", "items.2.quantity"],
            Fields(result));
    }

    [Fact]
    public async Task Create_AndReceive_AcceptAWarehouseOfTheTenant()
    {
        var warehouse = _returns.Documents.Sales.AddWarehouse();
        var note = _returns.IssuedNote();

        var create = await ValidateCreate(ValidCreate(note.Id) with { WarehouseId = Set<Guid?>(warehouse.Id) });
        var receive = await ValidateReceive(new ReceiveSalesReturnCommand(Guid.NewGuid()) { WarehouseId = Set<Guid?>(warehouse.Id) });

        Assert.True(create.IsValid);
        Assert.True(receive.IsValid);
    }

    [Fact]
    public async Task Receive_AcceptsNoLinesAndValidLines()
    {
        Assert.True((await ValidateReceive(new ReceiveSalesReturnCommand(Guid.NewGuid()))).IsValid);
        Assert.True((await ValidateReceive(Receive(new ReceiveLineInput(Guid.NewGuid(), 1m, SalesReturnConditions.Damaged, true)))).IsValid);
    }

    [Fact]
    public async Task Receive_RefusesAnUnknownWarehouseAndTooManyLines()
    {
        var lines = Enumerable.Range(0, ReceiveSalesReturnCommandValidator.MaxItems + 1).Select(_ => new ReceiveLineInput(Guid.NewGuid(), 1m, null, null)).ToList();
        var command = new ReceiveSalesReturnCommand(Guid.NewGuid())
        {
            WarehouseId = Set<Guid?>(Guid.NewGuid()),
            Items = Set<IReadOnlyList<ReceiveLineInput>?>(lines),
        };

        Assert.Equal(["items", "warehouse_id"], Fields(await ValidateReceive(command)));
    }

    [Fact]
    public async Task Receive_ChecksEveryLine()
    {
        var duplicate = Guid.NewGuid();
        var result = await ValidateReceive(Receive(
            new ReceiveLineInput(null, null, null, null),
            new ReceiveLineInput(duplicate, -1m, "lost", null),
            new ReceiveLineInput(duplicate, 1.00001m, null, null)));

        Assert.Equal(
            ["items.0.id", "items.0.quantity_received", "items.1.condition", "items.1.quantity_received", "items.2.id", "items.2.quantity_received"],
            Fields(result));
    }

    [Fact]
    public void Reject_RequiresAReasonThatFits()
    {
        var validator = new RejectSalesReturnCommandValidator();

        Assert.True(validator.Validate(new RejectSalesReturnCommand(Guid.NewGuid(), "No")).IsValid);
        Assert.Equal("reason", Assert.Single(validator.Validate(new RejectSalesReturnCommand(Guid.NewGuid(), " ")).Errors).PropertyName);
        Assert.Equal("reason", Assert.Single(validator.Validate(new RejectSalesReturnCommand(Guid.NewGuid(), new string('r', SalesReturn.RejectionReasonMaxLength + 1))).Errors).PropertyName);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static SalesReturnLineInput Line() => new(Guid.NewGuid(), null, 1m, null, null);

    private static CreateSalesReturnCommand ValidCreate(Guid? note) => new()
    {
        DeliveryNoteId = Set<Guid?>(note),
        Reason = Set<string?>("Broken"),
        Notes = Set<string?>("Please"),
        Items = Set<IReadOnlyList<SalesReturnLineInput>?>([Line()]),
    };

    private static ReceiveSalesReturnCommand Receive(params ReceiveLineInput[] lines) =>
        new(Guid.NewGuid()) { Items = Set<IReadOnlyList<ReceiveLineInput>?>(lines) };

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<ValidationResult> ValidateReceive(ReceiveSalesReturnCommand command) =>
        new ReceiveSalesReturnCommandValidator(_returns.Documents.Sales.Warehouses).ValidateAsync(command);

    private Task<ValidationResult> ValidateCreate(CreateSalesReturnCommand command) =>
        new CreateSalesReturnCommandValidator(_returns.Documents.Delivery.Notes, _returns.Documents.Invoices, _returns.Documents.Sales.Warehouses).ValidateAsync(command);
}
