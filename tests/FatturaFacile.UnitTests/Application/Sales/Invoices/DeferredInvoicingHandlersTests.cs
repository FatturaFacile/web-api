// <copyright file="DeferredInvoicingHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class DeferredInvoicingHandlersTests
{
    private static readonly DateOnly UpTo = new(2026, 6, 30);

    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Issue_InvoicesTheNotesGivenAsText()
    {
        var contact = Guid.NewGuid();
        var first = _invoices.AddIssuedNote(contact, number: "DDT-2026-0001");
        var second = _invoices.AddIssuedNote(contact, number: "DDT-2026-0002");
        var command = new IssueDeferredInvoiceCommand
        {
            DeliveryNoteIds = new Optional<IReadOnlyList<string>?>([first.Id.ToString("D"), second.Id.ToString("D")]),
            Overrides = new BillingOverrides { Notes = new Optional<string?>("Monthly") },
        };

        var dto = await new IssueDeferredInvoiceCommandHandler(_invoices.Deferred).Handle(command, CancellationToken.None);

        Assert.Equal((contact, 20m, "Monthly"), (dto.ContactId, dto.TotalNet, dto.Notes));
        Assert.Equal((DeliveryNoteStatus.Invoiced, DeliveryNoteStatus.Invoiced), (first.Status, second.Status));
    }

    [Fact]
    public async Task Issue_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new IssueDeferredInvoiceCommandHandler(_invoices.Deferred).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Run_InvoicesTheDispatchedNotesUpToTheDate()
    {
        var contact = Guid.NewGuid();
        var note = _invoices.AddIssuedNote(contact, number: "DDT-2026-0001", date: new DateOnly(2026, 6, 1));
        var command = new RunDeferredInvoicingCommand
        {
            UpToDate = new Optional<DateOnly?>(UpTo),
            ContactId = new Optional<Guid?>(contact),
            Date = new Optional<DateOnly?>(new DateOnly(2026, 7, 1)),
            DueDate = new Optional<DateOnly?>(new DateOnly(2026, 7, 31)),
        };

        var result = await new RunDeferredInvoicingCommandHandler(_invoices.DeferredRun).Handle(command, CancellationToken.None);

        var invoice = Assert.Single(result.Invoices);
        Assert.Equal((new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)), (invoice.Date, invoice.DueDate));
        Assert.Equal(DeliveryNoteStatus.Invoiced, note.Status);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Run_WithoutContactOrDatesUsesTheDefaults()
    {
        _ = _invoices.AddIssuedNote(Guid.NewGuid(), number: "DDT-2026-0001", date: new DateOnly(2026, 6, 1));
        var command = new RunDeferredInvoicingCommand { UpToDate = new Optional<DateOnly?>(UpTo) };

        var result = await new RunDeferredInvoicingCommandHandler(_invoices.DeferredRun).Handle(command, CancellationToken.None);

        var invoice = Assert.Single(result.Invoices);
        Assert.Equal((SalesFixtures.Today, SalesFixtures.Today.AddDays(30)), (invoice.Date, invoice.DueDate));
    }

    [Fact]
    public async Task Run_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new RunDeferredInvoicingCommandHandler(_invoices.DeferredRun).Handle(null!, CancellationToken.None));
}
