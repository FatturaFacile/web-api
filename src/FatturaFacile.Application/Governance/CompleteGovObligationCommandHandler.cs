// <copyright file="CompleteGovObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CompleteGovObligationCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The obligation rules.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteGovObligationCommandHandler(GovernanceAccess access, GovernanceObligations rules, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<CompleteGovObligationCommand, GovObligationDto>
{
    /// <inheritdoc/>
    public Task<GovObligationDto> Handle(CompleteGovObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovObligationDto> HandleCoreAsync(CompleteGovObligationCommand request, CancellationToken cancellationToken)
    {
        var obligation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!GovObligationStatuses.Open.Contains(obligation.Status, StringComparer.Ordinal))
        {
            throw GovernanceErrors.ObligationNotOpen(obligation.Status);
        }

        var input = request.Input;
        await rules.EnsureEvidenceAsync(input.EvidenceDocumentId, cancellationToken).ConfigureAwait(false);
        var completedOn = input.CompletedOn ?? clock.Today;
        (obligation.LastCompletedAt, obligation.LastCompletedBy) = (completedOn, access.UserId);
        obligation.EvidenceDocumentId = input.EvidenceDocumentId ?? obligation.EvidenceDocumentId;
        obligation.Notes = input.Notes ?? obligation.Notes;
        var once = string.Equals(obligation.Recurrence, GovObligationRecurrences.Once, StringComparison.Ordinal);
        if (once)
        {
            obligation.Status = GovObligationStatuses.Completed;
        }
        else
        {
            obligation.Status = GovObligationStatuses.Pending;
            obligation.DueDate = GovObligationRecurrences.NextDueDate(obligation.DueDate, obligation.Recurrence, completedOn);
        }

        await ledger.RecordAsync(
            "GOV_OBLIGATION_COMPLETED",
            nameof(GovObligation),
            obligation.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["recurrence"] = obligation.Recurrence, ["next_due_date"] = once ? null : obligation.DueDate, ["actor_id"] = access.UserId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(obligation, cancellationToken).ConfigureAwait(false);
    }
}
