// <copyright file="ProposeDisposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ProposeDisposalCommand"/>: the package must be closed, past its retention, free of legal holds and not proposed already.</summary>
/// <param name="packages">The packages.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="access">Who may do what.</param>
/// <param name="assessor">The disposal assessor.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProposeDisposalCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationDisposalProposal> proposals,
    TrustAccess access,
    DisposalAssessor assessor,
    DisposalPresenter presenter,
    TrustAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ProposeDisposalCommand, DisposalProposalDto>
{
    /// <inheritdoc/>
    public Task<DisposalProposalDto> Handle(ProposeDisposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DisposalProposalDto> HandleCoreAsync(ProposeDisposalCommand request, CancellationToken cancellationToken)
    {
        var userId = access.RequireUser();
        var package = await packages.GetByIdAsync(request.PackageId!.Value, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        var assessment = await assessor.RequireEligibleAsync(package, ignoredProposalId: null, cancellationToken).ConfigureAwait(false);
        var proposal = new PreservationDisposalProposal
        {
            PackageId = package.Id,
            Status = PreservationProposalStatuses.Pending,
            ExpiryDate = assessment.ExpiryDate,
            Note = TrustNoteRules.Clean(request.Note),
            ProposedBy = userId,
            ProposedAt = clock.UtcNow,
        };
        await proposals.AddAsync(proposal, cancellationToken).ConfigureAwait(false);
        await audit.AppendProposalAsync(
            TrustAudit.DisposalProposed,
            proposal,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["package_id"] = package.Id, ["expiry_date"] = proposal.ExpiryDate.ToString("O", CultureInfo.InvariantCulture) },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ProposalAsync(proposal, cancellationToken).ConfigureAwait(false);
    }
}
