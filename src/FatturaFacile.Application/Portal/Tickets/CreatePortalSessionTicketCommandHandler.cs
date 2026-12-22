// <copyright file="CreatePortalSessionTicketCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Handles <see cref="CreatePortalSessionTicketCommand"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="orders">The sales order repository.</param>
/// <param name="deliveryNotes">The delivery note repository.</param>
/// <param name="tickets">The ticket repository.</param>
/// <param name="messages">The ticket message repository.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="attachmentStore">The attachment store.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePortalSessionTicketCommandHandler(
    PortalTokenService tokenService,
    IRepository<Contact> contacts,
    IRepository<Invoice> invoices,
    IRepository<SalesOrder> orders,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<PortalTicket> tickets,
    IRepository<PortalTicketMessage> messages,
    IRepository<PortalAttachment> attachments,
    IPortalAttachmentStore attachmentStore,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePortalSessionTicketCommand, PortalTicketDto>
{
    /// <inheritdoc/>
    public Task<PortalTicketDto> Handle(CreatePortalSessionTicketCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalTicketDto> HandleCoreAsync(CreatePortalSessionTicketCommand request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(session.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw PortalErrors.ResourceNotFound("Customer not found.");

        var related = await ValidateOwnedLinksAsync(session.ContactId, request, cancellationToken).ConfigureAwait(false);
        var priority = string.Equals(request.Kind, "defective_goods", StringComparison.Ordinal) ? "high" : "medium";
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var ticketNumber = string.Create(CultureInfo.InvariantCulture, $"TKT-{now:yyyy}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}");

        var ticket = new PortalTicket(contact.Id, request.Subject.Trim());
        ticket.AssignTenant(session.TenantId);
        ticket.SetDetails(
            ticketNumber,
            request.Description.Trim(),
            priority,
            request.Kind,
            related.Count > 0 ? JsonSerializer.Serialize(related) : null);

        await tickets.AddAsync(ticket, cancellationToken).ConfigureAwait(false);

        var authorName = PortalCustomerFormatter.DisplayName(contact);
        var initialMessage = new PortalTicketMessage(
            ticket.Id,
            "customer",
            authorName,
            request.Description.Trim());
        initialMessage.AssignTenant(session.TenantId);
        await messages.AddAsync(initialMessage, cancellationToken).ConfigureAwait(false);

        await PortalTicketMapper.SaveAttachmentsAsync(ticket, request.Attachments, attachmentStore, attachments, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["kind"] = request.Kind,
            ["related"] = related,
        };

        _ = await tokenService.LogActivityAsync(
            session,
            "ticket_created",
            subjectType: "ticket",
            subjectId: ticket.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            metadata: metadata,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        var mapped = await PortalTicketMapper.MapAsync([ticket], messages, attachments, cancellationToken).ConfigureAwait(false);
        return mapped[0];
    }

    private async Task<Dictionary<string, string>> ValidateOwnedLinksAsync(
        Guid contactId,
        CreatePortalSessionTicketCommand request,
        CancellationToken cancellationToken)
    {
        var related = new Dictionary<string, string>(StringComparer.Ordinal);

        if (request.InvoiceId is { } invoiceId)
        {
            var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
            if (invoice is null || invoice.ContactId != contactId)
            {
                throw PortalErrors.TicketTargetInvalid("invoice_id");
            }

            related["invoice_id"] = invoiceId.ToString();
        }

        if (request.OrderId is { } orderId)
        {
            var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false);
            if (order is null || order.ContactId != contactId)
            {
                throw PortalErrors.TicketTargetInvalid("order_id");
            }

            related["order_id"] = orderId.ToString();
        }

        if (request.DdtId is { } ddtId)
        {
            var ddt = await deliveryNotes.GetByIdAsync(ddtId, cancellationToken).ConfigureAwait(false);
            if (ddt is null || ddt.ContactId != contactId)
            {
                throw PortalErrors.TicketTargetInvalid("ddt_id");
            }

            related["ddt_id"] = ddtId.ToString();
        }

        return related;
    }
}
