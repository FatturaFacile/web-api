// <copyright file="SaveUs1099PaymentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUs1099PaymentCommandHandlerTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Handle_CreatesAPayment()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();

        var dto = await Handler().Handle(
            new SaveUs1099PaymentCommand
            {
                RecipientId = Some<Guid?>(recipient.Id),
                PaidOn = Some<DateOnly?>(new DateOnly(2026, 3, 10)),
                Amount = Some<decimal?>(125.456m),
                FormType = Some<string?>("1099-MISC"),
                Box = Some<string?>("10"),
                PaymentMethod = Some<string?>("check"),
                Reference = Some<string?>("REF"),
            },
            CancellationToken.None);

        Assert.Equal((recipient.Id, null, "2026-03-10", "125.46", "USD", "1099-MISC", "10", "check", "REF"), (dto.RecipientId, dto.SupplierPaymentId, dto.PaidOn, dto.Amount, dto.Currency, dto.FormType, dto.Box, dto.PaymentMethod, dto.Reference));
        _ = Assert.Single(_harness.Payments.Added);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreateTakesTheDayAndTheAmountOfTheSupplierPayment()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        var supplierPayment = _harness.AddSupplierPayment(paidAt: "2026-04-15", amount: 321.5m);

        var dto = await Handler().Handle(NewPayment(recipient.Id) with { SupplierPaymentId = Some<Guid?>(supplierPayment.Id), PaidOn = default, Amount = default }, CancellationToken.None);

        Assert.Equal((supplierPayment.Id, "2026-04-15", "321.50"), (dto.SupplierPaymentId, dto.PaidOn, dto.Amount));
    }

    [Fact]
    public async Task Handle_CreateKeepsTheDayAndTheAmountThatAreSentWithASupplierPayment()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        var supplierPayment = _harness.AddSupplierPayment(paidAt: "2026-04-15", amount: 321.5m, currency: "usd");

        var dto = await Handler().Handle(
            NewPayment(recipient.Id) with { SupplierPaymentId = Some<Guid?>(supplierPayment.Id), PaidOn = Some<DateOnly?>(new DateOnly(2026, 5, 1)), Amount = Some<decimal?>(10m) },
            CancellationToken.None);

        Assert.Equal(("2026-05-01", "10.00"), (dto.PaidOn, dto.Amount));
    }

    [Fact]
    public async Task Handle_CreateRefusesAnUnknownSupplierPayment()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(NewPayment(recipient.Id) with { SupplierPaymentId = Some<Guid?>(Guid.NewGuid()) }, CancellationToken.None));

        Assert.Equal(["supplier_payment_id"], error.Errors.Keys);
    }

    [Theory]
    [InlineData(SupplierPayment.BankFeeType, "USD")]
    [InlineData(SupplierPayment.PaymentType, "EUR")]
    [InlineData(SupplierPayment.PaymentType, null)]
    public async Task Handle_CreateRefusesASupplierPaymentThatIsNotAPaymentInDollars(string type, string? currency)
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        var supplierPayment = _harness.AddSupplierPayment(type: type, currency: currency);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(NewPayment(recipient.Id) with { SupplierPaymentId = Some<Guid?>(supplierPayment.Id) }, CancellationToken.None));

        Assert.Equal(["supplier_payment_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_CreateRefusesABoxOfAnotherForm()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(NewPayment(recipient.Id) with { Box = Some<string?>("10") }, CancellationToken.None));

        Assert.Equal(["box"], error.Errors.Keys);
    }

    [Theory]
    [InlineData(0.004)]
    [InlineData(0)]
    public async Task Handle_CreateRefusesAnAmountThatRoundsToZero(double amount)
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(NewPayment(recipient.Id) with { Amount = Some<decimal?>(Math.Round((decimal)amount, 8, MidpointRounding.ToEven)) }, CancellationToken.None));

        Assert.Equal(["amount"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_CreateWithoutAnAmountOrASupplierPaymentIsRefused()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new SaveUs1099PaymentCommand { RecipientId = Some<Guid?>(recipient.Id), FormType = Some<string?>("1099-NEC"), Box = Some<string?>("1") }, CancellationToken.None));

        Assert.Equal(["amount"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheFieldsThatAreNotSent()
    {
        _harness.GrantAccounting();
        var payment = _harness.AddPayment(_harness.AddRecipient(), amount: 100m);

        var dto = await Handler().Handle(new SaveUs1099PaymentCommand(payment.Id) { Amount = Some<decimal?>(200m) }, CancellationToken.None);

        Assert.Equal(("2026-03-10", "200.00", "1099-NEC", "1"), (dto.PaidOn, dto.Amount, dto.FormType, dto.Box));
    }

    [Fact]
    public async Task Handle_UpdateChangesTheSuppliedFieldsAndIgnoresTheRecipient()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        var payment = _harness.AddPayment(recipient);

        var dto = await Handler().Handle(
            new SaveUs1099PaymentCommand(payment.Id)
            {
                RecipientId = Some<Guid?>(Guid.NewGuid()),
                PaidOn = Some<DateOnly?>(new DateOnly(2026, 6, 1)),
                FormType = Some<string?>("1099-MISC"),
                Box = Some<string?>("2"),
                PaymentMethod = Some<string?>("ach"),
                Reference = Some<string?>("R-1"),
            },
            CancellationToken.None);

        Assert.Equal((recipient.Id, "2026-06-01", "1099-MISC", "2", "ach", "R-1"), (dto.RecipientId, dto.PaidOn, dto.FormType, dto.Box, dto.PaymentMethod, dto.Reference));
    }

    [Fact]
    public async Task Handle_UpdateWithExplicitNullsClearsTheOptionalFields()
    {
        _harness.GrantAccounting();
        var payment = _harness.AddPayment(_harness.AddRecipient());
        payment.Revise(payment.PaidOn, payment.Amount, payment.FormType, payment.Box, "check", "REF");

        var dto = await Handler().Handle(new SaveUs1099PaymentCommand(payment.Id) { PaymentMethod = Some<string?>(null), Reference = Some<string?>(null) }, CancellationToken.None);

        Assert.Equal((null, null), (dto.PaymentMethod, dto.Reference));
    }

    [Fact]
    public async Task Handle_UpdateChecksTheBoxAgainstTheMergedForm()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        var nec = _harness.AddPayment(recipient);
        var misc = _harness.AddPayment(recipient, form: "1099-MISC", box: "10");

        var boxOnly = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new SaveUs1099PaymentCommand(nec.Id) { Box = Some<string?>("10") }, CancellationToken.None));
        var formOnly = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new SaveUs1099PaymentCommand(misc.Id) { FormType = Some<string?>("1099-NEC") }, CancellationToken.None));
        var both = await Handler().Handle(new SaveUs1099PaymentCommand(misc.Id) { FormType = Some<string?>("1099-NEC"), Box = Some<string?>("4") }, CancellationToken.None);

        Assert.Equal(["box"], boxOnly.Errors.Keys);
        Assert.Equal(["box"], formOnly.Errors.Keys);
        Assert.Equal(("1099-NEC", "4"), (both.FormType, both.Box));
    }

    [Fact]
    public async Task Handle_UpdateRefusesAnAmountThatRoundsToZero()
    {
        _harness.GrantAccounting();
        var payment = _harness.AddPayment(_harness.AddRecipient());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new SaveUs1099PaymentCommand(payment.Id) { Amount = Some<decimal?>(0.001m) }, CancellationToken.None));

        Assert.Equal(["amount"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_UpdateOfAMissingPaymentIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveUs1099PaymentCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new SaveUs1099PaymentCommand(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUs1099PaymentCommand NewPayment(Guid recipientId) => new()
    {
        RecipientId = Some<Guid?>(recipientId),
        PaidOn = Some<DateOnly?>(new DateOnly(2026, 3, 10)),
        Amount = Some<decimal?>(100m),
        FormType = Some<string?>("1099-NEC"),
        Box = Some<string?>("1"),
    };

    private SaveUs1099PaymentCommandHandler Handler() => new(_harness.Access, _harness.Payments, _harness.SupplierPayments, _harness.Ledger.UnitOfWork.Object);
}
