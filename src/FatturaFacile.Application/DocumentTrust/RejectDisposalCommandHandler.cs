// <copyright file="RejectDisposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="RejectDisposalCommand"/>.</summary>
/// <param name="proposals">The proposals.</param>
/// <param name="access">Who may do what.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectDisposalCommandHandler(
    IRepository<PreservationDisposalProposal> proposals,
    TrustAccess access,
    DisposalPresenter presenter,
    TrustAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectDisposalCommand, DisposalProposalDto>
{
    /// <inheritdoc/>
    public Task<DisposalProposalDto> Handle(RejectDisposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DisposalProposalDto> HandleCoreAsync(RejectDisposalCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var proposal = await proposals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.ProposalNotFound();
        if (!string.Equals(proposal.Status, PreservationProposalStatuses.Pending, StringComparison.Ordinal))
        {
            throw TrustErrors.ProposalNotPending();
        }

        proposal.Status = PreservationProposalStatuses.Rejected;
        proposal.DecidedBy = userId;
        proposal.DecidedAt = clock.UtcNow;
        proposal.DecisionNote = TrustNoteRules.Clean(request.Note);
        proposals.Update(proposal);
        await audit.AppendProposalAsync(
            TrustAudit.DisposalRejected,
            proposal,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = PreservationProposalStatuses.Pending },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = proposal.Status, ["package_id"] = proposal.PackageId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ProposalAsync(proposal, cancellationToken).ConfigureAwait(false);
    }
}
