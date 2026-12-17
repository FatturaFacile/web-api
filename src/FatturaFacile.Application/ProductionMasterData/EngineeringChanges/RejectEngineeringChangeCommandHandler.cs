// <copyright file="RejectEngineeringChangeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Rejects a submitted change; the proposed revision returns to draft.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="access">The approval roles.</param>
/// <param name="workflow">The change workflow.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectEngineeringChangeCommandHandler(
    IRepository<BillOfMaterials> boms,
    ManufacturingApprovalAccess access,
    EngineeringChangeWorkflow workflow,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RejectEngineeringChangeCommand, EngineeringChangeDto>
{
    /// <inheritdoc/>
    public Task<EngineeringChangeDto> Handle(RejectEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EngineeringChangeDto> HandleCoreAsync(RejectEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var change = await workflow.RequireAsync(request.Id, ManufacturingEngineeringChange.Submitted, cancellationToken).ConfigureAwait(false);
        if (change.RequestedBy == currentUser.UserId)
        {
            throw new ForbiddenAccessException();
        }

        change.Status = ManufacturingEngineeringChange.Rejected;
        change.RejectedBy = currentUser.UserId;
        change.RejectedAt = clock.UtcNow;
        change.RejectionReason = request.Reason.Value;
        if (change.ResultingBomId is { } proposalId
            && await boms.GetByIdAsync(proposalId, cancellationToken).ConfigureAwait(false) is { } proposal
            && string.Equals(proposal.Status, ManufacturingVocabulary.PendingEcoApproval, StringComparison.Ordinal))
        {
            proposal.Status = ManufacturingVocabulary.Draft;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return workflow.Describe(change);
    }
}
