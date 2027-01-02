// <copyright file="RemoveCrmCampaignMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Handles <see cref="RemoveCrmCampaignMemberCommand"/>.</summary>
/// <param name="members">The members.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveCrmCampaignMemberCommandHandler(IRepository<CrmCampaignMember> members, IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveCrmCampaignMemberCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RemoveCrmCampaignMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RemoveCrmCampaignMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false);
        if (member is null || member.CampaignId != request.CampaignId)
        {
            throw EntityNotFoundException.For(nameof(CrmCampaignMember), request.MemberId);
        }

        members.Remove(member);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
