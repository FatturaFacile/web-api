// <copyright file="TransitionGovFindingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="TransitionGovFindingCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The finding rules.</param>
/// <param name="actions">The actions.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionGovFindingCommandHandler(GovernanceAccess access, GovernanceFindings rules, IRepository<GovAction> actions, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<TransitionGovFindingCommand, GovFindingDto>
{
    /// <inheritdoc/>
    public Task<GovFindingDto> Handle(TransitionGovFindingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureVerified(List<GovAction> live, List<GovAction> pending)
    {
        if (live.Count == 0 || pending.Count > 0)
        {
            throw GovernanceErrors.FindingActionsUnverified(pending.Select(a => a.Code).Order(StringComparer.Ordinal));
        }
    }

    private async Task<GovFindingDto> HandleCoreAsync(TransitionGovFindingCommand request, CancellationToken cancellationToken)
    {
        var finding = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var (from, to, notes) = (finding.Status, request.Input.Status!, request.Input.Notes);
        var serious = string.Equals(finding.Severity, GovSeverities.High, StringComparison.Ordinal) || string.Equals(finding.Severity, GovSeverities.Critical, StringComparison.Ordinal);
        if (string.Equals(to, GovFindingStatuses.RiskAccepted, StringComparison.Ordinal) || (serious && string.Equals(to, GovFindingStatuses.Closed, StringComparison.Ordinal)))
        {
            await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        }

        GovernanceStatusMachine.EnsureAllowed(GovFindingStatuses.Transitions, from, to);
        var linked = await actions.ListAsync(a => a.FindingId == finding.Id, cancellationToken).ConfigureAwait(false);
        List<GovAction> live = [.. linked.Where(a => !string.Equals(a.Status, GovActionStatuses.Cancelled, StringComparison.Ordinal))];
        List<GovAction> pending = [.. live.Where(a => !string.Equals(a.Status, GovActionStatuses.Verified, StringComparison.Ordinal))];
        switch (to)
        {
            case GovFindingStatuses.Remediation:
                if (live.Count == 0)
                {
                    throw GovernanceErrors.FindingActionRequired();
                }

                (finding.ClosedAt, finding.ClosedBy) = (null, null);
                break;
            case GovFindingStatuses.Resolved:
                EnsureVerified(live, pending);
                break;
            case GovFindingStatuses.RiskAccepted:
                finding.AcceptedReason = string.IsNullOrWhiteSpace(notes) ? throw GovernanceErrors.FindingAcceptanceReasonRequired() : notes;
                (finding.AcceptedAt, finding.AcceptedBy) = (clock.UtcNow, access.UserId);
                foreach (var action in pending)
                {
                    (action.Status, action.VerificationNotes) = (GovActionStatuses.Cancelled, GovFindingStatuses.RiskAccepted);
                    actions.Update(action);
                }

                break;
            case GovFindingStatuses.Closed:
                if (string.Equals(from, GovFindingStatuses.Resolved, StringComparison.Ordinal))
                {
                    EnsureVerified(live, pending);
                }

                finding.ClosureNotes = string.IsNullOrWhiteSpace(notes) ? throw GovernanceErrors.FindingClosureNotesRequired() : notes;
                (finding.ClosedAt, finding.ClosedBy) = (clock.UtcNow, access.UserId);
                break;
            default: // open, the only other status a transition reaches
                if (pending.Count > 0)
                {
                    throw GovernanceErrors.FindingLiveActions();
                }

                (finding.ClosedAt, finding.ClosedBy, finding.AcceptedAt, finding.AcceptedBy, finding.AcceptedReason) = (null, null, null, null, null);
                break;
        }

        finding.Status = to;
        await ledger.RecordAsync(
            "GOV_FINDING_TRANSITIONED",
            nameof(GovFinding),
            finding.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to, ["severity"] = finding.Severity, ["actor_id"] = access.UserId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(finding, cancellationToken).ConfigureAwait(false);
    }
}
