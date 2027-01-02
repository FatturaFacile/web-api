// <copyright file="OrderProposalAnnouncer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Finds who has to hear about a change proposal and writes to them; a failed delivery never undoes the decision.</summary>
/// <param name="memberships">The members of the company.</param>
/// <param name="users">The users.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="notifier">The channel.</param>
/// <param name="logger">The log.</param>
public sealed partial class OrderProposalAnnouncer(
    IRepository<TenantMembership> memberships,
    IUserDirectory users,
    IRepository<Contact> contacts,
    IOrderProposalNotifier notifier,
    ILogger<OrderProposalAnnouncer> logger)
{
    private static readonly string[] BuyerRoles = ["owner", "admin", "purchasing", "procurement_manager"];

    /// <summary>Tells who created the order, or the purchasing roles, that the supplier proposes changes.</summary>
    /// <param name="order">The order.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="proposalId">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SubmittedAsync(PurchaseOrder order, Supplier supplier, Guid proposalId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(supplier);
        return TellBuyersAsync(order, supplier, proposalId, cancellationToken);
    }

    /// <summary>Tells the supplier what the buyer decided.</summary>
    /// <param name="order">The order.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="proposal">The decided proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DecidedAsync(PurchaseOrder order, Supplier supplier, OrderChangeProposal proposal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(proposal);
        return TellSupplierAsync(order, supplier, proposal, cancellationToken);
    }

    [LoggerMessage(EventId = 2820, Level = LogLevel.Warning, Message = "The notice about change proposal {ProposalId} could not be delivered")]
    private static partial void NoticeFailed(ILogger logger, Exception exception, Guid proposalId);

    private async Task TellBuyersAsync(PurchaseOrder order, Supplier supplier, Guid proposalId, CancellationToken cancellationToken)
    {
        var tenantId = supplier.TenantId;
        var members = await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var creator = members.Where(m => m.UserId == order.CreatedBy).ToList();
        foreach (var member in creator.Count > 0 ? creator : [.. members.Where(m => BuyerRoles.Contains(m.Role, StringComparer.Ordinal))])
        {
            var user = await users.FindAsync(member.UserId, cancellationToken).ConfigureAwait(false);
            if (user?.IsActive == true && !string.IsNullOrWhiteSpace(user.Email))
            {
                await SendAsync(
                    new OrderProposalNotice(user.Email, user.Name, supplier.CompanyName, order.OrderNumber, proposalId, OrderCollaborationRules.Pending, Reason: null, user.Locale),
                    cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task TellSupplierAsync(PurchaseOrder order, Supplier supplier, OrderChangeProposal proposal, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(supplier.ContactId ?? supplier.Id, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(contact?.Email))
        {
            return;
        }

        await SendAsync(
            new OrderProposalNotice(contact.Email, supplier.CompanyName, supplier.CompanyName, order.OrderNumber, proposal.Id, proposal.Status, proposal.DecisionReason, contact.DocumentLanguage),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task SendAsync(OrderProposalNotice notice, CancellationToken cancellationToken)
    {
        try
        {
            await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            NoticeFailed(logger, exception, notice.ProposalId);
        }
    }
}
