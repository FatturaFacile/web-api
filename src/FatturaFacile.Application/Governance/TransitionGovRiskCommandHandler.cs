// <copyright file="TransitionGovRiskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="TransitionGovRiskCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The risk rules.</param>
/// <param name="links">The links.</param>
/// <param name="controls">The controls.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionGovRiskCommandHandler(GovernanceAccess access, GovernanceRisks rules, IRepository<GovRiskControl> links, IRepository<GovControl> controls, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<TransitionGovRiskCommand, GovRiskDto>
{
    /// <inheritdoc/>
    public Task<GovRiskDto> Handle(TransitionGovRiskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HasActiveControlAsync(Guid riskId, CancellationToken cancellationToken)
    {
        var linked = await links.ListAsync(l => l.RiskId == riskId, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. linked.Select(l => l.ControlId)];
        return await controls.AnyAsync(c => ids.Contains(c.Id) && c.Status == GovControlStatuses.Active, cancellationToken).ConfigureAwait(false);
    }

    private async Task<GovRiskDto> HandleCoreAsync(TransitionGovRiskCommand request, CancellationToken cancellationToken)
    {
        var risk = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var (from, to, notes) = (risk.Status, request.Input.Status!, request.Input.Notes);
        if (string.Equals(to, GovRiskStatuses.Accepted, StringComparison.Ordinal))
        {
            await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        }

        GovernanceStatusMachine.EnsureAllowed(GovRiskStatuses.Transitions, from, to);
        var written = false;
        switch (to)
        {
            case GovRiskStatuses.Assessed:
                if (risk.OwnerId is null)
                {
                    throw GovernanceErrors.OwnerRequired();
                }

                risk.ClosedAt = null;
                break;
            case GovRiskStatuses.Treating:
                if (!await HasActiveControlAsync(risk.Id, cancellationToken).ConfigureAwait(false))
                {
                    throw GovernanceErrors.ActiveControlRequired();
                }

                if (risk.Treatment is null || string.Equals(risk.Treatment, GovRiskTreatments.Accept, StringComparison.Ordinal))
                {
                    risk.Treatment = GovRiskTreatments.Mitigate;
                }

                break;
            case GovRiskStatuses.Accepted:
                if (string.IsNullOrWhiteSpace(notes))
                {
                    throw GovernanceErrors.AcceptanceNotesRequired();
                }

                (risk.TreatmentNotes, risk.Treatment, written) = (notes, GovRiskTreatments.Accept, true);
                if (risk.ResidualScore is null)
                {
                    (risk.ResidualLikelihood, risk.ResidualImpact, risk.ResidualScore) = (risk.Likelihood, risk.Impact, risk.InherentScore);
                }

                break;
            default: // closed, the only other status a transition reaches
                risk.ClosedAt = clock.UtcNow;
                break;
        }

        if (!written && !string.IsNullOrEmpty(notes))
        {
            risk.TreatmentNotes = notes;
        }

        risk.Status = to;
        await ledger.RecordAsync(
            "GOV_RISK_TRANSITIONED",
            nameof(GovRisk),
            risk.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to, ["actor_id"] = access.UserId, ["residual_score"] = risk.ResidualScore },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(risk, withControls: false, cancellationToken).ConfigureAwait(false);
    }
}
