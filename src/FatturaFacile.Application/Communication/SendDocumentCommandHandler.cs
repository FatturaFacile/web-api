// <copyright file="SendDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>
/// Handles <see cref="SendDocumentCommand"/>: the text comes from the template "document.invoice" or "document.quote" of
/// the company when there is one, otherwise from the standard wording; an e-mail carries the PDF.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="templates">The template rules.</param>
/// <param name="placeholders">The placeholders.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="invoicePdf">The invoice renderer.</param>
/// <param name="quotePdf">The quote renderer.</param>
/// <param name="translator">The translations.</param>
public sealed class SendDocumentCommandHandler(
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    IRepository<Contact> contacts,
    CommunicationTemplates templates,
    CommunicationPlaceholders placeholders,
    CommunicationDispatcher dispatcher,
    PortalInvoicePdfRenderer invoicePdf,
    PortalQuotePdfRenderer quotePdf,
    ITranslator translator)
    : IRequestHandler<SendDocumentCommand, DeliveryLogDto>
{
    /// <inheritdoc/>
    public Task<DeliveryLogDto> Handle(SendDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private static string Checked(string channel, string? address)
    {
        var present = string.IsNullOrWhiteSpace(address) ? throw CommunicationErrors.NoRecipient() : address;
        return CommunicationRules.IsRecipient(channel, present) ? present : throw CommunicationErrors.InvalidRecipient();
    }

    private async Task<DeliveryLogDto> HandleCoreAsync(DocumentSendInput input, CancellationToken cancellationToken)
    {
        var (type, id, channel) = (input.DocumentType!, input.DocumentId!.Value, input.Channel!);
        Invoice? invoice = null;
        Quote? quote = null;
        if (string.Equals(type, CommunicationPlaceholders.Invoice, StringComparison.Ordinal))
        {
            invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            invoice = invoice is { IsDeleted: false } ? invoice : throw CommunicationErrors.DocumentNotFound();
        }
        else
        {
            quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            quote = quote is { IsDeleted: false } ? quote : throw CommunicationErrors.DocumentNotFound();
        }

        var contactId = invoice is null ? quote!.ContactId : invoice.ContactId;
        var setting = await dispatcher.SettingAsync(channel, cancellationToken).ConfigureAwait(false);
        var recipient = string.IsNullOrEmpty(input.Recipient)
            ? await ContactAddressAsync(contactId, channel, cancellationToken).ConfigureAwait(false)
            : input.Recipient;

        var code = "document." + type;
        var template = await templates.ResolveAsync(code, channel, CommunicationRules.NormalizeLocale(input.Locale), cancellationToken).ConfigureAwait(false);
        var values = await placeholders.ForDocumentAsync(type, id, cancellationToken).ConfigureAwait(false);
        values["note"] = input.Message ?? string.Empty;

        var subject = template?.Subject is { } templateSubject
            ? CommunicationText.Fill(templateSubject, values, singleLine: true)
            : await StandardSubjectAsync(values["number"], cancellationToken).ConfigureAwait(false);
        var body = template is null
            ? (subject + "\n\n" + input.Message).Trim()
            : CommunicationText.Fill(template.Body, values, singleLine: false);

        TransportAttachment? attachment = null;
        if (string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal))
        {
            var file = invoice is not null
                ? await invoicePdf.RenderAsync(invoice, cancellationToken).ConfigureAwait(false)
                : await quotePdf.RenderAsync(quote!, cancellationToken).ConfigureAwait(false);
            attachment = new TransportAttachment(file.FileName, file.ContentType, file.Content);
        }

        var message = new OutboundMessage(channel, recipient, subject, body, template is null ? null : code, template?.Locale)
        {
            MessageType = DeliveryMessageTypes.Document,
            DocumentType = type,
            DocumentId = id,
            Attachment = attachment,
        };
        return await dispatcher.DispatchAsync(message, setting, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> ContactAddressAsync(Guid contactId, string channel, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false);
        var address = channel switch
        {
            CommunicationChannelCodes.Email => contact?.Email,
            CommunicationChannelCodes.Sms or CommunicationChannelCodes.WhatsApp => contact?.Phone,
            _ => null,
        };
        return Checked(channel, address);
    }

    private async Task<string> StandardSubjectAsync(string number, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number };
        var text = await translator.TranslateAsync("communication.documents.subject", locale: null, parameters, cancellationToken).ConfigureAwait(false);
        return text ?? ("Document " + number);
    }
}
