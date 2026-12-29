// <copyright file="InvoiceSmallValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceSmallValidatorsTests
{
    private readonly UpdateInvoiceCommandValidator _update = new();
    private readonly DepositInvoiceCommandValidator _deposit = new();
    private readonly RecordInvoicePaymentCommandValidator _payment = new();

    [Fact]
    public async Task Update_WithoutFields_IsValid() =>
        Assert.True((await _update.ValidateAsync(new UpdateInvoiceCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Update_ChecksNotesAndLocale()
    {
        var tooLong = await _update.ValidateAsync(new UpdateInvoiceCommand(Guid.NewGuid()) { Notes = Set<string?>(new string('n', Invoice.NotesMaxLength + 1)) });
        var nullLocale = await _update.ValidateAsync(new UpdateInvoiceCommand(Guid.NewGuid()) { Locale = Set<string?>(null) });
        var badLocale = await _update.ValidateAsync(new UpdateInvoiceCommand(Guid.NewGuid()) { Locale = Set<string?>("xx") });
        var goodLocale = await _update.ValidateAsync(new UpdateInvoiceCommand(Guid.NewGuid()) { Locale = Set<string?>("en") });

        Assert.Equal(["notes"], Fields(tooLong));
        Assert.Equal(["locale"], Fields(nullLocale));
        Assert.Equal(["locale"], Fields(badLocale));
        Assert.True(goodLocale.IsValid);
    }

    [Fact]
    public async Task Deposit_ThePercentageIsRequired()
    {
        var result = await _deposit.ValidateAsync(new DepositInvoiceCommand(Guid.NewGuid()));

        Assert.Equal(["percentage"], Fields(result));
        Assert.Equal("The percentage field is required.", result.Errors.Single().ErrorMessage);
    }

    [Theory]
    [InlineData(0, "The percentage field must be greater than 0.")]
    [InlineData(-5, "The percentage field must be greater than 0.")]
    [InlineData(100.5, "The percentage field must not be greater than 100.")]
    public async Task Deposit_ThePercentageMustBeBetweenZeroAndOneHundred(double percentage, string message)
    {
        var result = await _deposit.ValidateAsync(new DepositInvoiceCommand(Guid.NewGuid()) { Percentage = Set<decimal?>(Math.Round((decimal)percentage, 8, MidpointRounding.ToEven)) });

        Assert.Equal(message, result.Errors.Single().ErrorMessage);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(100)]
    public async Task Deposit_AValidPercentageIsAccepted(double percentage) =>
        Assert.True((await _deposit.ValidateAsync(new DepositInvoiceCommand(Guid.NewGuid()) { Percentage = Set<decimal?>(Math.Round((decimal)percentage, 8, MidpointRounding.ToEven)) })).IsValid);

    [Fact]
    public async Task Payment_AmountAndDateAreRequired()
    {
        var result = await _payment.ValidateAsync(new RecordInvoicePaymentCommand(Guid.NewGuid()));

        Assert.Equal(["amount", "paid_at"], Fields(result));
    }

    [Fact]
    public async Task Payment_TheAmountMustBePositive()
    {
        var result = await _payment.ValidateAsync(Valid() with { Amount = Set<decimal?>(0m) });

        Assert.Equal("The amount field must be greater than 0.", result.Errors.Single().ErrorMessage);
    }

    [Theory]
    [InlineData("MP01", true)]
    [InlineData("MP10", true)]
    [InlineData("MP23", true)]
    [InlineData("MP00", false)]
    [InlineData("MP24", false)]
    [InlineData("XX01", false)]
    public async Task Payment_TheMethodMustBeAnMpCode(string method, bool valid)
    {
        var result = await _payment.ValidateAsync(Valid() with { PaymentMethod = Set<string?>(method) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Payment_ReferenceAndNotesAreBounded()
    {
        var result = await _payment.ValidateAsync(Valid() with
        {
            Reference = Set<string?>(new string('r', InvoicePayment.ReferenceMaxLength + 1)),
            Notes = Set<string?>(new string('n', InvoicePayment.NotesMaxLength + 1)),
        });

        Assert.Equal(["notes", "reference"], Fields(result));
    }

    private static RecordInvoicePaymentCommand Valid() =>
        new(Guid.NewGuid()) { Amount = Set<decimal?>(10m), PaidAt = Set<DateOnly?>(new DateOnly(2026, 6, 15)) };

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
