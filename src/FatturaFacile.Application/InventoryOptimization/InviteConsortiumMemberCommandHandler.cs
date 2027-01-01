// <copyright file="InviteConsortiumMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The invite consortium member command handler.</summary>
/// <param name="members">The members.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="views">The views.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InviteConsortiumMemberCommandHandler(
    IRepository<ConsortiumMember> members,
    IRepository<Tenant> tenants,
    ConsortiumViews views,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<InviteConsortiumMemberCommand, ConsortiumMemberDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumMemberDto> Handle(InviteConsortiumMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsortiumMemberDto> HandleCoreAsync(InviteConsortiumMemberCommand request, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(request.ConsortiumId, cancellationToken).ConfigureAwait(false);
        var company = request.MemberTenantId!.Value;
        if (!await tenants.AnyAsync(t => t.Id == company, cancellationToken).ConfigureAwait(false))
        {
            throw OptimizationErrors.Rule("consortium_company_unknown");
        }

        var existing = (await members.ListAsync(m => m.ConsortiumId == consortium.Id && m.MemberTenantId == company, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (string.Equals(existing?.Status, OptimizationVocabulary.MemberInvited, StringComparison.Ordinal)
            || string.Equals(existing?.Status, OptimizationVocabulary.MemberAccepted, StringComparison.Ordinal))
        {
            throw OptimizationErrors.Conflict("consortium_member_exists");
        }

        var member = existing ?? new ConsortiumMember { CreatedAt = clock.UtcNow, ConsortiumId = consortium.Id, MemberTenantId = company };
        member.Status = OptimizationVocabulary.MemberInvited;
        member.SharePct = request.SharePct;
        member.InvitedBy = currentUser.UserId;
        member.InvitedAt = clock.UtcNow;
        member.ConsentedBy = null;
        member.ConsentedAt = null;
        member.WithdrawnAt = null;
        if (existing is null)
        {
            await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            members.Update(member);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ConsortiumViews.Member(member, consortium, await views.NamesAsync([company], cancellationToken).ConfigureAwait(false));
    }
}
