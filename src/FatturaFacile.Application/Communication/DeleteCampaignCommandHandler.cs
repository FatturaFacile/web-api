// <copyright file="DeleteCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="DeleteCampaignCommand"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="rules">The campaign rules.</param>
/// <param name="lists">The recipient lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCampaignCommandHandler(
    IRepository<CommunicationCampaign> campaigns, CommunicationCampaigns rules, CampaignLists lists, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCampaignCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        if (!CommunicationCampaigns.IsOpen(campaign) && campaign.Status is not (CampaignStatuses.Cancelled or CampaignStatuses.Failed))
        {
            throw CommunicationErrors.CampaignLocked();
        }

        // A removed campaign is only marked as deleted: its recipient list must not stay behind.
        await lists.ClearAsync(campaign.Id, cancellationToken).ConfigureAwait(false);
        campaigns.Remove(campaign);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
