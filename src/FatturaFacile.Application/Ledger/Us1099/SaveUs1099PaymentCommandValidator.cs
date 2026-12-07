// <copyright file="SaveUs1099PaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Validates <see cref="SaveUs1099PaymentCommand"/> (Laravel "Us1099Controller@storePayment" and "updatePayment"): on creation the
/// recipient (it must exist in the tenant) and the form and box are required, the supplier payment must exist and not be reported
/// yet, and the day and the amount are required unless a supplier payment is given; the amount is greater than zero, the form is
/// known and the texts have their maximum lengths. On an update the fields that are sent cannot be blanked. Whether the box belongs
/// to the form is checked by the handler, which sees the stored values.
/// </summary>
public sealed class SaveUs1099PaymentCommandValidator : AbstractValidator<SaveUs1099PaymentCommand>
{
    private readonly IRepository<Us1099Recipient> _recipients;
    private readonly IRepository<SupplierPayment> _supplierPayments;
    private readonly IRepository<Us1099Payment> _payments;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveUs1099PaymentCommandValidator"/> class.
    /// </summary>
    /// <param name="recipients">The recipient repository.</param>
    /// <param name="supplierPayments">The supplier payment repository.</param>
    /// <param name="payments">The 1099 payment repository.</param>
    public SaveUs1099PaymentCommandValidator(IRepository<Us1099Recipient> recipients, IRepository<SupplierPayment> supplierPayments, IRepository<Us1099Payment> payments)
    {
        _recipients = recipients;
        _supplierPayments = supplierPayments;
        _payments = payments;

        _ = When(c => c.Id is null, () =>
        {
            _ = RuleFor(c => c.RecipientId.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The recipient id field is required.")
                .MustAsync(RecipientExistsAsync)
                .WithMessage("The selected recipient id is invalid.")
                .OverridePropertyName("recipient_id");
            _ = RuleFor(c => c.SupplierPaymentId.Value)
                .Cascade(CascadeMode.Stop)
                .MustAsync(SupplierPaymentExistsAsync)
                .WithMessage("The selected supplier payment id is invalid.")
                .MustAsync(SupplierPaymentFreeAsync)
                .WithMessage("The supplier payment id has already been taken.")
                .When(c => c.SupplierPaymentId.Value is not null)
                .OverridePropertyName("supplier_payment_id");
        });
        _ = When(c => c.Id is null && c.SupplierPaymentId.Value is null, () =>
        {
            _ = RuleFor(c => c.PaidOn.Value).NotNull().WithMessage("The paid on field is required.").OverridePropertyName("paid_on");
            _ = RuleFor(c => c.Amount.Value).NotNull().WithMessage("The amount field is required.").OverridePropertyName("amount");
        });
        _ = When(c => c.Id is not null && c.PaidOn.HasValue, () =>
            RuleFor(c => c.PaidOn.Value).NotNull().WithMessage("The paid on field is required.").OverridePropertyName("paid_on"));
        _ = RuleFor(c => c.Amount.Value)
            .GreaterThan(0m)
            .When(c => c.Amount.Value is not null)
            .WithMessage("The amount field must be greater than 0.")
            .OverridePropertyName("amount");
        _ = When(c => c.Id is not null && c.Amount.HasValue, () =>
            RuleFor(c => c.Amount.Value).NotNull().WithMessage("The amount field is required.").OverridePropertyName("amount"));
        _ = When(c => c.Id is null || c.FormType.HasValue, () =>
            RuleFor(c => c.FormType.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The form type field is required.")
                .Must(Us1099Vocabulary.IsForm)
                .WithMessage("The selected form type is invalid.")
                .OverridePropertyName("form_type"));
        _ = When(c => c.Id is null || c.Box.HasValue, () =>
            RuleFor(c => c.Box.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The box field is required.")
                .AtMost(Us1099Payment.BoxMaxLength, "box")
                .OverridePropertyName("box"));
        _ = RuleFor(c => c.PaymentMethod.Value).AtMost(Us1099Payment.MethodMaxLength, "payment method").OverridePropertyName("payment_method");
        _ = RuleFor(c => c.Reference.Value).AtMost(Us1099Payment.ReferenceMaxLength, "reference").OverridePropertyName("reference");
    }

    private Task<bool> RecipientExistsAsync(Guid? recipientId, CancellationToken cancellationToken) =>
        _recipients.AnyAsync(r => r.Id == recipientId, cancellationToken);

    private Task<bool> SupplierPaymentExistsAsync(Guid? supplierPaymentId, CancellationToken cancellationToken) =>
        _supplierPayments.AnyAsync(p => p.Id == supplierPaymentId, cancellationToken);

    private async Task<bool> SupplierPaymentFreeAsync(Guid? supplierPaymentId, CancellationToken cancellationToken) =>
        !await _payments.AnyAsync(p => p.SupplierPaymentId == supplierPaymentId, cancellationToken).ConfigureAwait(false);
}
