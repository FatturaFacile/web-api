// <copyright file="RemoveConsortiumMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The remove consortium member command handler.</summary>
/// <param name="members">The members.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveConsortiumMemberCommandHandler(
    IRepository<ConsortiumMember> members,
    ConsortiumViews views,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveConsortiumMemberCommand, bool>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<bool> Handle(RemoveConsortiumMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(RemoveConsortiumMemberCommand request, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(request.ConsortiumId, cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false);
        if (member is null || member.ConsortiumId != consortium.Id)
        {
            throw OptimizationErrors.NotFound("consortium_member_not_found");
        }

        if (member.IsCoordinator)
        {
            throw OptimizationErrors.Rule("consortium_coordinator_fixed");
        }

        members.Remove(member);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
