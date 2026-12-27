// <copyright file="ApprovalCards.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Domain.Workflows;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Builds the approval cards and keeps the sent ones up to date.</summary>
/// <param name="deliveries">The sent cards.</param>
/// <param name="instances">The approvals.</param>
/// <param name="subjects">The documents.</param>
/// <param name="people">The members.</param>
/// <param name="translator">The translator.</param>
/// <param name="integrations">The connected workspaces.</param>
/// <param name="workspaces">The workspace credentials.</param>
/// <param name="messenger">The platforms.</param>
/// <param name="links">The web application address.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the cards.")]
public sealed class ApprovalCards(
    IRepository<ApprovalCardDelivery> deliveries,
    IRepository<WorkflowInstance> instances,
    IWorkflowSubjectDirectory subjects,
    IWorkflowPeopleDirectory people,
    ITranslator translator,
    IRepository<WorkspaceIntegration> integrations,
    WorkspaceIntegrations workspaces,
    IChatMessenger messenger,
    IOptions<ReportLinkOptions> links)
{
    /// <summary>Translates a text of the chats.</summary>
    /// <param name="key">The key below "collaboration_workspace.card".</param>
    /// <param name="fallback">The text when the key is missing.</param>
    /// <param name="locale">The language of the reader.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public async Task<string> TextAsync(string key, string fallback, string? locale, CancellationToken cancellationToken)
    {
        var code = LocaleCode.ResolveBestMatch(locale) ?? LocaleCode.Default;
        return await translator.TranslateAsync("collaboration_workspace.card." + key, code, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;
    }

    /// <summary>Builds the card of a delivery.</summary>
    /// <param name="delivery">The delivery.</param>
    /// <param name="status">The outcome; null while the card can be actioned.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The card.</returns>
    public Task<ApprovalCardContent> ComposeAsync(ApprovalCardDelivery delivery, string? status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return ComposeCoreAsync(delivery, status, cancellationToken);
    }

    /// <summary>Replaces the message of a delivery when it was sent and the platform is still connected.</summary>
    /// <param name="delivery">The delivery.</param>
    /// <param name="status">The outcome.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PushAsync(ApprovalCardDelivery delivery, string status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return PushCoreAsync(delivery, status, cancellationToken);
    }

    /// <summary>Replaces the message of a delivery of the active company.</summary>
    /// <param name="deliveryId">The delivery.</param>
    /// <param name="status">The outcome.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task PushAsync(Guid deliveryId, string status, CancellationToken cancellationToken)
    {
        if (await deliveries.GetByIdAsync(deliveryId, cancellationToken).ConfigureAwait(false) is { } delivery)
        {
            await PushCoreAsync(delivery, status, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task PushCoreAsync(ApprovalCardDelivery delivery, string status, CancellationToken cancellationToken)
    {
        if (delivery.ExternalChannelId is not { } channel || delivery.ExternalMessageId is not { } message)
        {
            return;
        }

        var platform = delivery.PlatformType;
        var active = await integrations.ListAsync(i => i.PlatformType == platform && i.IsActive, cancellationToken).ConfigureAwait(false);
        if (active.Count == 0)
        {
            return;
        }

        var card = await ComposeCoreAsync(delivery, status, cancellationToken).ConfigureAwait(false);
        _ = await messenger.UpdateCardAsync(workspaces.ConnectionOf(active[0]), new ChatMessageRef(channel, message), card, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ApprovalCardContent> ComposeCoreAsync(ApprovalCardDelivery delivery, string? status, CancellationToken cancellationToken)
    {
        var locale = delivery.Locale;
        var instance = await instances.GetByIdAsync(delivery.ApprovalInstanceId, cancellationToken).ConfigureAwait(false);
        List<ApprovalCardFact> facts = [];
        if (instance is not null)
        {
            WorkflowSubjectFacts? subject = null;
            if (subjects.Handles(instance.ApprovableType))
            {
                var found = await subjects.LookupAsync(instance.ApprovableType, [instance.ApprovableId], cancellationToken).ConfigureAwait(false);
                subject = found.GetValueOrDefault(instance.ApprovableId);
            }

            facts.Add(new(await TextAsync("document", "Document", locale, cancellationToken).ConfigureAwait(false), subject?.Label ?? instance.ApprovableId.ToString()));
            if (subject?.Amount is { } amount)
            {
                var value = amount.ToString("N2", CultureInfo.InvariantCulture) + " " + subject.Currency;
                facts.Add(new(await TextAsync("amount", "Amount", locale, cancellationToken).ConfigureAwait(false), value.TrimEnd()));
            }

            var names = await people.NamesAsync([instance.InitiatorUserId], cancellationToken).ConfigureAwait(false);
            if (names.TryGetValue(instance.InitiatorUserId, out var requester))
            {
                facts.Add(new(await TextAsync("requested_by", "Requested by", locale, cancellationToken).ConfigureAwait(false), requester));
            }
        }

        return new ApprovalCardContent
        {
            DeliveryId = delivery.Id,
            Title = await TextAsync("title", "Approval required", locale, cancellationToken).ConfigureAwait(false),
            Facts = facts,
            Url = links.Value.FrontendUrl.TrimEnd('/') + "/approvals/" + delivery.ApprovalInstanceId,
            Status = status,
            CommentLabel = await TextAsync("comment", "Comment", locale, cancellationToken).ConfigureAwait(false),
            ApproveLabel = await TextAsync("approve", "Approve", locale, cancellationToken).ConfigureAwait(false),
            RejectLabel = await TextAsync("reject", "Reject", locale, cancellationToken).ConfigureAwait(false),
            OpenLabel = await TextAsync("open", "Open", locale, cancellationToken).ConfigureAwait(false),
        };
    }
}
