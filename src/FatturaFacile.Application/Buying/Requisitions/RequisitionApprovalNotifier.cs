// <copyright file="RequisitionApprovalNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Sends the approvers of a level their one-click approval and rejection links, by email and push notification (Laravel
/// "RequisitionNotificationAdapter::notifyApproversStepAssigned"). The requester, the creator, the submitter and the earlier
/// approvers get none. The links live 48 hours.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="users">The accounts.</param>
/// <param name="tokens">The token issuer.</param>
/// <param name="mailer">The mail transport.</param>
/// <param name="push">The push notifications.</param>
/// <param name="translator">The translator.</param>
/// <param name="links">The address of the web application.</param>
/// <param name="clock">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one notification.")]
public sealed class RequisitionApprovalNotifier(
    IRepository<TenantMembership> memberships,
    IUserDirectory users,
    RequisitionOneClickTokens tokens,
    IRequisitionApprovalMailer mailer,
    MobilePushService push,
    ITranslator translator,
    IOptions<ReportLinkOptions> links,
    IDateTimeProvider clock)
{
    private const int LinkHours = 48;

    private const string LinkPath = "/procurement/purchase-requisitions/one-click-action";

    private const string ApproveAction = "approve";

    private const string RejectAction = "reject";

    /// <summary>
    /// Notifies the approvers of a level of a requisition waiting for approval.
    /// </summary>
    /// <param name="requisition">The requisition.</param>
    /// <param name="tier">The level waiting for a decision.</param>
    /// <param name="excluded">Who submitted or already approved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the notifications were handed over.</returns>
    public Task NotifyAsync(PurchaseRequisition requisition, ApprovalTier tier, IReadOnlyCollection<Guid> excluded, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        ArgumentNullException.ThrowIfNull(tier);
        ArgumentNullException.ThrowIfNull(excluded);
        return NotifyCoreAsync(requisition, tier, excluded, cancellationToken);
    }

    private async Task<IReadOnlyList<Guid>> ApproversAsync(PurchaseRequisition requisition, ApprovalTier tier, CancellationToken cancellationToken)
    {
        var tenantId = requisition.TenantId;
        var members = (await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false)).ToList();
        if (string.Equals(tier.ApproverType, ApproverTypes.User, StringComparison.Ordinal))
        {
            return [.. members.Where(m => RequisitionApprovalChain.AllowsActor(m.UserId, m.Role, tier)).Select(m => m.UserId)];
        }

        // The holders of the role are preferred over those who may only stand in for them.
        var allowed = members.Where(m => RequisitionApprovalChain.Allows(m.Role, tier)).ToList();
        var exact = allowed.Where(m => StatusMatch.Is(m.Role, tier.ApproverValue) || (StatusMatch.Is(tier.ApproverValue, "cfo") && StatusMatch.Is(m.Role, "ceo"))).ToList();
        return [.. (exact.Count > 0 ? exact : allowed).Select(m => m.UserId)];
    }

    private async Task NotifyCoreAsync(PurchaseRequisition requisition, ApprovalTier tier, IReadOnlyCollection<Guid> excluded, CancellationToken cancellationToken)
    {
        if (requisition.TenantId is not { } tenantId)
        {
            return;
        }

        var expiresAt = clock.UtcNow.AddHours(LinkHours);
        var approvers = (await ApproversAsync(requisition, tier, cancellationToken).ConfigureAwait(false))
            .Distinct()
            .Where(id => id != requisition.RequesterUserId && id != requisition.CreatedBy && !excluded.Contains(id));
        foreach (var approverId in approvers)
        {
            var user = await users.FindAsync(approverId, cancellationToken).ConfigureAwait(false);
            if (user is not { IsActive: true })
            {
                continue;
            }

            var payload = new RequisitionOneClickPayload(
                tenantId,
                requisition.Id,
                tier.Level,
                RequisitionOneClickPayload.SubmissionOf(requisition.SubmittedAt),
                approverId,
                ApproveAction,
                RequisitionOneClickPayload.EmailChannel,
                new DateTimeOffset(DateTime.SpecifyKind(expiresAt, DateTimeKind.Utc)).ToUnixTimeSeconds());
            await SendAsync(requisition, user, payload, expiresAt, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SendAsync(PurchaseRequisition requisition, UserInfo user, RequisitionOneClickPayload approve, DateTime expiresAt, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["number"] = requisition.RequisitionNumber,
            ["amount"] = requisition.TotalEstimatedAmount.ToString("0.00", CultureInfo.InvariantCulture),
            ["currency"] = requisition.Currency,
            ["level"] = approve.Level,
        };
        _ = LocaleCode.TryParse(user.Locale, out var locale);
        var title = await translator.TranslateAsync("buying.notifications.approval_title", locale, values, cancellationToken).ConfigureAwait(false)
            ?? $"Purchase requisition {requisition.RequisitionNumber} awaits your approval";
        var body = await translator.TranslateAsync("buying.notifications.approval_body", locale, values, cancellationToken).ConfigureAwait(false)
            ?? $"Level {approve.Level.ToString(CultureInfo.InvariantCulture)}: approve or reject it.";

        var page = links.Value.FrontendUrl.TrimEnd('/') + LinkPath;
        await mailer.SendAsync(
            new RequisitionApprovalMail(
                user.Email,
                title,
                body,
                page + "?action=approve&token=" + Uri.EscapeDataString(tokens.Issue(approve)),
                page + "?action=reject&token=" + Uri.EscapeDataString(tokens.Issue(approve with { Action = RejectAction })),
                expiresAt),
            cancellationToken).ConfigureAwait(false);

        var pushed = approve with { Channel = RequisitionOneClickPayload.PushChannel };
        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["type"] = "purchase_requisition_approval_required",
            ["requisition_id"] = requisition.Id.ToString(),
            ["requisition_number"] = requisition.RequisitionNumber,
            ["step_level"] = approve.Level.ToString(CultureInfo.InvariantCulture),
            ["approve_token"] = tokens.Issue(pushed),
            ["reject_token"] = tokens.Issue(pushed with { Action = RejectAction }),
        };
        _ = await push.SendToUserAsync(user.Id, new MobilePushMessage(title, body, data, Category: "APPROVAL_ACTIONS"), cancellationToken).ConfigureAwait(false);
    }
}
