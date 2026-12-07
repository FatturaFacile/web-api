// <copyright file="Us1099Payment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A payment reported on a 1099 form (table "us_1099_payments", Laravel "Us1099Payment"): an amount in dollars paid to a
/// recipient on a day, reported in a box of a form, optionally taken from a supplier payment.
/// </summary>
public sealed class Us1099Payment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the box.
    /// </summary>
    public const int BoxMaxLength = 10;

    /// <summary>
    /// The maximum length of the payment method.
    /// </summary>
    public const int MethodMaxLength = 20;

    /// <summary>
    /// The maximum length of the reference.
    /// </summary>
    public const int ReferenceMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="Us1099Payment"/> class.
    /// </summary>
    /// <param name="recipientId">The recipient that was paid.</param>
    /// <param name="supplierPaymentId">The supplier payment the amount comes from, or <see langword="null"/>.</param>
    /// <param name="paidOn">The day of the payment.</param>
    /// <param name="amount">The amount in dollars, greater than zero.</param>
    /// <param name="formType">The form the payment is reported on.</param>
    /// <param name="box">The box of the form.</param>
    /// <exception cref="ArgumentException">The form or the box is not supported.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The amount is not greater than zero.</exception>
    public Us1099Payment(Guid recipientId, Guid? supplierPaymentId, DateOnly paidOn, decimal amount, string formType, string box)
    {
        RecipientId = recipientId;
        SupplierPaymentId = supplierPaymentId;
        Revise(paidOn, amount, formType, box, paymentMethod: null, reference: null);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the recipient that was paid; it never changes.
    /// </summary>
    public Guid RecipientId { get; }

    /// <summary>
    /// Gets the supplier payment the amount comes from; it never changes.
    /// </summary>
    public Guid? SupplierPaymentId { get; }

    /// <summary>
    /// Gets the day of the payment.
    /// </summary>
    public DateOnly PaidOn { get; private set; }

    /// <summary>
    /// Gets the amount.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Gets the currency, always dollars.
    /// </summary>
    public string Currency { get; } = Us1099Vocabulary.Currency;

    /// <summary>
    /// Gets the form the payment is reported on.
    /// </summary>
    public string FormType { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the box of the form.
    /// </summary>
    public string Box { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the payment method.
    /// </summary>
    public string? PaymentMethod { get; private set; }

    /// <summary>
    /// Gets the reference.
    /// </summary>
    public string? Reference { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the changeable attributes of the payment.
    /// </summary>
    /// <param name="paidOn">The day of the payment.</param>
    /// <param name="amount">The amount in dollars, greater than zero.</param>
    /// <param name="formType">The form.</param>
    /// <param name="box">The box of the form.</param>
    /// <param name="paymentMethod">The payment method, or <see langword="null"/>.</param>
    /// <param name="reference">The reference, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">The form is unknown, the box does not belong to the form or a text is too long.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The amount is not greater than zero.</exception>
    public void Revise(DateOnly paidOn, decimal amount, string formType, string box, string? paymentMethod, string? reference)
    {
        if (!Us1099Vocabulary.IsForm(formType))
        {
            throw new ArgumentException("The form is not supported.", nameof(formType));
        }

        if (!Us1099Vocabulary.IsBox(formType, box))
        {
            throw new ArgumentException("The box does not belong to the form.", nameof(box));
        }

        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(amount, 0m);
        PaidOn = paidOn;
        Amount = amount;
        FormType = formType;
        Box = box;
        PaymentMethod = CatalogText.Optional(paymentMethod, MethodMaxLength, nameof(paymentMethod));
        Reference = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));
    }
}
