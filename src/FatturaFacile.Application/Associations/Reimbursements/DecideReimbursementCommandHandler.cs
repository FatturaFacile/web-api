// <copyright file="DecideReimbursementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Decides a submitted reimbursement.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="reimbursements">The reimbursements.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="protector">The protector of personal data.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class DecideReimbursementCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationReimbursement> reimbursements,
    ICurrentUserService currentUser,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<DecideReimbursementCommand, ReimbursementDto>
{
    /// <inheritdoc/>
    public Task<ReimbursementDto> Handle(DecideReimbursementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReimbursementDto> HandleCoreAsync(DecideReimbursementCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var row = await reimbursements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Reimbursement not found.");
        if (!string.Equals(row.Status, ReimbursementRules.Submitted, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.reimbursement_locked", "This reimbursement can no longer be changed.");
        }

        var approved = request.Approved!.Value;
        row.Status = approved ? ReimbursementRules.Approved : ReimbursementRules.Rejected;
        row.RejectionReason = approved ? null : request.Reason;
        row.DecidedBy = currentUser.UserId;
        row.DecidedAt = timeProvider.GetUtcNow().UtcDateTime;
        reimbursements.Update(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReimbursementMapping.ToDto(row, protector);
    }
}
