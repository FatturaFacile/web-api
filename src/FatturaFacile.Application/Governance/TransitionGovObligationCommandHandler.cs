// <copyright file="TransitionGovObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="TransitionGovObligationCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The obligation rules.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionGovObligationCommandHandler(GovernanceAccess access, GovernanceObligations rules, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<TransitionGovObligationCommand, GovObligationDto>
{
    /// <inheritdoc/>
    public Task<GovObligationDto> Handle(TransitionGovObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovObligationDto> HandleCoreAsync(TransitionGovObligationCommand request, CancellationToken cancellationToken)
    {
        var obligation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var (from, to) = (obligation.Status, request.Input.Status!);
        GovernanceStatusMachine.EnsureAllowed(GovObligationStatuses.Transitions, from, to);
        obligation.Status = to;
        await ledger.RecordAsync(
            "GOV_OBLIGATION_TRANSITIONED",
            nameof(GovObligation),
            obligation.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to, ["actor_id"] = access.UserId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(obligation, cancellationToken).ConfigureAwait(false);
    }
}
