// <copyright file="ApplyCreditNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Handles <see cref="ApplyCreditNoteCommand"/> (Laravel "InvoicingService::applyCreditNote"): a posted credit note is applied to
/// a posted invoice of the same customer and currency, within what is left of the credit note and of the invoice; the applied
/// amount counts as collected, so the invoice moves to partially paid or paid. The application matches two documents whose
/// issue the ledger booked already (both sit on the receivables account), so it books no entry of its own.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="applications">The credit note application repository.</param>
/// <param name="events">The document timeline.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApplyCreditNoteCommandHandler(
    IRepository<Invoice> invoices,
    IRepository<InvoiceCreditApplication> applications,
    IDocumentEventRecorder events,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApplyCreditNoteCommand, CreditNoteApplicationDto>
{
    /// <summary>
    /// The error key of the credit note.
    /// </summary>
    public const string CreditNoteField = "credit_note_id";

    /// <summary>
    /// The error key of the target invoice.
    /// </summary>
    public const string TargetField = "target_invoice_id";

    /// <summary>
    /// The error key of the amount.
    /// </summary>
    public const string AmountField = "amount";

    /// <inheritdoc/>
    public Task<CreditNoteApplicationDto> Handle(ApplyCreditNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureCompatible(Invoice creditNote, Invoice target)
    {
        if (!string.Equals(target.Status, InvoiceStatuses.Posted, StringComparison.Ordinal) || target.IsProforma || target.IsCreditNote)
        {
            throw RequestValidationException.ForField(TargetField, "A credit note can only be applied to a posted invoice.");
        }

        if (target.ContactId != creditNote.ContactId)
        {
            throw RequestValidationException.ForField(TargetField, "The credit note and the invoice belong to different customers.");
        }

        if (!string.Equals(target.Currency, creditNote.Currency, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(TargetField, "The credit note and the invoice are in different currencies.");
        }
    }

    private async Task<CreditNoteApplicationDto> HandleCoreAsync(ApplyCreditNoteCommand command, CancellationToken cancellationToken)
    {
        var creditNote = await invoices.GetByIdAsync(command.CreditNoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), command.CreditNoteId);
        if (!creditNote.IsCreditNote || !string.Equals(creditNote.Status, InvoiceStatuses.Posted, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(CreditNoteField, "The document is not a posted credit note.");
        }

        var targetId = command.TargetInvoiceId.Value!.Value;
        var target = await invoices.GetByIdAsync(targetId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), targetId);
        EnsureCompatible(creditNote, target);

        var amount = Math.Round(command.Amount.Value!.Value, 2, MidpointRounding.AwayFromZero);
        var applied = (await applications.ListAsync(a => a.CreditNoteId == creditNote.Id, cancellationToken).ConfigureAwait(false)).Sum(a => a.AppliedAmount);
        if (amount > creditNote.TotalGross - applied)
        {
            throw RequestValidationException.ForField(AmountField, "The amount exceeds the part of the credit note that is still unapplied.");
        }

        if (amount > target.OutstandingAmount)
        {
            throw RequestValidationException.ForField(AmountField, "The amount exceeds the outstanding balance of the invoice.");
        }

        var application = new InvoiceCreditApplication(creditNote.Id, target.Id, amount, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
        application.AssignTenant(target.TenantId);
        application.Record(currentUser.UserId, notes: null);
        await applications.AddAsync(application, cancellationToken).ConfigureAwait(false);
        target.ApplyCollected(Math.Round(target.TotalPaid + amount, 2, MidpointRounding.AwayFromZero));
        invoices.Update(target);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["credit_note_id"] = creditNote.Id,
            ["target_invoice_id"] = target.Id,
            ["amount"] = amount,
        };
        await events.RecordAsync(DocumentTypes.Invoice, target.Id, "credit_note_applied", payload, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.CreditNote, creditNote.Id, "applied", payload, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CreditNoteApplicationDto(application.Id, creditNote.Id, target.Id, amount, target.PaymentStatus);
    }
}
