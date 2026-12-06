// <copyright file="BillingOverrideRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class BillingOverrideRulesTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    private readonly ProbeValidator _validator = new();

    [Fact]
    public async Task NoOverrides_AreValid() =>
        Assert.True((await Validate(BillingOverrides.None)).IsValid);

    [Fact]
    public async Task ADueDateBeforeTheDateIsRefused()
    {
        var result = await Validate(new BillingOverrides { Date = Set<DateOnly?>(Day), DueDate = Set<DateOnly?>(Day.AddDays(-1)) });

        Assert.Equal("due_date", result.Errors.Single().PropertyName);
        Assert.Equal("The due date field must be a date after or equal to date.", result.Errors.Single().ErrorMessage);
    }

    [Fact]
    public async Task ADueDateOnOrAfterTheDateIsAccepted()
    {
        var equal = await Validate(new BillingOverrides { Date = Set<DateOnly?>(Day), DueDate = Set<DateOnly?>(Day) });
        var later = await Validate(new BillingOverrides { Date = Set<DateOnly?>(Day), DueDate = Set<DateOnly?>(Day.AddDays(30)) });

        Assert.True(equal.IsValid);
        Assert.True(later.IsValid);
    }

    [Fact]
    public async Task ADueDateWithoutADateOrANullDueDateIsNotCompared()
    {
        var withoutDate = await Validate(new BillingOverrides { DueDate = Set<DateOnly?>(Day.AddDays(-100)) });
        var nullDate = await Validate(new BillingOverrides { Date = Set<DateOnly?>(null), DueDate = Set<DateOnly?>(Day.AddDays(-100)) });
        var nullDue = await Validate(new BillingOverrides { Date = Set<DateOnly?>(Day), DueDate = Set<DateOnly?>(null) });

        Assert.True(withoutDate.IsValid);
        Assert.True(nullDate.IsValid);
        Assert.True(nullDue.IsValid);
    }

    [Fact]
    public async Task TheTextsAtTheirMaximumLengthAreAccepted()
    {
        var result = await Validate(new BillingOverrides
        {
            Notes = Set<string?>(new string('n', Invoice.NotesMaxLength)),
            PaymentMethod = Set<string?>(new string('m', BillingOverrideRules.CodeMaxLength)),
            PaymentTerms = Set<string?>(new string('t', BillingOverrideRules.CodeMaxLength)),
            BankName = Set<string?>(new string('b', Invoice.ShortTextMaxLength)),
            BankIban = Set<string?>(new string('i', Invoice.BankIbanMaxLength)),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task TheTextsBeyondTheirMaximumLengthAreRefused()
    {
        var result = await Validate(new BillingOverrides
        {
            Notes = Set<string?>(new string('n', Invoice.NotesMaxLength + 1)),
            PaymentMethod = Set<string?>(new string('m', BillingOverrideRules.CodeMaxLength + 1)),
            PaymentTerms = Set<string?>(new string('t', BillingOverrideRules.CodeMaxLength + 1)),
            BankName = Set<string?>(new string('b', Invoice.ShortTextMaxLength + 1)),
            BankIban = Set<string?>(new string('i', Invoice.BankIbanMaxLength + 1)),
        });

        Assert.Equal(["bank_iban", "bank_name", "notes", "payment_method", "payment_terms"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The payment method field must not be greater than 4 characters.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task NullTextsAreNotChecked()
    {
        var result = await Validate(new BillingOverrides { Notes = Set<string?>(null), BankIban = Set<string?>(null) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public void NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => BillingOverrideRules.AddOverrideRules<Probe>(null!, c => c.Overrides));
        Assert.Throws<ArgumentNullException>(() => _validator.AddOverrideRules<Probe>(null!));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private Task<ValidationResult> Validate(BillingOverrides overrides) => _validator.ValidateAsync(new Probe(overrides));

    private sealed record Probe(BillingOverrides Overrides);

    private sealed class ProbeValidator : AbstractValidator<Probe>
    {
        public ProbeValidator()
        {
            this.AddOverrideRules(c => c.Overrides);
        }
    }
}
