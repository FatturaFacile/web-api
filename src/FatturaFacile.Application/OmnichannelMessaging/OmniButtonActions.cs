// <copyright file="OmniButtonActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>
/// Acts on an interactive button the customer tapped: confirm or move an appointment, confirm a sales order, or get the payment link of an invoice.
/// Each tap leaves a line in the conversation.
/// </summary>
/// <param name="threads">The conversations.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="appointments">The appointments.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="entities">The linked records.</param>
/// <param name="paymentLinks">The payment links.</param>
/// <param name="compliance">The compliance rules.</param>
/// <param name="requests">The provider requests.</param>
/// <param name="outbox">The outgoing messages.</param>
/// <param name="lines">The audit lines.</param>
/// <param name="sender">The request sender.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107", Justification = "One collaborator per concern.")]
public sealed class OmniButtonActions(
    IRepository<OmniConversationThread> threads,
    IRepository<OmniMessagingAccount> accounts,
    IRepository<PortalAppointment> appointments,
    IRepository<SalesOrder> orders,
    OmniEntities entities,
    OmniPaymentLinks paymentLinks,
    OmniCompliance compliance,
    OmniSendRequests requests,
    OmniOutbox outbox,
    OmniSystemLines lines,
    ISender sender,
    IUnitOfWork unitOfWork)
{
    private const string Confirmed = "confirmed";

    /// <summary>Runs the action of a button.</summary>
    /// <param name="threadId">The conversation.</param>
    /// <param name="buttonId">The button.</param>
    /// <param name="accountId">The account that received the tap.</param>
    /// <param name="publicBase">The public address of the API.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RunAsync(Guid threadId, string buttonId, Guid accountId, Uri publicBase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(buttonId);
        return RunCoreAsync(threadId, buttonId, accountId, publicBase, cancellationToken);
    }

    private static Guid? Linked(OmniConversationThread thread, string type) =>
        string.Equals(thread.LinkedEntityType, type, StringComparison.Ordinal) ? thread.LinkedEntityId : null;

    private async Task RunCoreAsync(Guid threadId, string buttonId, Guid accountId, Uri publicBase, CancellationToken cancellationToken)
    {
        var thread = await threads.GetByIdAsync(threadId, cancellationToken).ConfigureAwait(false);
        if (thread is null)
        {
            return;
        }

        var action = buttonId.ToUpperInvariant() switch
        {
            "CONFIRM_APPOINTMENT" => await AppointmentAsync(thread, buttonId, confirm: true, cancellationToken).ConfigureAwait(false),
            "RESCHEDULE_APPOINTMENT" => await AppointmentAsync(thread, buttonId, confirm: false, cancellationToken).ConfigureAwait(false),
            "CONFIRM_ORDER" => await OrderAsync(thread, cancellationToken).ConfigureAwait(false),
            "PAY_NOW_TWINT_STRIPE" => await PayAsync(thread, accountId, publicBase, cancellationToken).ConfigureAwait(false),
            _ => "button_pressed",
        };
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["button"] = buttonId.Length > 80 ? buttonId[..80] : buttonId };
        await lines.AddAsync(thread, action, parameters, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> AppointmentAsync(OmniConversationThread thread, string buttonId, bool confirm, CancellationToken cancellationToken)
    {
        if (Linked(thread, OmniLinkedEntityTypes.Appointment) is not { } id
            || await appointments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { IsDeleted: false } appointment)
        {
            return "no_linked_entity";
        }

        if (appointment.IsCancelled)
        {
            return "appointment_cancelled";
        }

        if (confirm)
        {
            appointment.SetPortalDetails(appointment.CustomerNotes, Confirmed, appointment.TechniciansJson, appointment.IsPortalVisible);
        }
        else
        {
            var notes = string.Join('\n', new[] { appointment.CustomerNotes, buttonId }.Where(n => !string.IsNullOrEmpty(n)));
            appointment.SetPortalDetails(notes, appointment.StatusCode, appointment.TechniciansJson, appointment.IsPortalVisible);
            thread.Status = OmniThreadStatuses.Open;
        }

        appointments.Update(appointment);
        return confirm ? "appointment_confirmed" : "reschedule_requested";
    }

    private async Task<string> OrderAsync(OmniConversationThread thread, CancellationToken cancellationToken)
    {
        if (Linked(thread, OmniLinkedEntityTypes.SalesOrder) is not { } id
            || await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { IsDeleted: false } order)
        {
            return "no_linked_entity";
        }

        if (!string.Equals(order.Status, SalesOrderStatus.Draft, StringComparison.Ordinal))
        {
            return "order_already_processed";
        }

        try
        {
            _ = await sender.Send(new ConfirmSalesOrderCommand(id), cancellationToken).ConfigureAwait(false);
            return "order_confirmed";
        }
        catch (Exception exception) when (exception is RequestValidationException or DomainException)
        {
            // The order needs a person (margin guardrail, approval): nothing of the attempt is kept.
            unitOfWork.DiscardChanges();
            return "order_needs_review";
        }
    }

    private async Task<string> PayAsync(OmniConversationThread thread, Guid accountId, Uri publicBase, CancellationToken cancellationToken)
    {
        if (Linked(thread, OmniLinkedEntityTypes.Invoice) is not { } id
            || await entities.FindAsync(OmniLinkedEntityTypes.Invoice, id, cancellationToken).ConfigureAwait(false) is not { } invoice)
        {
            return "no_linked_entity";
        }

        var url = await paymentLinks.LinkAsync(invoice, publicBase, cancellationToken).ConfigureAwait(false);
        var account = await accounts.GetByIdAsync(accountId, cancellationToken).ConfigureAwait(false);
        var conversation = await threads.GetByIdAsync(thread.Id, cancellationToken).ConfigureAwait(false);
        if (url is null || account is null || conversation is null)
        {
            return "payment_link_unavailable";
        }

        var report = await compliance.CheckAsync(conversation, account, isTransactional: true, hasRelationship: true, cancellationToken).ConfigureAwait(false);
        if (report.Decision.Reason is not null)
        {
            return "payment_link_unavailable";
        }

        var draft = new OmniMessage { Body = url, PaymentLinkUrl = url, Category = OmniMessageCategories.Utility };
        var (send, from) = requests.Create(conversation, account, url, report.Decision.SenderOverride, publicBase);
        _ = await outbox.SendAsync(conversation, draft, account, send, from, cancellationToken).ConfigureAwait(false);
        return "payment_link_sent";
    }
}
