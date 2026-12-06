// <copyright file="RunDeferredInvoicingCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class RunDeferredInvoicingCommandValidatorTests
{
    private static readonly DateOnly UpTo = new(2026, 6, 30);

    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task TheDateUpToWhichToInvoiceIsEnough() =>
        Assert.True((await Validate(WithUpTo())).IsValid);

    [Fact]
    public async Task TheDateUpToWhichToInvoiceIsRequired()
    {
        var result = await Validate(new RunDeferredInvoicingCommand());

        var error = result.Errors.Single();
        Assert.Equal(("up_to_date", "The up to date field is required."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task AKnownCustomerIsAccepted()
    {
        var contact = _invoices.Sales.AddContact("Acme");

        var result = await Validate(WithUpTo() with { ContactId = new Optional<Guid?>(contact.Id) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task AnUnknownCustomerIsRefused()
    {
        var result = await Validate(WithUpTo() with { ContactId = new Optional<Guid?>(Guid.NewGuid()) });

        var error = result.Errors.Single();
        Assert.Equal(("contact_id", "The selected contact id is invalid."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task ANullCustomerMeansEveryCustomer()
    {
        var result = await Validate(WithUpTo() with { ContactId = new Optional<Guid?>(null) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task TheDatesOfTheInvoicesCannotPrecedeTheDateUpTo()
    {
        var result = await Validate(WithUpTo() with
        {
            Date = new Optional<DateOnly?>(UpTo.AddDays(-1)),
            DueDate = new Optional<DateOnly?>(UpTo.AddDays(-1)),
        });

        Assert.Equal(
            [
                ("date", "The date field must be a date after or equal to up to date."),
                ("due_date", "The due date field must be a date after or equal to up to date."),
            ],
            [.. result.Errors.Select(e => (e.PropertyName, e.ErrorMessage)).Order()]);
    }

    [Fact]
    public async Task TheDatesOnOrAfterTheDateUpToAreAccepted()
    {
        var result = await Validate(WithUpTo() with
        {
            Date = new Optional<DateOnly?>(UpTo),
            DueDate = new Optional<DateOnly?>(UpTo.AddDays(30)),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task TheDatesAreNotComparedWithoutTheDateUpTo()
    {
        var result = await Validate(new RunDeferredInvoicingCommand
        {
            Date = new Optional<DateOnly?>(UpTo),
            DueDate = new Optional<DateOnly?>(UpTo),
        });

        Assert.Equal(["up_to_date"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task NullDatesAreNotChecked()
    {
        var result = await Validate(WithUpTo() with { Date = new Optional<DateOnly?>(null), DueDate = new Optional<DateOnly?>(null) });

        Assert.True(result.IsValid);
    }

    private static RunDeferredInvoicingCommand WithUpTo() => new() { UpToDate = new Optional<DateOnly?>(UpTo) };

    private Task<ValidationResult> Validate(RunDeferredInvoicingCommand command) =>
        new RunDeferredInvoicingCommandValidator(_invoices.Sales.Contacts).ValidateAsync(command);
}
