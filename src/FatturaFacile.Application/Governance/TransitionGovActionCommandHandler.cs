// <copyright file="TransitionGovActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="TransitionGovActionCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The action rules.</param>
/// <param name="findingRules">The finding rules.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionGovActionCommandHandler(GovernanceAccess access, GovernanceActions rules, GovernanceFindings findingRules, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<TransitionGovActionCommand, GovActionDto>
{
    /// <inheritdoc/>
    public Task<GovActionDto> Handle(TransitionGovActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovActionDto> HandleCoreAsync(TransitionGovActionCommand request, CancellationToken cancellationToken)
    {
        var action = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var (from, to, notes) = (action.Status, request.Input.Status!, request.Input.Notes);
        var rejection = string.Equals(from, GovActionStatuses.Completed, StringComparison.Ordinal) && string.Equals(to, GovActionStatuses.InProgress, StringComparison.Ordinal);
        if (rejection || string.Equals(to, GovActionStatuses.Verified, StringComparison.Ordinal))
        {
            await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        }
        else if (access.UserId != action.OwnerId)
        {
            await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        GovernanceStatusMachine.EnsureAllowed(GovActionStatuses.Transitions, from, to);
        switch (to)
        {
            case GovActionStatuses.Completed:
                (action.CompletedAt, action.CompletedBy, action.CompletionNotes) = (clock.UtcNow, access.UserId, notes);
                break;
            case GovActionStatuses.Verified:
                if (action.CompletedBy == access.UserId)
                {
                    throw GovernanceErrors.ActionSegregationOfDuties();
                }

                (action.VerifiedAt, action.VerifiedBy, action.VerificationNotes) = (clock.UtcNow, access.UserId, notes);
                break;
            case GovActionStatuses.InProgress when rejection:
                action.VerificationNotes = string.IsNullOrWhiteSpace(notes) ? throw GovernanceErrors.ActionRejectionNotesRequired() : notes;
                (action.CompletedAt, action.CompletedBy) = (null, null);
                break;
            case GovActionStatuses.Cancelled:
                action.VerificationNotes = string.IsNullOrWhiteSpace(notes) ? throw GovernanceErrors.ActionCancellationNotesRequired() : notes;
                break;
            default: // started
                break;
        }

        action.Status = to;
        var finding = await findingRules.RequireAsync(action.FindingId, cancellationToken).ConfigureAwait(false);
        await findingRules.RefreshRemediationAsync(finding, action, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_ACTION_TRANSITIONED",
            nameof(GovAction),
            action.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to, ["finding_id"] = finding.Id, ["actor_id"] = access.UserId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
