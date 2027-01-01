// <copyright file="OneClickRequisitionActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="OneClickRequisitionActionCommand"/> (Laravel "Mod006ApprovalWorkflowAdapter::validateAndDecideByToken"):
/// checks the signed token, its action, expiry and approval step, then decides as the approver named by it, with the rules
/// of <see cref="DecideRequisitionCommand"/>.
/// </summary>
/// <param name="tokens">The token reader.</param>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="people">The active members.</param>
/// <param name="tenants">The tenant of the request.</param>
/// <param name="actingUser">Makes the approver the caller.</param>
/// <param name="sender">Sends the decision.</param>
/// <param name="clock">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one handler, injected.")]
public sealed class OneClickRequisitionActionCommandHandler(
    RequisitionOneClickTokens tokens,
    IRepository<PurchaseRequisition> requisitions,
    IWorkflowPeopleDirectory people,
    ITenantProvider tenants,
    IActingUser actingUser,
    ISender sender,
    IDateTimeProvider clock)
    : IRequestHandler<OneClickRequisitionActionCommand, RequisitionDto>
{
    /// <summary>The message of a token that is malformed, altered or unknown.</summary>
    public const string InvalidTokenMessage = "The one-click approval token is invalid or malformed.";

    /// <summary>The message of an expired token.</summary>
    public const string ExpiredTokenMessage = "The one-click approval token has expired.";

    /// <summary>The message of a token whose approval step was already decided.</summary>
    public const string UsedTokenMessage = "This one-click approval token has already been used.";

    /// <summary>The message of a token issued for the other action.</summary>
    public const string ActionMismatchMessage = "This one-click approval token is not valid for the requested action.";

    /// <inheritdoc/>
    public Task<RequisitionDto> Handle(OneClickRequisitionActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RequisitionDto> HandleCoreAsync(OneClickRequisitionActionCommand command, CancellationToken cancellationToken)
    {
        var payload = tokens.Read(command.Token) ?? throw ProcurementErrors.RuleViolation("token", InvalidTokenMessage);
        if (!string.Equals(payload.Action, command.Action, StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("action", ActionMismatchMessage);
        }

        if (new DateTimeOffset(DateTime.SpecifyKind(clock.UtcNow, DateTimeKind.Utc)).ToUnixTimeSeconds() > payload.ExpiresAt)
        {
            throw ProcurementErrors.RuleViolation("token", ExpiredTokenMessage);
        }

        tenants.SetTenant(payload.TenantId);
        var requisition = await requisitions.GetByIdAsync(payload.RequisitionId, cancellationToken).ConfigureAwait(false)
            ?? throw ProcurementErrors.RuleViolation("token", InvalidTokenMessage);
        if (requisition.CurrentApprovalLevel != payload.Level || RequisitionOneClickPayload.SubmissionOf(requisition.SubmittedAt) != payload.Submission)
        {
            throw ProcurementErrors.RuleViolation("token", UsedTokenMessage);
        }

        if (!StatusMatch.Is(requisition.Status, RequisitionStatuses.PendingApproval))
        {
            throw ProcurementErrors.RuleViolation("status", $"Purchase requisition is not awaiting approval (current status: {requisition.Status}).");
        }

        // A suspended or removed member no longer approves.
        if (await people.RoleOfAsync(payload.ApproverId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw new ForbiddenAccessException();
        }

        var decision = new DecideRequisitionCommand(
            requisition.Id,
            string.Equals(payload.Action, "approve", StringComparison.Ordinal),
            command.Comment,
            Channel: null,
            command.IpAddress,
            command.UserAgent)
        {
            OneClickChannel = payload.Channel,
        };
        using (actingUser.ActAs(payload.ApproverId))
        {
            return await sender.Send(decision, cancellationToken).ConfigureAwait(false);
        }
    }
}
