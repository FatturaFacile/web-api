// <copyright file="UpdateConsortiumMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The update consortium member command handler.</summary>
/// <param name="members">The members.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateConsortiumMemberCommandHandler(
    IRepository<ConsortiumMember> members,
    ConsortiumViews views,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateConsortiumMemberCommand, ConsortiumMemberDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumMemberDto> Handle(UpdateConsortiumMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsortiumMemberDto> HandleCoreAsync(UpdateConsortiumMemberCommand request, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(request.ConsortiumId, cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false);
        if (member is null || member.ConsortiumId != consortium.Id)
        {
            throw OptimizationErrors.NotFound("consortium_member_not_found");
        }

        member.SharePct = request.SharePct;
        members.Update(member);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ConsortiumViews.Member(member, consortium, await views.NamesAsync([member.MemberTenantId], cancellationToken).ConfigureAwait(false));
    }
}
