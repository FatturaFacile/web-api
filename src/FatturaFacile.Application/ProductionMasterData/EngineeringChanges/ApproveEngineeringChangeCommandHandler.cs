// <copyright file="ApproveEngineeringChangeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Approves a submitted change; a manager other than the requester.</summary>
/// <param name="access">The approval roles.</param>
/// <param name="workflow">The change workflow.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveEngineeringChangeCommandHandler(
    ManufacturingApprovalAccess access,
    EngineeringChangeWorkflow workflow,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveEngineeringChangeCommand, EngineeringChangeDto>
{
    /// <inheritdoc/>
    public Task<EngineeringChangeDto> Handle(ApproveEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EngineeringChangeDto> HandleCoreAsync(ApproveEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var change = await workflow.RequireAsync(request.Id, ManufacturingEngineeringChange.Submitted, cancellationToken).ConfigureAwait(false);
        if (change.RequestedBy == currentUser.UserId)
        {
            throw new ForbiddenAccessException();
        }

        change.Status = ManufacturingEngineeringChange.Approved;
        change.ApprovedBy = currentUser.UserId;
        change.ApprovedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return workflow.Describe(change);
    }
}
