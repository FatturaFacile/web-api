// <copyright file="RespondConsortiumInvitationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The respond consortium invitation command handler.</summary>
/// <param name="invitations">The invitations.</param>
/// <param name="consortia">The consortia.</param>
/// <param name="members">The members.</param>
/// <param name="views">The views.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RespondConsortiumInvitationCommandHandler(
    ICrossTenantReader<ConsortiumMember> invitations,
    ICrossTenantReader<PurchasingConsortium> consortia,
    IRepository<ConsortiumMember> members,
    ConsortiumViews views,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RespondConsortiumInvitationCommand, ConsortiumMemberDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumMemberDto> Handle(RespondConsortiumInvitationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Next(string current, string decision) => (current, decision) switch
    {
        (OptimizationVocabulary.MemberInvited, OptimizationVocabulary.Accept) => OptimizationVocabulary.MemberAccepted,
        (OptimizationVocabulary.MemberInvited, OptimizationVocabulary.Decline) => OptimizationVocabulary.MemberDeclined,
        (OptimizationVocabulary.MemberAccepted, OptimizationVocabulary.Withdraw) => OptimizationVocabulary.MemberWithdrawn,
        _ => null,
    };

    private async Task<ConsortiumMemberDto> HandleCoreAsync(RespondConsortiumInvitationCommand request, CancellationToken cancellationToken)
    {
        var company = tenantProvider.TenantId.GetValueOrDefault();
        var found = await invitations.ListAsync(m => m.Id == request.Id && m.MemberTenantId == company && !m.IsCoordinator, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            throw OptimizationErrors.NotFound("consortium_invitation_unknown");
        }

        var next = Next(found[0].Status, request.Decision!) ?? throw OptimizationErrors.Conflict("consortium_invitation_not_answerable", ("status", found[0].Status));
        var consortiumId = found[0].ConsortiumId;
        var consortium = (await consortia.ListAsync(c => c.Id == consortiumId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

        // The membership belongs to the coordinating company: it is written under its tenant, for this one row.
        ConsortiumMember member;
        tenantProvider.SetTenant(found[0].TenantId);
        try
        {
            member = await members.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw OptimizationErrors.NotFound("consortium_invitation_unknown");
            member.Status = next;
            if (string.Equals(next, OptimizationVocabulary.MemberAccepted, StringComparison.Ordinal))
            {
                member.ConsentedBy = currentUser.UserId;
                member.ConsentedAt = clock.UtcNow;
            }

            member.WithdrawnAt = string.Equals(next, OptimizationVocabulary.MemberWithdrawn, StringComparison.Ordinal) ? clock.UtcNow : null;
            members.Update(member);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            tenantProvider.SetTenant(company);
        }

        return ConsortiumViews.Member(member, consortium, await views.NamesAsync([company], cancellationToken).ConfigureAwait(false));
    }
}
