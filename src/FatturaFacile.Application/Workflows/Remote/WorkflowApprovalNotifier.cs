// <copyright file="WorkflowApprovalNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>
/// Pushes the approve and reject links of a step to the devices of its approvers. The tokens are added to the unit of work;
/// the caller saves them with the step. A member without a registered device gets no link.
/// </summary>
/// <param name="tokens">The tokens.</param>
/// <param name="devices">The devices.</param>
/// <param name="push">The push messages.</param>
/// <param name="people">The members.</param>
/// <param name="subjects">The documents.</param>
/// <param name="translator">The translator.</param>
/// <param name="options">The token settings.</param>
/// <param name="links">The address of the web application.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one notification.")]
public sealed class WorkflowApprovalNotifier(
    IRepository<WorkflowApprovalToken> tokens,
    IRepository<MobileDeviceSession> devices,
    MobilePushService push,
    IWorkflowPeopleDirectory people,
    IWorkflowSubjectDirectory subjects,
    ITranslator translator,
    IOptions<WorkflowTokenOptions> options,
    IOptions<ReportLinkOptions> links,
    IDateTimeProvider clock)
{
    private const string Channel = "push";

    /// <summary>Sends the links of the pending steps.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="steps">The steps that just got an approver.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task NotifyAsync(WorkflowInstance instance, IEnumerable<WorkflowInstanceStep> steps, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(steps);
        return NotifyCoreAsync(instance, steps, cancellationToken);
    }

    private async Task NotifyCoreAsync(WorkflowInstance instance, IEnumerable<WorkflowInstanceStep> steps, CancellationToken cancellationToken)
    {
        foreach (var step in steps.Where(s => string.Equals(s.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal)).ToList())
        {
            IReadOnlyList<Guid> recipients = [];
            if (step.AssignedUserId is { } assignee)
            {
                recipients = [assignee];
            }
            else if (step.AssignedRole is { } role)
            {
                recipients = await people.MembersWithRoleAsync(role, cancellationToken).ConfigureAwait(false) ?? [];
            }

            foreach (var userId in recipients.Where(u => u != instance.InitiatorUserId))
            {
                await SendAsync(instance, step, userId, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task SendAsync(WorkflowInstance instance, WorkflowInstanceStep step, Guid userId, CancellationToken cancellationToken)
    {
        if (!await devices.AnyAsync(d => d.UserId == userId && !d.IsRevoked && d.PushToken != null, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var document = instance.ApprovableId;
        decimal? amount = null;
        if (subjects.Handles(instance.ApprovableType))
        {
            var facts = await subjects.LookupAsync(instance.ApprovableType, [document], cancellationToken).ConfigureAwait(false);
            amount = facts.TryGetValue(document, out var found) ? found.Amount : null;
        }

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["type"] = "approval_request",
            ["step_id"] = step.Id.ToString(),
            ["instance_id"] = instance.Id.ToString(),
        };
        foreach (var action in (string[])[WorkflowRemoteActions.Approve, WorkflowRemoteActions.Reject])
        {
            var secret = WorkflowApprovalSecrets.Generate();
            var token = new WorkflowApprovalToken
            {
                WorkflowInstanceStepId = step.Id,
                TokenHash = WorkflowApprovalSecrets.Hash(secret),
                ActionType = action,
                AuthorizedUserId = userId,
                ExpiresAt = clock.UtcNow.AddHours(Math.Max(1, options.Value.TtlHours)),
                Amount = amount,
                RequiresReauth = amount > options.Value.ReauthThreshold,
                Channel = Channel,
            };
            token.AssignTenant(instance.TenantId);
            await tokens.AddAsync(token, cancellationToken).ConfigureAwait(false);
            data[action + "_url"] = $"{links.Value.FrontendUrl.TrimEnd('/')}/approve/{secret}?action={action}";
        }

        var title = await translator.TranslateAsync("workflowApi.push.title", cancellationToken: cancellationToken).ConfigureAwait(false);
        var body = await translator.TranslateAsync("workflowApi.push.body", cancellationToken: cancellationToken).ConfigureAwait(false);
        var message = new MobilePushMessage(
            title ?? "Approval required",
            body ?? "A new request is waiting for your decision.",
            data,
            Category: "APPROVAL_ACTIONS");
        _ = await push.SendToUserAsync(userId, message, cancellationToken).ConfigureAwait(false);
    }
}
