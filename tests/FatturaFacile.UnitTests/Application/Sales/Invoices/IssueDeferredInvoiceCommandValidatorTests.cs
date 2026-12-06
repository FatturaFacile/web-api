// <copyright file="IssueDeferredInvoiceCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class IssueDeferredInvoiceCommandValidatorTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task ExistingNotesAreAccepted()
    {
        var first = _invoices.Delivery.AddNote("DDT-2026-0001");
        var second = _invoices.Delivery.AddNote("DDT-2026-0002");

        var result = await Validate(Command(first.Id.ToString("D"), second.Id.ToString("D")));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task TheListOfNotesIsRequired()
    {
        var result = await Validate(new IssueDeferredInvoiceCommand());

        var error = result.Errors.Single();
        Assert.Equal(("delivery_note_ids", "The delivery note ids field is required."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task AnEmptyListIsRefused()
    {
        var result = await Validate(Command());

        var error = result.Errors.Single();
        Assert.Equal(("delivery_note_ids", "The delivery note ids field must have at least 1 items."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task MoreThanTwoHundredNotesAreRefused()
    {
        var note = _invoices.Delivery.AddNote("DDT-2026-0001");
        var ids = Enumerable.Repeat(note.Id.ToString("D"), IssueDeferredInvoiceCommandValidator.MaxNotes + 1).ToArray();

        var result = await Validate(Command(ids));

        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The delivery note ids field must not have more than 200 items.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AnIdThatIsNotAUuidIsRefused()
    {
        var result = await Validate(Command("not-a-uuid", Guid.NewGuid().ToString("N")));

        Assert.Equal(["delivery_note_ids.0", "delivery_note_ids.1"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal("The delivery note ids.0 field must be a valid UUID.", result.Errors.First(e => string.Equals(e.PropertyName, "delivery_note_ids.0", StringComparison.Ordinal)).ErrorMessage);
    }

    [Fact]
    public async Task ARepeatedIdIsRefused()
    {
        var note = _invoices.Delivery.AddNote("DDT-2026-0001");
        var id = note.Id.ToString("D");

        var result = await Validate(Command(id, id));

        var error = result.Errors.Single();
        Assert.Equal(("delivery_note_ids.1", "The delivery note ids.1 field has a duplicate value."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task AnUnknownNoteIsRefused()
    {
        var result = await Validate(Command(Guid.NewGuid().ToString("D")));

        var error = result.Errors.Single();
        Assert.Equal(("delivery_note_ids.0", "The selected delivery note ids.0 is invalid."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task TheOverridesAreChecked()
    {
        var note = _invoices.Delivery.AddNote("DDT-2026-0001");
        var command = Command(note.Id.ToString("D")) with
        {
            Overrides = new BillingOverrides
            {
                Date = new Optional<DateOnly?>(new DateOnly(2026, 6, 15)),
                DueDate = new Optional<DateOnly?>(new DateOnly(2026, 6, 1)),
            },
        };

        var result = await Validate(command);

        Assert.Equal("due_date", result.Errors.Single().PropertyName);
    }

    private static IssueDeferredInvoiceCommand Command(params string[] ids) =>
        new() { DeliveryNoteIds = new Optional<IReadOnlyList<string>?>(ids) };

    private Task<ValidationResult> Validate(IssueDeferredInvoiceCommand command) =>
        new IssueDeferredInvoiceCommandValidator(_invoices.Delivery.Notes).ValidateAsync(command);
}
