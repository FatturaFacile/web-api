// <copyright file="SaveUs1099PaymentCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUs1099PaymentCommandValidatorTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Validate_AcceptsACompleteCreation()
    {
        var recipient = _harness.AddRecipient();

        var result = await Validator().ValidateAsync(Valid(recipient.Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheFieldsOfACreation()
    {
        var result = await Validator().ValidateAsync(new SaveUs1099PaymentCommand());

        Assert.Equal(["amount", "box", "form_type", "paid_on", "recipient_id"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownRecipient()
    {
        var result = await Validator().ValidateAsync(Valid(Guid.NewGuid()));

        Assert.Equal(["recipient_id"], Names(result));
    }

    [Fact]
    public async Task Validate_ASupplierPaymentReplacesTheDayAndTheAmount()
    {
        var recipient = _harness.AddRecipient();
        var supplierPayment = _harness.AddSupplierPayment();

        var result = await Validator().ValidateAsync(Valid(recipient.Id) with { PaidOn = default, Amount = default, SupplierPaymentId = Some<Guid?>(supplierPayment.Id) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownSupplierPayment()
    {
        var recipient = _harness.AddRecipient();

        var result = await Validator().ValidateAsync(Valid(recipient.Id) with { SupplierPaymentId = Some<Guid?>(Guid.NewGuid()) });

        Assert.Equal(["supplier_payment_id"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsASupplierPaymentThatIsReportedAlready()
    {
        var recipient = _harness.AddRecipient();
        var supplierPayment = _harness.AddSupplierPayment();
        _ = _harness.AddPayment(recipient, supplierPaymentId: supplierPayment.Id);

        var result = await Validator().ValidateAsync(Valid(recipient.Id) with { SupplierPaymentId = Some<Guid?>(supplierPayment.Id) });

        Assert.Equal("The supplier payment id has already been taken.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_RejectsAnAmountThatIsNotPositive()
    {
        var recipient = _harness.AddRecipient();

        var zero = await Validator().ValidateAsync(Valid(recipient.Id) with { Amount = Some<decimal?>(0m) });
        var negative = await Validator().ValidateAsync(Valid(recipient.Id) with { Amount = Some<decimal?>(-1m) });

        Assert.Equal(["amount"], Names(zero));
        Assert.Equal(["amount"], Names(negative));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownFormAndALongBox()
    {
        var recipient = _harness.AddRecipient();

        var unknown = await Validator().ValidateAsync(Valid(recipient.Id) with { FormType = Some<string?>("1099-K") });
        var longBox = await Validator().ValidateAsync(Valid(recipient.Id) with { Box = Some<string?>(new string('1', 11)) });
        var longestBox = await Validator().ValidateAsync(Valid(recipient.Id) with { Box = Some<string?>(new string('1', 10)) });

        Assert.Equal(["form_type"], Names(unknown));
        Assert.Equal(["box"], Names(longBox));
        Assert.True(longestBox.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsLongMethodAndReference()
    {
        var recipient = _harness.AddRecipient();

        var result = await Validator().ValidateAsync(Valid(recipient.Id) with { PaymentMethod = Some<string?>(new string('m', 21)), Reference = Some<string?>(new string('r', 121)) });
        var longest = await Validator().ValidateAsync(Valid(recipient.Id) with { PaymentMethod = Some<string?>(new string('m', 20)), Reference = Some<string?>(new string('r', 120)) });

        Assert.Equal(["payment_method", "reference"], Names(result));
        Assert.True(longest.IsValid);
    }

    [Fact]
    public async Task Validate_AnUpdateNeedsNoFieldsAndDoesNotCheckTheRecipientOrTheSupplierPayment()
    {
        var empty = await Validator().ValidateAsync(new SaveUs1099PaymentCommand(Guid.NewGuid()));
        var ignored = await Validator().ValidateAsync(new SaveUs1099PaymentCommand(Guid.NewGuid()) { RecipientId = Some<Guid?>(Guid.NewGuid()), SupplierPaymentId = Some<Guid?>(Guid.NewGuid()) });

        Assert.True(empty.IsValid);
        Assert.True(ignored.IsValid);
    }

    [Fact]
    public async Task Validate_AnUpdateCannotBlankTheFieldsItSends()
    {
        var result = await Validator().ValidateAsync(new SaveUs1099PaymentCommand(Guid.NewGuid())
        {
            PaidOn = Some<DateOnly?>(null),
            Amount = Some<decimal?>(null),
            FormType = Some<string?>(null),
            Box = Some<string?>(string.Empty),
        });

        Assert.Equal(["amount", "box", "form_type", "paid_on"], Names(result));
    }

    [Fact]
    public async Task Validate_AnUpdateRejectsAnAmountThatIsNotPositive()
    {
        var result = await Validator().ValidateAsync(new SaveUs1099PaymentCommand(Guid.NewGuid()) { Amount = Some<decimal?>(0m) });

        Assert.Equal(["amount"], Names(result));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUs1099PaymentCommand Valid(Guid recipientId) => new()
    {
        RecipientId = Some<Guid?>(recipientId),
        PaidOn = Some<DateOnly?>(new DateOnly(2026, 3, 10)),
        Amount = Some<decimal?>(100m),
        FormType = Some<string?>("1099-NEC"),
        Box = Some<string?>("1"),
    };

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private SaveUs1099PaymentCommandValidator Validator() => new(_harness.Recipients, _harness.SupplierPayments, _harness.Payments);
}
