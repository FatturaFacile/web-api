// <copyright file="ConfirmWorkflowRemoteApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>
/// Handles <see cref="ConfirmWorkflowRemoteApprovalCommand"/>. The link is marked used in the same save as the decision,
/// and its version lets only one of two concurrent uses through. Five wrong passwords or codes lock the link.
/// </summary>
/// <param name="gate">The gate.</param>
/// <param name="tokens">The tokens.</param>
/// <param name="people">The members.</param>
/// <param name="currentUser">The signed-in user, when there is one.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="twoFactor">The second factor.</param>
/// <param name="recorder">The decisions.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmWorkflowRemoteApprovalCommandHandler(
    WorkflowRemoteApprovalGate gate,
    IRepository<WorkflowApprovalToken> tokens,
    IWorkflowPeopleDirectory people,
    ICurrentUserService currentUser,
    IAccountGateway accounts,
    ITwoFactorGateway twoFactor,
    WorkflowDecisionRecorder recorder,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmWorkflowRemoteApprovalCommand, WorkflowRemoteDecisionDto>
{
    private const int MaxReauthFailures = 5;

    /// <inheritdoc/>
    public Task<WorkflowRemoteDecisionDto> Handle(ConfirmWorkflowRemoteApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowRemoteDecisionDto> HandleCoreAsync(ConfirmWorkflowRemoteApprovalCommand request, CancellationToken cancellationToken)
    {
        var token = await gate.OpenAsync(request.Token, request.Action.Value, cancellationToken).ConfigureAwait(false);

        // A suspended or removed member no longer approves.
        if (await people.RoleOfAsync(token.AuthorizedUserId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw WorkflowErrors.StepNotAssigned();
        }

        if (token.RequiresReauth)
        {
            await ReauthenticateAsync(token, request, cancellationToken).ConfigureAwait(false);
        }

        token.UsedAt = clock.UtcNow;
        tokens.Update(token);
        var approve = string.Equals(token.ActionType, WorkflowRemoteActions.Approve, StringComparison.Ordinal);
        var automatic = approve ? "Approved through a single-use link." : "Rejected through a single-use link.";
        var comment = string.IsNullOrWhiteSpace(request.Comment.Value) ? automatic : request.Comment.Value.Trim();
        var step = await recorder.RecordAsync(
            new WorkflowDecisionInput(
                token.WorkflowInstanceStepId,
                token.AuthorizedUserId,
                approve ? WorkflowDecisionTypes.Approved : WorkflowDecisionTypes.Rejected,
                comment)
            {
                IpAddress = request.IpAddress,
                UserAgent = request.UserAgent,
                Channel = token.Channel,
            },
            cancellationToken).ConfigureAwait(false);
        return new WorkflowRemoteDecisionDto(step.Id, step.Status);
    }

    private async Task ReauthenticateAsync(
        WorkflowApprovalToken token,
        ConfirmWorkflowRemoteApprovalCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId != token.AuthorizedUserId)
        {
            throw WorkflowErrors.ReauthRequired();
        }

        var userId = token.AuthorizedUserId;
        var state = await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false);
        var secret = state.Enabled ? request.Otp.Value : request.Password.Value;
        if (string.IsNullOrEmpty(secret))
        {
            throw WorkflowErrors.ReauthFailed();
        }

        var proven = state.Enabled
            ? await twoFactor.VerifyAsync(userId, secret, recoveryCode: null, cancellationToken).ConfigureAwait(false)
            : await accounts.CheckPasswordAsync(userId, secret, cancellationToken).ConfigureAwait(false);
        if (proven)
        {
            return;
        }

        if (++token.FailedReauthCount >= MaxReauthFailures)
        {
            token.UsedAt = clock.UtcNow;
        }

        tokens.Update(token);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        throw WorkflowErrors.ReauthFailed();
    }
}
