// <copyright file="ExecuteThreeWayMatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Validates <see cref="ExecuteThreeWayMatchCommand"/> (Laravel "ExecuteThreeWayMatchRequest").
/// </summary>
public sealed class ExecuteThreeWayMatchCommandValidator : AbstractValidator<ExecuteThreeWayMatchCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExecuteThreeWayMatchCommandValidator"/> class.
    /// </summary>
    public ExecuteThreeWayMatchCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            FulfilmentValidation.RequiredId(command.PurchaseOrderId, "purchase_order_id", context);
            FulfilmentValidation.RequiredId(command.PurchaseReceiptId, "purchase_receipt_id", context);
            FulfilmentValidation.RequiredId(command.PassiveInvoiceId, "passive_invoice_id", context);
            if (command.InvoiceTotalAmount is not { } amount)
            {
                context.AddFailure("invoice_total_amount", "The invoice total amount field is required.");
            }
            else if (amount <= 0m)
            {
                context.AddFailure("invoice_total_amount", "The invoice total amount field must be greater than 0.");
            }
        });
    }
}
