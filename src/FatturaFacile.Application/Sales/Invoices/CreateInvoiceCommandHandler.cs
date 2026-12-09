// <copyright file="CreateInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="CreateInvoiceCommand"/> (Laravel "InvoiceService::createInvoice"): the document is numbered from the
/// series of its type, its lines and totals are computed in decimal arithmetic and, unless it is a proforma, it is issued.
/// The Incoterm defaults to the one of the customer, the print language to the document language of the customer.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
public sealed class CreateInvoiceCommandHandler(
    IRepository<Contact> contacts,
    InvoiceIssuer issuer,
    InvoiceAssembler assembler,
    IUnitOfWork unitOfWork,
    IAcademyErpEventPublisher academy)
    : IRequestHandler<CreateInvoiceCommand, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(Invoice invoice, CreateInvoiceCommand command, Contact contact)
    {
        invoice.SetFiscalFlags(command.Jurisdiction.Value!, command.SplitPayment.Value ?? false, command.ReverseCharge.Value ?? false);
        invoice.SetDueDate(command.DueDate.Value);
        invoice.SetNotes(command.Notes.Value);
        invoice.SetLocale(command.Locale.Value ?? contact.DocumentLanguage);
        invoice.SetPaymentDetails(command.PaymentTermId.Value, paymentMethod: null, paymentTerms: null);
        invoice.SetSources(quoteId: null, salesOrderId: null, deliveryNoteId: null, proformaId: null, command.RelatedInvoiceId.Value);
        invoice.SetForeignTrade(
            command.Incoterm.Value ?? contact.DefaultIncoterm,
            command.IncotermPlace.Value,
            command.FreightAmount.Value,
            command.InsuranceAmount.Value,
            command.FreeTradeAgreementId.Value,
            command.OriginDeclarationText.Value,
            command.DutyExemptionEligible.Value ?? false);
        invoice.LinkDeclaration(command.DeclarationOfIntentId.Value);
        invoice.SetFiscalOptions(
            command.StampDutyApplied.Value ?? false,
            command.StampDutyCharged.Value ?? true,
            command.EnasarcoEnabled.Value ?? false,
            command.EnasarcoAgentType.Value);
        invoice.SetVatNature(command.VatNature.Value);
        if (command.ExchangeRate.Value is { } rate)
        {
            invoice.SetExchangeRate(rate, InvoiceExchangeRateSources.Document);
        }
    }

    private async Task<InvoiceDto> HandleCoreAsync(CreateInvoiceCommand command, CancellationToken cancellationToken)
    {
        var contactId = command.ContactId.Value!.Value;
        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), contactId);
        var drafts = command.Items.Value!.Select(InvoiceLineDraft.From).ToList();
        var invoice = await issuer.IssueAsync(
            contactId,
            command.InvoiceType.Value!,
            command.Date.Value!.Value,
            command.Currency.Value!,
            created => Apply(created, command, contact),
            drafts,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await academy.PublishAsync(
            AcademyErpEvents.InvoiceDrafted,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = invoice.Id, ["contact_id"] = contactId },
            cancellationToken).ConfigureAwait(false);
        if (string.Equals(invoice.Status, InvoiceStatuses.Posted, StringComparison.Ordinal))
        {
            await academy.PublishAsync(
                AcademyErpEvents.InvoicePosted,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = invoice.Id, ["contact_id"] = contactId },
                cancellationToken).ConfigureAwait(false);
        }

        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
