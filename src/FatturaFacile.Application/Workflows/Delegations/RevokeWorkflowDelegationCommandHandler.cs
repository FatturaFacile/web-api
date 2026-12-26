// <copyright file="RevokeWorkflowDelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>Handles <see cref="RevokeWorkflowDelegationCommand"/>: only the delegator revokes.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="caller">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeWorkflowDelegationCommandHandler(IRepository<WorkflowDelegation> delegations, WorkflowCaller caller, IUnitOfWork unitOfWork)
    : IRequestHandler<RevokeWorkflowDelegationCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RevokeWorkflowDelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(RevokeWorkflowDelegationCommand request, CancellationToken cancellationToken)
    {
        var delegation = await delegations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (delegation is null || delegation.DelegatorUserId != caller.UserId)
        {
            throw WorkflowErrors.DelegationNotFound();
        }

        delegation.IsActive = false;
        delegations.Update(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
