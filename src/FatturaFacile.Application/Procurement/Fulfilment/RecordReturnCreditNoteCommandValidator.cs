// <copyright file="RecordReturnCreditNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Validates the credit note of a return (Laravel "ProcurementDecisionRequest"): the document must belong to the tenant and
/// the reference holds at most 100 characters.
/// </summary>
public sealed class RecordReturnCreditNoteCommandValidator : AbstractValidator<RecordReturnCreditNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordReturnCreditNoteCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The supplier invoices of the tenant.</param>
    public RecordReturnCreditNoteCommandValidator(IRepository<PassiveInvoice> invoices)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        _ = RuleFor(c => c.Input).Custom((input, context) =>
            FulfilmentValidation.OptionalText(input.CreditNoteReference, "credit_note_reference", CreditNoteInput.ReferenceMaxLength, context));
        _ = RuleFor(c => c.Input.PassiveInvoiceId)
            .MustAsync(async (id, cancellationToken) => await invoices.AnyAsync(i => i.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected passive invoice id is invalid.")
            .When(c => c.Input.PassiveInvoiceId is not null)
            .OverridePropertyName("passive_invoice_id");
    }
}
