// <copyright file="DispatchApprovalCardsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Domain.Workflows;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="DispatchApprovalCardsCommand"/>.</summary>
/// <param name="deliveries">The sent cards.</param>
/// <param name="steps">The approval steps.</param>
/// <param name="instances">The approvals.</param>
/// <param name="integrations">The connected workspaces.</param>
/// <param name="identities">The linked accounts.</param>
/// <param name="people">The members.</param>
/// <param name="users">The languages of the members.</param>
/// <param name="cards">The cards.</param>
/// <param name="workspaces">The workspace credentials.</param>
/// <param name="messenger">The platforms.</param>
/// <param name="tenant">The active company.</param>
/// <param name="options">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class DispatchApprovalCardsCommandHandler(
    IRepository<ApprovalCardDelivery> deliveries,
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowInstance> instances,
    IRepository<WorkspaceIntegration> integrations,
    IRepository<WorkspaceUserIdentity> identities,
    IWorkflowPeopleDirectory people,
    IUserDirectory users,
    ApprovalCards cards,
    WorkspaceIntegrations workspaces,
    IChatMessenger messenger,
    ITenantProvider tenant,
    IOptions<CollaborationWorkspaceOptions> options,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<DispatchApprovalCardsCommand, int>
{
    private const int MaxSteps = 100;

    /// <inheritdoc/>
    public async Task<int> Handle(DispatchApprovalCardsCommand request, CancellationToken cancellationToken)
    {
        await CloseStaleAsync(cancellationToken).ConfigureAwait(false);
        var chats = (await integrations.ListAsync(i => i.IsActive, cancellationToken).ConfigureAwait(false))
            .Where(i => WorkspacePlatforms.IsChat(i.PlatformType))
            .ToList();
        if (chats.Count == 0)
        {
            return 0;
        }

        var waiting = (await steps.ListAsync(s => s.Status == WorkflowStepStatuses.Pending, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(s => s.Id)
            .Take(MaxSteps);
        var sent = 0;
        foreach (var step in waiting)
        {
            sent += await SendStepAsync(step, chats, cancellationToken).ConfigureAwait(false);
        }

        return sent;
    }

    private async Task CloseStaleAsync(CancellationToken cancellationToken)
    {
        var pending = await deliveries.ListAsync(d => d.CardState == ApprovalCardStates.PendingAction, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        foreach (var delivery in pending)
        {
            var found = await steps.ListAsync(s => s.Id == delivery.ApprovalStepId, cancellationToken).ConfigureAwait(false);
            var open = found.Count > 0 && string.Equals(found[0].Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal);
            var expired = delivery.ExpiresAt <= now;
            if (open && !expired)
            {
                continue;
            }

            delivery.CardState = ApprovalCardStates.Expired;
            deliveries.Update(delivery);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var status = expired
                ? await cards.TextAsync("expired", "This request expired in the chat.", delivery.Locale, cancellationToken).ConfigureAwait(false)
                : await cards.TextAsync("handled_in_erp", "Already handled in the ERP.", delivery.Locale, cancellationToken).ConfigureAwait(false);
            await cards.PushAsync(delivery, status, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<int> SendStepAsync(WorkflowInstanceStep step, List<WorkspaceIntegration> chats, CancellationToken cancellationToken)
    {
        var instance = await instances.GetByIdAsync(step.WorkflowInstanceId, cancellationToken).ConfigureAwait(false);
        if (instance is null || instance.BlockedAt is not null || !string.Equals(instance.Status, WorkflowInstanceStatuses.Pending, StringComparison.Ordinal))
        {
            return 0;
        }

        IReadOnlyList<Guid> recipients = [];
        if (step.AssignedUserId is { } assignee)
        {
            recipients = [assignee];
        }
        else if (step.AssignedRole is { } role)
        {
            recipients = await people.MembersWithRoleAsync(role, cancellationToken).ConfigureAwait(false) ?? [];
        }

        var sent = 0;
        foreach (var userId in recipients.Where(u => u != instance.InitiatorUserId))
        {
            foreach (var chat in chats)
            {
                sent += await SendAsync(step, userId, chat, cancellationToken).ConfigureAwait(false) ? 1 : 0;
            }
        }

        return sent;
    }

    private async Task<bool> SendAsync(WorkflowInstanceStep step, Guid userId, WorkspaceIntegration chat, CancellationToken cancellationToken)
    {
        var platform = chat.PlatformType;
        var linked = await identities.ListAsync(i => i.UserId == userId && i.PlatformType == platform && i.VerifiedAt != null, cancellationToken).ConfigureAwait(false);
        if (linked.Count == 0
            || await deliveries.AnyAsync(d => d.ApprovalStepId == step.Id && d.RecipientUserId == userId && d.PlatformType == platform, cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        var person = await users.FindAsync(userId, cancellationToken).ConfigureAwait(false);
        var expiry = clock.GetUtcNow().UtcDateTime.AddHours(Math.Max(1, options.Value.CardTtlHours));
        var delivery = new ApprovalCardDelivery
        {
            ApprovalInstanceId = step.WorkflowInstanceId,
            ApprovalStepId = step.Id,
            RecipientUserId = userId,
            PlatformType = platform,
            Locale = (LocaleCode.ResolveBestMatch(person?.Locale) ?? LocaleCode.Default).Value,
            ExpiresAt = step.DueAt is { } due && due < expiry ? due : expiry,
        };
        delivery.AssignTenant(tenant.TenantId);
        var card = await cards.ComposeAsync(delivery, status: null, cancellationToken).ConfigureAwait(false);
        var message = await messenger.SendCardAsync(workspaces.ConnectionOf(chat), linked[0].ExternalUserId, card, cancellationToken).ConfigureAwait(false);
        if (message is null)
        {
            // Nothing reached the person: the next run tries again and the approval is untouched.
            return false;
        }

        delivery.ExternalChannelId = message.ChannelId;
        delivery.ExternalMessageId = message.MessageId;
        await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
