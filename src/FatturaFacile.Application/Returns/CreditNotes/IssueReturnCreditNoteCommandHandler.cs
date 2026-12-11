// <copyright file="IssueReturnCreditNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// Handles <see cref="IssueReturnCreditNoteCommand"/> (Laravel "CreditNoteFiscalControlService::issueCreditNote"): issues the credit
/// note of the original invoice with the lines of the return, in nature N2.2 without VAT when the fiscal check proposes it, and
/// settles the return. The restocking fee is not a line of the credit note.
/// </summary>
/// <param name="reader">The customer return reader.</param>
/// <param name="customerReturns">The customer returns.</param>
/// <param name="checker">The credit note checker.</param>
/// <param name="issuer">The issuer of credit notes.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueReturnCreditNoteCommandHandler(
    CustomerReturnReader reader,
    IRepository<CustomerReturn> customerReturns,
    CreditNoteChecker checker,
    CorrectiveNoteIssuer issuer,
    ReturnsApprovalAccess access,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<IssueReturnCreditNoteCommand, ReturnCreditNoteDto>
{
    /// <inheritdoc/>
    public Task<ReturnCreditNoteDto> Handle(IssueReturnCreditNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string DefaultNote(CustomerReturn customerReturn, string invoiceNumber) =>
        "Credit note for return " + customerReturn.RmaNumber + " on invoice " + invoiceNumber;

    private async Task<ReturnCreditNoteDto> HandleCoreAsync(IssueReturnCreditNoteCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var customerReturn = await reader.RequireAsync(command.CustomerReturnId.Value!.Value, cancellationToken).ConfigureAwait(false);
        if (customerReturn.CreditNoteId is not null)
        {
            throw ReturnsErrors.CreditNoteDone();
        }

        var (check, original) = await checker.CheckAsync(customerReturn, command.Date.Value, cancellationToken).ConfigureAwait(false);
        var withoutVat = command.ApplyN22.Value ?? (check.ProposedNatura is not null);
        var items = check.ProposedLines
            .Select(l => new InvoiceLineInput(l.ProductId, l.Description, l.Quantity, l.UnitPrice, withoutVat ? 0m : l.TaxRate, DiscountPercentage: 0m))
            .ToList();
        var note = await issuer.IssueAsync(
            new CorrectiveNoteRequest(
                original.Id,
                CorrectiveNoteKind.Credit,
                command.Date.Value,
                DueDate: null,
                command.Notes.Value ?? DefaultNote(customerReturn, original.InvoiceNumber),
                items,
                withoutVat ? CreditNoteFiscalCalculator.NaturaWithoutRecovery : null),
            cancellationToken).ConfigureAwait(false);

        customerReturn.ResolveWithCreditNote(note.Id, note.InvoiceNumber, clock.UtcNow);
        customerReturns.Update(customerReturn);
        await events.RecordAsync(
            CreateCustomerReturnCommandHandler.EventType,
            customerReturn.Id,
            "customer_return_credit_note_issued",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["credit_note_id"] = note.Id, ["art26_one_year_exceeded"] = check.Art26OneYearExceeded, ["applied_natura"] = note.VatNature },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ReturnCreditNoteDto(
            note.Id,
            note.InvoiceNumber,
            string.Equals(check.Jurisdiction, "IT", StringComparison.Ordinal) ? CreditNoteFiscalCalculator.ItalianCreditNoteType : null,
            note.VatNature,
            note.TotalNet,
            note.TotalTax,
            note.TotalGross,
            customerReturn.Id);
    }

}
