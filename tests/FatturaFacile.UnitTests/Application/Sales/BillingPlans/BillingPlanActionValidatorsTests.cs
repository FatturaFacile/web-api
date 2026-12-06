// <copyright file="BillingPlanActionValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class BillingPlanActionValidatorsTests
{
    private static readonly DateOnly Date = new(2026, 7, 1);

    [Fact]
    public async Task Run_WithADate_IsValid() =>
        Assert.True((await new RunBillingPlansCommandValidator().ValidateAsync(new RunBillingPlansCommand { UpToDate = Set<DateOnly?>(Date) })).IsValid);

    [Fact]
    public async Task Run_WithoutADate_ReportsIt()
    {
        var result = await new RunBillingPlansCommandValidator().ValidateAsync(new RunBillingPlansCommand());

        Assert.Equal(["up_to_date"], Fields(result));
        Assert.Equal("The up to date field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Run_WithANullDate_ReportsIt() =>
        Assert.Equal(["up_to_date"], Fields(await new RunBillingPlansCommandValidator().ValidateAsync(new RunBillingPlansCommand { UpToDate = Set<DateOnly?>(null) })));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("active")]
    [InlineData("completed")]
    [InlineData("cancelled")]
    [InlineData(" active ")]
    public async Task List_AKnownOrBlankStatus_IsValid(string? status) =>
        Assert.True((await new ListBillingPlansQueryValidator().ValidateAsync(new ListBillingPlansQuery(GridRequest.Default, Status: status))).IsValid);

    [Theory]
    [InlineData("bogus")]
    [InlineData("Active")]
    public async Task List_AnUnknownStatus_ReportsIt(string status)
    {
        var result = await new ListBillingPlansQueryValidator().ValidateAsync(new ListBillingPlansQuery(GridRequest.Default, Status: status));

        Assert.Equal(["status"], Fields(result));
        Assert.Equal("The selected status is invalid.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Invoice_WithoutOverrides_IsValid() =>
        Assert.True((await Validate(BillingOverrides.None)).IsValid);

    [Fact]
    public async Task Invoice_WithValidOverrides_IsValid()
    {
        var overrides = new BillingOverrides
        {
            Date = Set<DateOnly?>(Date),
            DueDate = Set<DateOnly?>(Date.AddDays(30)),
            Notes = Set<string?>(new string('n', Invoice.NotesMaxLength)),
            PaymentMethod = Set<string?>("MP01"),
            PaymentTerms = Set<string?>("TP02"),
            BankName = Set<string?>(new string('b', Invoice.ShortTextMaxLength)),
            BankIban = Set<string?>(new string('i', Invoice.BankIbanMaxLength)),
        };

        Assert.True((await Validate(overrides)).IsValid);
    }

    [Fact]
    public async Task Invoice_ADueDateBeforeTheDate_ReportsIt()
    {
        var result = await Validate(new BillingOverrides { Date = Set<DateOnly?>(Date), DueDate = Set<DateOnly?>(Date.AddDays(-1)) });

        Assert.Equal(["due_date"], Fields(result));
        Assert.Equal("The due date field must be a date after or equal to date.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Invoice_ADueDateWithoutADate_IsValid() =>
        Assert.True((await Validate(new BillingOverrides { DueDate = Set<DateOnly?>(Date.AddDays(-400)) })).IsValid);

    [Fact]
    public async Task Invoice_ADueDateEqualToTheDate_IsValid() =>
        Assert.True((await Validate(new BillingOverrides { Date = Set<DateOnly?>(Date), DueDate = Set<DateOnly?>(Date) })).IsValid);

    [Fact]
    public async Task Invoice_TextsBeyondTheirLimits_AreReported()
    {
        var overrides = new BillingOverrides
        {
            Notes = Set<string?>(new string('n', Invoice.NotesMaxLength + 1)),
            PaymentMethod = Set<string?>("MP012"),
            PaymentTerms = Set<string?>("TP023"),
            BankName = Set<string?>(new string('b', Invoice.ShortTextMaxLength + 1)),
            BankIban = Set<string?>(new string('i', Invoice.BankIbanMaxLength + 1)),
        };

        var result = await Validate(overrides);

        Assert.Equal(["bank_iban", "bank_name", "notes", "payment_method", "payment_terms"], Fields(result));
        Assert.Contains(result.Errors, e => e.ErrorMessage.Equals("The payment method field must not be greater than 4 characters.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Invoice_NullTexts_AreValid() =>
        Assert.True((await Validate(new BillingOverrides { Notes = Set<string?>(null), PaymentMethod = Set<string?>(null), BankIban = Set<string?>(null) })).IsValid);

    private static Optional<T> Set<T>(T value) => new(value);

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static Task<ValidationResult> Validate(BillingOverrides overrides) =>
        new InvoiceBillingPlanItemCommandValidator().ValidateAsync(new InvoiceBillingPlanItemCommand(Guid.NewGuid(), Guid.NewGuid()) { Overrides = overrides });
}
