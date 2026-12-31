// <copyright file="DecideByCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="DecideByCardCommand"/>: the card is addressed to one person and is executed once.</summary>
/// <param name="deliveries">The sent cards of the active company.</param>
/// <param name="deliveriesOfAllTenants">The sent cards of every company.</param>
/// <param name="actors">The people behind the chat accounts.</param>
/// <param name="tenant">The active company.</param>
/// <param name="acting">The acting member.</param>
/// <param name="recorder">The approval decisions.</param>
/// <param name="cards">The cards.</param>
/// <param name="users">The names of the members.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class DecideByCardCommandHandler(
    IRepository<ApprovalCardDelivery> deliveries,
    ICrossTenantReader<ApprovalCardDelivery> deliveriesOfAllTenants,
    ChatActors actors,
    ITenantProvider tenant,
    IActingUser acting,
    WorkflowDecisionRecorder recorder,
    ApprovalCards cards,
    Platform.Access.IUserDirectory users,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<DecideByCardCommand, CardActionResult>
{
    private const int CommentMaxLength = 1000;

    /// <inheritdoc/>
    public Task<CardActionResult> Handle(DecideByCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Click, cancellationToken);
    }

    private async Task<CardActionResult> HandleCoreAsync(CardActionRequest click, CancellationToken cancellationToken)
    {
        var delivery = await FindAsync(click, cancellationToken).ConfigureAwait(false);
        if (delivery is null || click.Action is not ("approve" or "reject"))
        {
            return await AnswerAsync(CardActionOutcomes.NotFound, "not_found", "This request no longer exists.", locale: null, cancellationToken).ConfigureAwait(false);
        }

        tenant.SetTenant(delivery.TenantId);
        var locale = delivery.Locale;
        if (!await actors.IsConnectedAsync(click.Platform, click.WorkspaceId, cancellationToken).ConfigureAwait(false))
        {
            return await AnswerAsync(CardActionOutcomes.NotFound, "not_found", "This request no longer exists.", locale, cancellationToken).ConfigureAwait(false);
        }

        if (await actors.MemberAsync(click.Platform, click.ExternalUserId, cancellationToken).ConfigureAwait(false) is not { } userId)
        {
            return await AnswerAsync(CardActionOutcomes.IdentityNotLinked, "not_linked", "Link your account in the ERP first.", locale, cancellationToken).ConfigureAwait(false);
        }

        // A linked colleague of the same chat cannot decide in place of the addressee.
        if (userId != delivery.RecipientUserId)
        {
            return await AnswerAsync(CardActionOutcomes.NotAllowed, "not_allowed", "You may not decide this request.", locale, cancellationToken).ConfigureAwait(false);
        }

        var now = clock.GetUtcNow().UtcDateTime;
        if (!string.Equals(delivery.CardState, ApprovalCardStates.PendingAction, StringComparison.Ordinal) || delivery.ExpiresAt <= now)
        {
            return await AnswerAsync(CardActionOutcomes.AlreadyActioned, "already_actioned", "This request was already handled.", locale, cancellationToken).ConfigureAwait(false);
        }

        using (acting.ActAs(userId))
        {
            return await DecideAsync(delivery, userId, click, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<ApprovalCardDelivery?> FindAsync(CardActionRequest click, CancellationToken cancellationToken)
    {
        // The callback names no company: the card tells which one.
        var id = click.DeliveryId;
        var platform = click.Platform;
        var rows = await deliveriesOfAllTenants.ListAsync(d => d.Id == id && d.PlatformType == platform, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }

    private async Task<CardActionResult> DecideAsync(ApprovalCardDelivery delivery, Guid userId, CardActionRequest click, CancellationToken cancellationToken)
    {
        var approve = string.Equals(click.Action, "approve", StringComparison.Ordinal);
        var comment = string.IsNullOrWhiteSpace(click.Comment) ? null : click.Comment.Trim();
        comment = comment is { Length: > CommentMaxLength } ? comment[..CommentMaxLength] : comment;
        var now = clock.GetUtcNow().UtcDateTime;

        // Saved together with the decision, so the card is final exactly when the vote is.
        delivery.CardState = approve ? ApprovalCardStates.ApprovedInChat : ApprovalCardStates.RejectedInChat;
        delivery.ActionComment = comment;
        delivery.ActionedByExternalUserId = click.ExternalUserId;
        delivery.ActionedAt = now;
        deliveries.Update(delivery);
        try
        {
            var input = new WorkflowDecisionInput(delivery.ApprovalStepId!.Value, userId, approve ? WorkflowDecisionTypes.Approved : WorkflowDecisionTypes.Rejected, comment)
            {
                IpAddress = click.IpAddress,
                UserAgent = click.UserAgent,
                Channel = delivery.PlatformType,
                SignaturePayloadJson = JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["channel"] = delivery.PlatformType,
                    ["external_user_id"] = click.ExternalUserId,
                    ["delivery_id"] = delivery.Id.ToString(),
                }),
            };
            _ = await recorder.RecordAsync(input, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is ConflictException or EntityNotFoundException)
        {
            delivery.CardState = ApprovalCardStates.Expired;
            delivery.ActionComment = null;
            delivery.ActionedByExternalUserId = null;
            delivery.ActionedAt = null;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var closed = await cards.TextAsync("handled_in_erp", "Already handled in the ERP.", delivery.Locale, cancellationToken).ConfigureAwait(false);
            return new CardActionResult(CardActionOutcomes.AlreadyActioned, closed, await cards.ComposeAsync(delivery, closed, cancellationToken).ConfigureAwait(false));
        }
        catch (DomainException exception)
        {
            delivery.CardState = ApprovalCardStates.PendingAction;
            delivery.ActionComment = null;
            delivery.ActionedByExternalUserId = null;
            delivery.ActionedAt = null;
            return new CardActionResult(CardActionOutcomes.NotAllowed, exception.Message);
        }

        var person = await users.FindAsync(userId, cancellationToken).ConfigureAwait(false);
        var line = await cards.TextAsync(approve ? "approved_by" : "rejected_by", approve ? "Approved by {name} on {date}" : "Rejected by {name} on {date}", delivery.Locale, cancellationToken).ConfigureAwait(false);
        line = line.Replace("{name}", person?.Name, StringComparison.Ordinal).Replace("{date}", now.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture), StringComparison.Ordinal);
        return new CardActionResult(CardActionOutcomes.Processed, line, await cards.ComposeAsync(delivery, line, cancellationToken).ConfigureAwait(false));
    }

    private async Task<CardActionResult> AnswerAsync(string outcome, string key, string fallback, string? locale, CancellationToken cancellationToken) =>
        new(outcome, await cards.TextAsync(key, fallback, locale, cancellationToken).ConfigureAwait(false));
}
