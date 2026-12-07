// <copyright file="SaveUs1099PaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Handles <see cref="SaveUs1099PaymentCommand"/>: needs accounting access (Laravel policy "manageSettings"). The box must belong to
/// the form (422 on "box"); a supplier payment must be a payment in dollars (422 on "supplier_payment_id") and supplies the day and
/// the amount that are not sent; the amount is rounded to cents and must stay above zero. An update changes only the fields that
/// were sent.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="payments">The 1099 payment repository.</param>
/// <param name="supplierPayments">The supplier payment repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveUs1099PaymentCommandHandler(LedgerAccountingAccess access, IRepository<Us1099Payment> payments, IRepository<SupplierPayment> supplierPayments, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveUs1099PaymentCommand, Us1099PaymentDto>
{
    /// <inheritdoc/>
    public Task<Us1099PaymentDto> Handle(SaveUs1099PaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Cents(decimal amount)
    {
        var cents = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        return cents > 0m ? cents : throw Us1099Errors.Refuse("amount", "The amount field must be greater than 0.");
    }

    private static void EnsureBox(string form, string box)
    {
        if (!Us1099Vocabulary.IsBox(form, box))
        {
            throw Us1099Errors.BoxOutsideForm();
        }
    }

    private async Task<Us1099PaymentDto> HandleCoreAsync(SaveUs1099PaymentCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var payment = command.Id is { } id
            ? await ReviseAsync(id, command, cancellationToken).ConfigureAwait(false)
            : await CreateAsync(command, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Us1099PaymentDto.From(payment);
    }

    private async Task<Us1099Payment> ReviseAsync(Guid id, SaveUs1099PaymentCommand command, CancellationToken cancellationToken)
    {
        var payment = await payments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw Us1099Errors.PaymentMissing();
        var form = command.FormType.Or(payment.FormType) ?? payment.FormType;
        var box = command.Box.Or(payment.Box) ?? payment.Box;
        EnsureBox(form, box);
        payment.Revise(
            command.PaidOn.Or(payment.PaidOn) ?? payment.PaidOn,
            Cents(command.Amount.Or(payment.Amount) ?? payment.Amount),
            form,
            box,
            command.PaymentMethod.Or(payment.PaymentMethod),
            command.Reference.Or(payment.Reference));
        payments.Update(payment);
        return payment;
    }

    private async Task<Us1099Payment> CreateAsync(SaveUs1099PaymentCommand command, CancellationToken cancellationToken)
    {
        var form = command.FormType.Value!;
        var box = command.Box.Value!;
        EnsureBox(form, box);
        var supplierPayment = await FindSupplierPaymentAsync(command.SupplierPaymentId.Value, cancellationToken).ConfigureAwait(false);
        var paidOn = command.PaidOn.Value ?? supplierPayment?.PaidAt ?? default;
        var amount = Cents(command.Amount.Value ?? supplierPayment?.Amount ?? 0m);
        var payment = new Us1099Payment(command.RecipientId.Value.GetValueOrDefault(), supplierPayment?.Id, paidOn, amount, form, box);
        payment.Revise(paidOn, amount, form, box, command.PaymentMethod.Value, command.Reference.Value);
        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        return payment;
    }

    private async Task<SupplierPayment?> FindSupplierPaymentAsync(Guid? supplierPaymentId, CancellationToken cancellationToken)
    {
        if (supplierPaymentId is not { } id)
        {
            return null;
        }

        var supplierPayment = await supplierPayments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw Us1099Errors.Refuse("supplier_payment_id", "The selected supplier payment id is invalid.");
        return string.Equals(supplierPayment.Type, SupplierPayment.PaymentType, StringComparison.Ordinal)
            && string.Equals(supplierPayment.Currency, Us1099Vocabulary.Currency, StringComparison.OrdinalIgnoreCase)
                ? supplierPayment
                : throw Us1099Errors.Refuse("supplier_payment_id", "The selected supplier payment must be a payment in USD.");
    }
}
