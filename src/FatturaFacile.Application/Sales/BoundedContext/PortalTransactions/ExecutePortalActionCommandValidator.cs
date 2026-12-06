// <copyright file="ExecutePortalActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.PortalTransactions;

/// <summary>
/// Validates <see cref="ExecutePortalActionCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class ExecutePortalActionCommandValidator : AbstractValidator<ExecutePortalActionCommand>
{
    private static readonly string[] TransactionTypeValues = ["online_payment", "qr_bill_download", "support_ticket"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ExecutePortalActionCommandValidator"/> class.
    /// </summary>
    public ExecutePortalActionCommandValidator()
    {
        this.OptionalText(c => c.TransactionCode.Value, "transaction_code", 40);
        this.RequiredChoice(c => c.TransactionType.Value, "transaction_type", TransactionTypeValues);
        this.OptionalChoice(c => c.PaymentProvider.Value, "payment_provider", PortalPaymentProviders.Values);
        this.OptionalNumber(c => c.Amount.Value, "amount", min: 0m, max: null);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalText(c => c.SupportSubject.Value, "support_subject", 180);
    }
}
